using System.Collections.Generic;
using UnityEngine;

public class CarUpgrades : MonoBehaviour
{
    private List<CarStatModifier> modifiers = new();
    public List<CarStatModifier> Upgrades => modifiers;

    public void AddSingleModifier(CarStatModifier modifier)
    {
        if (modifier == null) return;
        if (modifiers.Contains(modifier)) return;

        modifiers.Add(modifier);
    }

    public void AddModifierList(List<CarStatModifier> modifierList)
    {
        if (modifierList == null) return;
        if (modifierList.Count == 0) return;

        modifiers = modifierList;
    }

    public void ClearModifierList()
    {
        modifiers.Clear();
    }
}
