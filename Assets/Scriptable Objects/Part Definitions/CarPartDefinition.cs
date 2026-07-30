using UnityEngine;

[CreateAssetMenu(fileName = "new Car Part Definition", menuName = "Scriptable Objects/Car/Car Part")]
public class CarPartDefinition : ScriptableObject
{
    public string partId;
    public PartType type;
    public GameObject prefab;
    public SocketKey socketKey;
    public string displayName;
    public Sprite icon;
}
