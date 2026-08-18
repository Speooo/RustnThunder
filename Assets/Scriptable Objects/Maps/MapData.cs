using UnityEngine;

[CreateAssetMenu(fileName = "new Map", menuName = "Scriptable Objects/New Map")]
public class MapData : ScriptableObject
{
    public string displayName;
    public string sceneName;
    public int unlockRequirement;
}
