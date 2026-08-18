using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;

[EditorTool("Prefab Painter")]
public class PrefabPainter : EditorTool
{
    private static PrefabPainterSettings settings;

    private Vector3 lastPaintPos;
    private bool hasLastPaintPos;

    public override GUIContent toolbarIcon => new GUIContent("P");

    public override void OnActivated()
    {
        if (settings == null)
        {
            string[] guids = AssetDatabase.FindAssets("t:PrefabPainterSettings");

            if (guids.Length > 0)
            {
                settings = AssetDatabase.LoadAssetAtPath<PrefabPainterSettings>(AssetDatabase.GUIDToAssetPath(guids[0]));
            }
        }

        hasLastPaintPos = false;
    }

    public override void OnToolGUI(EditorWindow window)
    {
        if (settings == null)
        {
            Handles.BeginGUI();

            GUILayout.BeginArea(new Rect(10, 10, 300, 60), GUI.skin.window);

            GUILayout.Label("No Painter Settings asset found.");

            if (GUILayout.Button("Create Settings"))
            {
                settings = ScriptableObject.CreateInstance<PrefabPainterSettings>();

                AssetDatabase.CreateAsset(
                    settings,
                    "Assets/PrefabPainterSettings.asset");

                AssetDatabase.SaveAssets();
            }

            GUILayout.EndArea();
            Handles.EndGUI();
            return;
        }

        DrawOverlay();

        Event e = Event.current;

        if (e.alt)
            return;

        Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, settings.layerMask))
            return;

        DrawPreview(hit);

        if (e.type == EventType.MouseDown &&
            e.button == 0)
        {
            Place(hit.point, hit.normal);

            hasLastPaintPos = true;
            lastPaintPos = hit.point;

            e.Use();
        }

        if (settings.continuousPaint &&
            e.type == EventType.MouseDrag &&
            e.button == 0)
        {
            if (!hasLastPaintPos ||
                Vector3.Distance(hit.point, lastPaintPos) >= settings.spacing)
            {
                Place(hit.point, hit.normal);

                lastPaintPos = hit.point;
                hasLastPaintPos = true;
            }

            e.Use();
        }

        if (e.type == EventType.MouseUp)
        {
            hasLastPaintPos = false;
        }
    }

    private void Place(Vector3 position, Vector3 normal, string undoName = "Painted Prefab")
    {
        if (settings.prefab == null)
            return;

        if (Vector3.Angle(normal, Vector3.up) > settings.maxSlope)
            return;

        GameObject obj =
            (GameObject)PrefabUtility.InstantiatePrefab(settings.prefab);

        Undo.RegisterCreatedObjectUndo(obj, undoName);

        if (settings.parent != null)
            Undo.SetTransformParent(obj.transform, settings.parent, "Prefab Parent");

        obj.transform.position = position;

        Quaternion align =
            Quaternion.FromToRotation(Vector3.up, normal);

        Quaternion spin =
            Quaternion.AngleAxis(Random.Range(0, 360f), normal);

        obj.transform.rotation = spin * align;

        float scale =
            Random.Range(settings.minScale, settings.maxScale);

        obj.transform.localScale *= scale;
    }

    private void DrawPreview(RaycastHit hit)
    {
        Handles.color = Color.green;

        Handles.DrawWireDisc(
            hit.point,
            hit.normal,
            0.25f);

        Handles.ArrowHandleCap(
            0,
            hit.point,
            Quaternion.LookRotation(hit.normal),
            0.5f,
            EventType.Repaint);
    }

    private void DrawOverlay()
    {
        Handles.BeginGUI();

        GUILayout.BeginArea(
            new Rect(10, 10, 260, 220),
            GUI.skin.window);

        GUILayout.Label("Prefab Painter", EditorStyles.boldLabel);

        settings.prefab =
            (GameObject)EditorGUILayout.ObjectField(
                "Prefab",
                settings.prefab,
                typeof(GameObject),
                false);

        settings.parent =
            (Transform)EditorGUILayout.ObjectField(
                "Parent",
                settings.parent,
                typeof(Transform),
                true);

        settings.layerMask =
            LayerMaskField("Layer Mask", settings.layerMask);

        settings.spacing =
            EditorGUILayout.FloatField(
                "Spacing",
                settings.spacing);

        settings.continuousPaint =
            EditorGUILayout.Toggle(
                "Drag Paint",
                settings.continuousPaint);

        settings.minScale =
            EditorGUILayout.FloatField(
                "Min Scale",
                settings.minScale);

        settings.maxScale =
            EditorGUILayout.FloatField(
                "Max Scale",
                settings.maxScale);

        if (GUILayout.Button("Fill Selected Object"))
        {
            FillSelectedObject();
        }

        if (GUI.changed)
            EditorUtility.SetDirty(settings);

        GUILayout.EndArea();

        Handles.EndGUI();
    }

    private LayerMask LayerMaskField(string label, LayerMask layerMask)
    {
        var layers = UnityEditorInternal.InternalEditorUtility.layers;
        int mask = EditorGUILayout.MaskField(label, layerMask.value, layers);
        layerMask.value = mask;
        return layerMask;
    }

    private void FillSelectedObject()
    {
        if (Selection.activeGameObject == null)
        {
            Debug.LogWarning("Select a Terrain or Collider.");
            return;
        }

        Terrain terrain = Selection.activeGameObject.GetComponent<Terrain>();

        if (terrain != null)
        {
            FillTerrain(terrain);
            return;
        }

        Collider collider = Selection.activeGameObject.GetComponent<Collider>();

        if (collider != null)
        {
            FillCollider(collider);
            return;
        }

        Debug.LogWarning("Selected object has no Terrain or Collider.");
    }

    private void FillTerrain(Terrain terrain)
    {
        TerrainData data = terrain.terrainData;

        Vector3 origin = terrain.transform.position;
        Vector3 size = data.size;

        int undoGroup = Undo.GetCurrentGroup();

        Undo.SetCurrentGroupName("Fill Terrain");

        for (float x = 0; x < size.x; x += settings.spacing)
        {
            for (float z = 0; z < size.z; z += settings.spacing)
            {
                Vector2 jitter =
                    Random.insideUnitCircle * settings.spacing * 0.35f;

                float worldX = origin.x + x + jitter.x;
                float worldZ = origin.z + z + jitter.y;

                float u = Mathf.Clamp01((worldX - origin.x) / size.x);
                float v = Mathf.Clamp01((worldZ - origin.z) / size.z);

                Vector3 position = new Vector3(
                    worldX,
                    terrain.SampleHeight(new Vector3(worldX, 0, worldZ)) + origin.y,
                    worldZ);

                Vector3 normal =
                    data.GetInterpolatedNormal(u, v);

                Place(position, normal, "Fill Terrain");
            }
        }

        Undo.CollapseUndoOperations(undoGroup);
    }

    private void FillCollider(Collider collider)
    {
        Bounds bounds = collider.bounds;

        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Fill Collider");

        for (float x = bounds.min.x; x < bounds.max.x; x += settings.spacing)
        {
            for (float z = bounds.min.z; z < bounds.max.z; z += settings.spacing)
            {
                Vector2 jitter =
                    Random.insideUnitCircle * settings.spacing * 0.35f;

                Vector3 rayOrigin = new Vector3(
                    x + jitter.x,
                    bounds.max.y + 1f,
                    z + jitter.y);

                if (collider.Raycast(
                    new Ray(rayOrigin, Vector3.down),
                    out RaycastHit hit,
                    bounds.size.y + 2f))
                {
                    Place(hit.point, hit.normal, "Fill Collider");
                }
            }
        }

        Undo.RegisterFullObjectHierarchyUndo(
            settings.parent != null ? settings.parent.gameObject : collider.gameObject,
            "Fill Collider");

        Undo.CollapseUndoOperations(undoGroup);
    }
}
