using System.Collections.Generic;
using UnityEngine;

public class CarHealth : MonoBehaviour
{
    private CarResetHandler carResetHandler;

    private int maxHealth = 100;
    private int currentHealth;

    private CarVFXHandler[] vfx;
    private List<CarVFXHandler> smokeAvailable = new();
    private CarVFXHandler fire;

    int segmentSize;
    int previousSegmentsLost = 0;

    private void Awake()
    {
        carResetHandler = GetComponent<CarResetHandler>();

        currentHealth = maxHealth;
    }

    private void Start()
    {
        vfx = GetComponentsInChildren<CarVFXHandler>(true);

        foreach (var v in vfx)
        {
            if (v.Type == CarVFXHandler.VFXType.Smoke)
                smokeAvailable.Add(v);
            else
                fire = v;
        }

        segmentSize = maxHealth / 5;
    }

    public void ReceiveDamage(int amount)
    {
        currentHealth -= amount;

        int segmentsLost = Mathf.FloorToInt((maxHealth - currentHealth) / segmentSize);

        while (previousSegmentsLost < segmentsLost)
        {
            if (previousSegmentsLost == 3)
            {
                fire.EnableVFX();
            }
            else if (smokeAvailable.Count > 0)
            {
                int index = Random.Range(0, smokeAvailable.Count);
                smokeAvailable[index].EnableVFX();
                smokeAvailable.RemoveAt(index);
            }

            previousSegmentsLost++;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal()
    {
        currentHealth = maxHealth;

        previousSegmentsLost = 0;

        foreach (var v in vfx)
            v.DisableVFX();

        foreach (var v in vfx)
        {
            smokeAvailable.Clear();
            if (v.Type == CarVFXHandler.VFXType.Smoke)
                smokeAvailable.Add(v);
        }
    }

    public void Die()
    {
        foreach (var v in vfx)
            v.DisableVFX();

        foreach (var v in vfx)
        {
            smokeAvailable.Clear();
            if (v.Type == CarVFXHandler.VFXType.Smoke)
                smokeAvailable.Add(v);
        }

        carResetHandler.BeginCarDestruction();
        currentHealth = maxHealth;
        previousSegmentsLost = 0;
    }
}
