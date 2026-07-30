using UnityEngine;
using System.Collections.Generic;


#if UNITY_EDITOR
using UnityEditor;
#endif

public class TrackRecorderBaker : MonoBehaviour
{
    [Header("Record Target")]
    [Tooltip("Your car, or a camera object that moves in world space.")]
    public Transform target;

    [Header("Recording Rules")]
    [Tooltip("Minimum distance to record a checkpoint.")]
    public float minDistance = 8f;

    [Tooltip("Minimum angle turned to record a checkpoint.")]
    public float minTurnAngle = 10f;

    [Tooltip("Minimum distance between checkpoints.")]
    public float minPointSeparation = 2f;

    [Header("Bake / Cleanup")]
    [Tooltip("Checkpoint separation distance after bake. 0 to skip resampling.")]
    public float resampleSpacing = 10f;

    [Tooltip("Connect last checkpoint to first checkpoint?")]
    public bool closeLoop = true;

    [Header("Snap checkpoints to ground?")]
    public bool snapToGround = true;

    [Tooltip("Ground layer to snap to ground (if true).")]
    public LayerMask groundMask = ~0;

    [Tooltip("Ray origin height for snapping to ground.")]
    public float snapRayStartHeight = 5f;

    [Tooltip("Max ray distance. Failure to find point keeps ray origin as checkpoint position.")]
    public float snapMaxDistance = 2f;

    [Header("Spline Guide Bake")]
    public SplineGuideAsset guideAsset;

    [Tooltip("Meters between sampled points on the spline guide.")]
    public float guideSampleSpacing = 1f;

    [Tooltip("In case spacing is tiny.")]
    public int minSamplesPerSegment = 8;

    [Tooltip("Snap the guide to ground too (same rules as checkpoints).")]
    public bool snapGuideToGround = false;

    [Header("Debug")]
    public bool drawDebug = true;
    public float debugPointSize = 0.25f;
    public RecordedPathAsset saveAsset;

    [SerializeField] private List<Vector3> rawPoints = new();

    private bool isRecording;

    private Vector3 lastPos;
    private Vector3 lastDir;

    public IReadOnlyList<Vector3> RawPoints => rawPoints;

    private void Reset()
    {
        // defaults
        minDistance = 8f;
        minTurnAngle = 10f;
        resampleSpacing = 10f;
        minPointSeparation = 2f;
    }

    private void Update()
    {
        if (!isRecording || target == null) return;

        Vector3 pos = target.position;

        if (rawPoints.Count == 0)
        {
            AddPoint(pos);
            lastPos = pos;
            lastDir = target.forward.sqrMagnitude > 0.001f ? target.forward : Vector3.forward;
            return;
        }

        float dist = Vector3.Distance(lastPos, pos);
        if (dist < 0.001f) return;

        Vector3 moveDir = (pos - lastPos).normalized;

        bool movedEnough = dist >= minDistance;

        float turn = Vector3.Angle(lastDir, moveDir);
        bool turnedEnough = turn >= minTurnAngle;

        if (movedEnough || turnedEnough)
        {
            AddPoint(pos);
            lastDir = moveDir;
        }

        lastPos = pos;
    }

    public void StartRecording()
    {
        rawPoints.Clear();

        isRecording = true;

        if (target != null)
        {
            lastPos = target.position;
            lastDir = target.forward.sqrMagnitude > 0.001f ? target.forward : Vector3.forward;
        }
    }

    public void StopRecording()
    {
        isRecording = false;
    }

    private void AddPoint(Vector3 pos)
    {
        if (rawPoints.Count > 0)
        {
            float d = Vector3.Distance(rawPoints[^1], pos);
            if (d < minPointSeparation)
                return;
        }

        rawPoints.Add(pos);
    }

    private void SnapPointsToGround(List<Vector3> points)
    {
        for (int i = 0; i < points.Count; ++i)
        {
            Vector3 start = points[i] + Vector3.up * snapRayStartHeight;

            if (Physics.Raycast(start, Vector3.down, out RaycastHit hit, snapRayStartHeight + 100f, groundMask))
            {
                float snapDist = Mathf.Abs(points[i].y - hit.point.y);

                if (snapDist <= snapMaxDistance)
                    points[i] = hit.point;
            }
        }
    }



    // --------------
    // helper methods
    // --------------



    private static Vector3 GetForwardForIndex(List<Vector3> points, int index, bool loop)
    {
        int next = index + 1;

        if (next >= points.Count)
            next = loop ? 0 : points.Count - 1;

        return (points[next] - points[index]).normalized;
    }

    private static List<Vector3> ResampleByDistance(List<Vector3> points, float spacing, bool loop)
    {
        List<Vector3> result = new();
        if (points.Count < 2) return result;

        int count = points.Count;
        int segCount = loop ? count : count - 1;

        Vector3 current = points[0];
        result.Add(current);

        float distCarry = 0f;

        for (int s = 0; s < segCount; ++s)
        {
            Vector3 a = points[s];
            Vector3 b = points[(s + 1) % count];

            float segLen = Vector3.Distance(a, b);
            if (segLen < 0.001f) continue;

            Vector3 dir = (b - a) / segLen;

            float traveled = 0f;

            while (traveled + (spacing - distCarry) <= segLen)
            {
                float step = (spacing - distCarry);
                traveled += step;

                Vector3 p = a + dir * traveled;
                result.Add(p);

                distCarry = 0f;
            }

            distCarry += (segLen - traveled);
            distCarry = Mathf.Min(distCarry, spacing);
        }

        if (!loop)
        {
            Vector3 last = points[^1];
            if (Vector3.Distance(result[^1], last) > 0.1f)
                result.Add(last);
        }

        return result;
    }

    private static List<Vector3> SampleCatmullRom(List<Vector3> cps, bool loop, float spacingMeters, int minSamplesPerSeg)
    {
        List<Vector3> result = new();
        if (cps.Count < 2) return result;

        // For open tracks, need at least 4 points for "true" CatmullRom
        int count = cps.Count;
        int segCount = loop ? count : count - 1;

        Vector3 lastAdded = cps[0];
        result.Add(lastAdded);

        for (int i = 0; i < segCount; i++)
        {
            // p1->p2 is the segment to sample
            Vector3 p0 = GetControlPoint(cps, i - 1, loop);
            Vector3 p1 = GetControlPoint(cps, i + 0, loop);
            Vector3 p2 = GetControlPoint(cps, i + 1, loop);
            Vector3 p3 = GetControlPoint(cps, i + 2, loop);

            // estimate segment length
            float chord = Vector3.Distance(p1, p2);
            int stepsBySpacing = spacingMeters > 0.01f ? Mathf.CeilToInt(chord / spacingMeters) : minSamplesPerSeg;
            int steps = Mathf.Max(minSamplesPerSeg, stepsBySpacing);

            for (int s = 1; s <= steps; s++)
            {
                float t = s / (float)steps;
                Vector3 p = CatmullRom(p0, p1, p2, p3, t);

                // Enforce approx spacing
                if (spacingMeters > 0.01f)
                {
                    if (Vector3.Distance(lastAdded, p) < spacingMeters * 0.5f)
                        continue;
                }

                result.Add(p);
                lastAdded = p;
            }
        }

        // For open tracks, ensure end exactly at last point
        if (!loop)
        {
            Vector3 end = cps[^1];
            if (Vector3.Distance(result[^1], end) > 0.01f)
                result.Add(end);
        }

        return result;
    }

    private static Vector3 GetControlPoint(List<Vector3> cps, int index, bool loop)
    {
        int count = cps.Count;

        if (loop)
        {
            int i = index % count;
            if (i < 0) i += count;
            return cps[i];
        }

        // Clamp ends for open splines (duplicate edge points)
        if (index < 0) return cps[0];
        if (index >= count) return cps[count - 1];
        return cps[index];
    }

    private static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float t2 = t * t;
        float t3 = t2 * t;

        return 0.5f * (
            (2f * p1) +
            (-p0 + p2) * t +
            (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
            (-p0 + 3f * p1 - 3f * p2 + p3) * t3
        );
    }



    // ------------
    // Asset Saving / Loading / Baking
    // ------------



    public TrackPath BakeCheckpoints(string pathName = "Baked Track Path")
    {
        if (rawPoints.Count < 2)
        {
            Debug.LogWarning("Not enough points to bake. Record more points first.");
            return null;
        }

        List<Vector3> points = new List<Vector3>(rawPoints);

        if (snapToGround)
            SnapPointsToGround(points);

        if (resampleSpacing > 0.1f)
            points = ResampleByDistance(points, resampleSpacing, closeLoop);

        GameObject go = new GameObject(pathName);
        TrackPath trackPath = go.AddComponent<TrackPath>();

        for (int i = 0; i < points.Count; i++)
        {
            GameObject cp = new GameObject($"CP_{i:000}");
            cp.transform.SetParent(go.transform);
            cp.transform.position = points[i];

            Vector3 forward = GetForwardForIndex(points, i, closeLoop);
            if (forward.sqrMagnitude > 0.001f)
                cp.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
        }

        trackPath.RefreshPoints();

        return trackPath;
    }

    public void BakeGuideFromCurrentRaw()
    {
        if (guideAsset == null)
        {
            Debug.LogWarning("No guideAsset assigned.");
            return;
        }

        if (rawPoints == null || rawPoints.Count < 2)
        {
            Debug.LogWarning("Not enough raw points to bake guide.");
            return;
        }

        List<Vector3> cps = new List<Vector3>(rawPoints);

        if (snapToGround)
            SnapPointsToGround(cps);

        if (resampleSpacing > 0.1f)
            cps = ResampleByDistance(cps, resampleSpacing, closeLoop);

        // Now build Catmull–Rom sampled guide
        List<Vector3> guidePts = SampleCatmullRom(cps, closeLoop, guideSampleSpacing, minSamplesPerSegment);

        if (snapGuideToGround && snapToGround)
            SnapPointsToGround(guidePts);

        // Write to asset
        guideAsset.points.Clear();
        guideAsset.points.AddRange(guidePts);
        guideAsset.RebuildCumulative();
        guideAsset.isLoop = closeLoop;

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(guideAsset);
        UnityEditor.AssetDatabase.SaveAssets();
#endif

        Debug.Log($"Baked guide: {guideAsset.points.Count} points, length ~{guideAsset.totalLength:F1}m");
    }

    public void SaveCheckpointsToAsset()
    {
        if (saveAsset == null)
        {
            Debug.LogWarning("No saveAsset assigned.");
            return;
        }

        saveAsset.points.Clear();
        saveAsset.points.AddRange(rawPoints);

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(saveAsset);
        UnityEditor.AssetDatabase.SaveAssets();
#endif
    }

    public void LoadCheckpointsFromAsset()
    {
        if (saveAsset == null)
        {
            Debug.LogWarning("No saveAsset assigned.");
            return;
        }

        rawPoints.Clear();
        rawPoints.AddRange(saveAsset.points);
    }

    public void BakeGuideFromAsset()
    {
        LoadCheckpointsFromAsset();
        BakeGuideFromCurrentRaw();
    }

    public void BakeCheckpointsFromAsset()
    {
        LoadCheckpointsFromAsset();
        BakeCheckpoints();
    }

    private void OnDrawGizmos()
    {
        if (!drawDebug) return;
        if (rawPoints == null || rawPoints.Count == 0) return;

        Gizmos.matrix = Matrix4x4.identity;

        for (int i = 0; i < rawPoints.Count; i++)
        {
            Gizmos.DrawSphere(rawPoints[i], debugPointSize);

            if (i < rawPoints.Count - 1)
                Gizmos.DrawLine(rawPoints[i], rawPoints[i + 1]);
        }
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(TrackRecorderBaker))]
public class TrackRecorderBakerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        TrackRecorderBaker baker = (TrackRecorderBaker)target;

        GUILayout.Space(10);

        using (new GUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Start Recording"))
                baker.StartRecording();

            if (GUILayout.Button("Stop Recording"))
                baker.StopRecording();

            if (GUILayout.Button("Save Recording To Asset"))
                baker.SaveCheckpointsToAsset();
        }

        if (GUILayout.Button("Bake Checkpoints From Asset"))
            baker.BakeCheckpointsFromAsset();

        if (GUILayout.Button("Bake Spline Guide From Asset"))
            baker.BakeGuideFromAsset();
    }
}
#endif
