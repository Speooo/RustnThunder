using UnityEngine;

[CreateAssetMenu(fileName = "new CarStatModifier", menuName = "Scriptable Objects/Car/Car Stat Modifier")]
public class CarStatModifier : ScriptableObject
{
    public string upgradeId;
    public Tier tier;
    public Stat stat;
    public float value;

    public enum Stat
    {
        Engine,
        TopSpeed,
        Steering,
        Brakes,
        TireGrip,
    }

    public enum Tier
    {
        Tier1,
        Tier2,
        Tier3
    }
}
