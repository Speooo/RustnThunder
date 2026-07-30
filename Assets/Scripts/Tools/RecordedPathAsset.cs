using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new RecordedPathAsset", menuName = "Scriptable Objects/Tools/Recorded Path Asset")]
public class RecordedPathAsset : ScriptableObject
{
    public List<Vector3> points = new();
}
