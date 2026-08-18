using UnityEngine;

[CreateAssetMenu(menuName = "Tools/Prefab Painter Settings")]
public class PrefabPainterSettings : ScriptableObject
{
    public GameObject prefab;

    public LayerMask layerMask;

    [Min(0.5f)]
    public float spacing;

    public bool continuousPaint;

    public float minScale = 0.9f;
    public float maxScale = 1.1f;

    public float maxSlope = 45f;

    public Transform parent;
}
