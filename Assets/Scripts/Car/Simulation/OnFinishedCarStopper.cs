using System.Collections.Generic;
using UnityEngine;

public class OnFinishedCarStopper : MonoBehaviour
{
    [SerializeField] private List<Behaviour> components;

    public void StopCarComponents()
    {
        foreach (Behaviour comp in components)
        {
            comp.enabled = false;
        }
    }
}
