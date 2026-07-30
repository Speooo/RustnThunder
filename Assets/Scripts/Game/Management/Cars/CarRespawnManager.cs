using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarRespawnManager : MonoBehaviour
{
    [SerializeField] private CarSpawner spawner;

    private List<CarDriver> drivers;

    public void InitialiseRespawning(List<CarDriver> carDrivers)
    {
        drivers = carDrivers;

        if (drivers.Count < 1)
        {
            Debug.LogError("no drivers were initialised into the respawn system.");
            return;
        }

        for (int i = 0; i < drivers.Count; i++)
        {
            SpawnForDriver(carDrivers[i], false);
        }
    }

    private void SpawnForDriver(CarDriver driver, bool isRespawn)
    {
        CarController controller = spawner.SpawnCar(driver, isRespawn);

        if (controller == null)
        {
            Debug.LogError("respawn manager couldnt locate a car controller on the car waiting to be spawned");
            return;
        }

        controller.SetDriver(driver);
        driver.Car = controller;

        //CarIntegrity car = controller.GetComponent<CarIntegrity>();
        //car.OnCarDestroyed += HandleCarDestroyed;
    }

    //private void HandleCarDestroyed()
    //{
    //    CarController controller = car.GetComponent<CarController>();

    //    if (car == null || controller == null)
    //    {
    //        Debug.LogError("respawn manager couldnt locate the car integrity on the destroyed car");
    //        return;
    //    }

    //    car.OnCarDestroyed -= HandleCarDestroyed;

    //    CarDriver driver = controller.Driver;
    //    driver.Car = null;

    //    StartCoroutine(BeginCarRespawn(driver));
    //}

    private IEnumerator BeginCarRespawn(CarDriver driver)
    {
        yield return new WaitForSeconds(5f); // time before respawn

        if (MatchManager.Instance.CurrentMatchPhase == MatchManager.MatchPhase.Finished)
            yield break;

        SpawnForDriver(driver, true);
    }
}
