using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new Spline Guide", menuName = "Scriptable Objects/Tools/Spline Guide Asset")]
public class SplineGuideAsset : ScriptableObject
{
    public List<Vector3> points = new();
    public List<float> cumulative = new();
    public float totalLength;
    public bool isLoop;

    public void RebuildCumulative()
    {
        cumulative.Clear();

        float dist = 0f;
        cumulative.Add(dist);

        for (int i = 1; i < points.Count; i++)
        {
            dist += Vector3.Distance(points[i - 1], points[i]);
            cumulative.Add(dist);
        }

        totalLength = dist;
    }
}
