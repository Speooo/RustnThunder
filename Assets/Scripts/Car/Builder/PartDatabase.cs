using System.Collections.Generic;
using UnityEngine;

public class PartDatabase : MonoBehaviour
{
    [SerializeField] private List<CarPartDefinition> bodyParts;
    [SerializeField] private List<CarPartDefinition> bonnetParts;
    [SerializeField] private List<CarPartDefinition> wheelParts;
    [SerializeField] private List<CarPartDefinition> motorParts;
    [SerializeField] private List<CarPartDefinition> exhaustParts;
    [SerializeField] private List<CarPartDefinition> fenderFrontParts;
    [SerializeField] private List<CarPartDefinition> fenderRearParts;
    [SerializeField] private List<CarPartDefinition> bumperFrontParts;
    [SerializeField] private List<CarPartDefinition> bumperRearParts;

    private Dictionary<string, CarPartDefinition> byId;
    private List<CarPartDefinition> allParts = new();

    private void Awake()
    {
        BuildIdLookup();
    }

    private void BuildIdLookup()
    {
        byId = new Dictionary<string, CarPartDefinition>(256);

        void RegisterList(List<CarPartDefinition> list)
        {
            if (list == null) return;

            for (int i = 0; i < list.Count; i++)
            {
                CarPartDefinition def = list[i];
                if (def == null) continue;
                if (string.IsNullOrEmpty(def.partId)) continue;

                byId[def.partId] = def;
                allParts.Add(def);
            }
        }

        RegisterList(bodyParts);
        RegisterList(bonnetParts);
        RegisterList(wheelParts);
        RegisterList(motorParts);
        RegisterList(exhaustParts);
        RegisterList(fenderFrontParts);
        RegisterList(fenderRearParts);
        RegisterList(bumperFrontParts);
        RegisterList(bumperRearParts);
    }

    public CarPartDefinition GetById(string id)
    {
        if (string.IsNullOrEmpty(id)) 
            return null;

        if (byId == null)
            BuildIdLookup();

        byId.TryGetValue(id, out CarPartDefinition def);
        return def;
    }

    public CarPartDefinition Get(PartType type, int index)
    {
        switch (type)
        {
            case PartType.None:
                return bodyParts[index];

            case PartType.Bonnet:
                return bonnetParts[index];

            case PartType.Wheel:
                return wheelParts[index];

            case PartType.Motor:
                return motorParts[index];

            case PartType.Exhaust:
                return exhaustParts[index];

            case PartType.Fender_Front:
                return fenderFrontParts[index];

            case PartType.Fender_Rear:
                return fenderRearParts[index];

            case PartType.Bumper_Front:
                return bumperFrontParts[index];

            case PartType.Bumper_Rear:
                return bumperRearParts[index];

            default: return null;
        }
    }

    public IReadOnlyList<CarPartDefinition> GetList(PartType type)
    {
        switch (type)
        {
            case PartType.None:         return bodyParts;
            case PartType.Bonnet:       return bonnetParts;
            case PartType.Wheel:        return wheelParts;
            case PartType.Motor:        return motorParts;
            case PartType.Exhaust:      return exhaustParts;
            case PartType.Fender_Front: return fenderFrontParts;
            case PartType.Fender_Rear:  return fenderRearParts;
            case PartType.Bumper_Front: return bumperFrontParts;
            case PartType.Bumper_Rear:  return bumperRearParts;
            default:                    return null;
        }
    }

    public List<CarPartDefinition> GetFullList()
    {
        return allParts;
    }

    public CarPartDefinition GetRandomPart()
    {
        return allParts[Random.Range(0, allParts.Count)];
    }


    // -----
    // debug validation in editor
    // -----

    [ContextMenu("Validate Database")]
    private void ValidateDatabase()
    {
        ValidateList(bodyParts, PartType.None, "Body");
        ValidateList(bonnetParts, PartType.Bonnet, "Bonnet");
        ValidateList(wheelParts, PartType.Wheel, "Wheel");
        ValidateList(motorParts, PartType.Motor, "Motor");
        ValidateList(exhaustParts, PartType.Exhaust, "Exhaust");
        ValidateList(fenderFrontParts, PartType.Fender_Front, "Fender Front");
        ValidateList(fenderRearParts, PartType.Fender_Rear, "Fender Rear");
        ValidateList(bumperFrontParts, PartType.Bumper_Front, "Bumper Front");
        ValidateList(bumperRearParts, PartType.Bumper_Rear, "Bumper Rear");
    }

    private void ValidateList(List<CarPartDefinition> list, PartType expected, string label)
    {
        if (list == null) { Debug.LogWarning($"{label} list is null", this); return; }

        for (int i = 0; i < list.Count; i++)
        {
            var p = list[i];
            if (p == null) { Debug.LogWarning($"{label}[{i}] is null", this); continue; }
            if (p.type != expected) Debug.LogWarning($"{label}[{i}] has type {p.type} (expected {expected}) : {p.name}", p);
            if (string.IsNullOrEmpty(p.partId)) Debug.LogWarning($"{label}[{i}] missing partId : {p.name}", p);
            if (p.prefab == null) Debug.LogWarning($"{label}[{i}] missing prefab : {p.name}", p);
        }

        Debug.Log($"Finished validating {label}.");
    }
}
