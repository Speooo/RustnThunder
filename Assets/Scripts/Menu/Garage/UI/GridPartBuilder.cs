using System.Collections.Generic;
using UnityEngine;

public class GridPartBuilder : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private CarEditor editor;
    [SerializeField] private Type type;

    [Header("Car Part Type")]
    [SerializeField] private PartType partType;

    [Header("UI")]
    [SerializeField] private Transform contentRoot;
    [SerializeField] private PartButtonView buttonPrefab;

    private readonly List<PartButtonView> spawned = new();

    private int builtForFitmentVersion = -1;
    private bool builtOnce;

    private enum Type
    {
        CarPart,
        Weapon,
        Mod,
    }

    private void Awake()
    {
        if (editor == null) 
            return;

        editor.OnFitmentChanged += _ => builtForFitmentVersion = -1;
    }

    private void OnEnable()
    {
        EnsureBuilt();
    }

    private void EnsureBuilt()
    {
        if (editor == null) 
            return;

        int currentVersion = editor.FitmentVersion;

        if (builtOnce && currentVersion == builtForFitmentVersion)
            return;

        Rebuild();
        builtOnce = true;
        builtForFitmentVersion = currentVersion;
    }

    private void Rebuild()
    {
        // destroy out of date buttons and clear spawned list
        for (int i = 0; i < spawned.Count; i++)
        {
            if (spawned[i] != null)
                Destroy(spawned[i].gameObject);
        }
        spawned.Clear();

        switch (type)
        {
            case Type.CarPart:
                BindCarParts();
                break;
            case Type.Weapon:
                BindWeapons();
                break;
        }
    }

    private void BindCarParts()
    {
        IReadOnlyList<CarPartDefinition> partList = editor.PartDatabase.GetList(partType);
        if (partList == null || partList.Count == 0) return;

        for (int i = 0; i < partList.Count; i++)
        {
            CarPartDefinition part = partList[i];
            if (part == null) continue;

            PartButtonView view = Instantiate(buttonPrefab, contentRoot);
            spawned.Add(view);

            view.BindPart(part, () => editor.TryInsertPart(part));
        }
    }

    private void BindWeapons()
    {
        IReadOnlyList<WeaponDefinition> weaponList = editor.WeaponDatabase.GetList();
        if (weaponList == null || weaponList.Count == 0) return;

        for (int i = 0; i < weaponList.Count; i++)
        {
            WeaponDefinition weapon = weaponList[i];
            if (weapon == null) continue;

            PartButtonView view = Instantiate(buttonPrefab, contentRoot);
            spawned.Add(view);

            view.BindWeapon(weapon, () => editor.TryInsertWeapon(weapon));
        }
    }
}
