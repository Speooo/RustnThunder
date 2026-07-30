using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WeaponDatabase : MonoBehaviour
{
    [SerializeField] private List<WeaponDefinition> weaponList;

    private Dictionary<string, WeaponDefinition> byId;

    private void Awake()
    {
        BuildIdLookup();
    }

    private void BuildIdLookup()
    {
        byId = new Dictionary<string, WeaponDefinition>();

        for (int i = 0; i < weaponList.Count; i++)
        {
            WeaponDefinition weapon = weaponList[i];

            if (weapon == null || string.IsNullOrEmpty(weapon.weaponId)) continue;

            byId[weapon.weaponId] = weapon;
        }
    }

    public WeaponDefinition GetById(string id)
    {
        if (string.IsNullOrEmpty(id)) 
            return null;

        if (byId == null)
            BuildIdLookup();

        byId.TryGetValue(id, out WeaponDefinition weapon);

        return weapon;
    }

    public WeaponDefinition Get(int index)
    {
        return weaponList[index];
    }

    public IReadOnlyList<WeaponDefinition> GetList()
    {
        return weaponList;
    }

    public WeaponDefinition GetRandom()
    {
        int index = Random.Range(0, weaponList.Count);

        return weaponList[index];
    }

    public WeaponDefinition GetRandomValid()
    {
        List<WeaponDefinition> validWeapons = weaponList
            .Where(w => 
            w.type == WeaponSocket.WeaponType.Door || 
            w.type == WeaponSocket.WeaponType.Bonnet)
            .ToList();

        if (validWeapons.Count == 0)
            return null;

        return validWeapons[Random.Range(0, validWeapons.Count)];
    }
}
