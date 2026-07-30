using UnityEngine;

[CreateAssetMenu(fileName = "new Weapon Definition", menuName = "Scriptable Objects/Weapons/Weapon Definition")]
public class WeaponDefinition : ScriptableObject
{
    public string weaponId;

    [TextArea(1, 5)]
    public string description;

    public GameObject weaponPrefab;
    public WeaponSocket.WeaponType type;
    public string displayName;
    public Sprite icon;
}
