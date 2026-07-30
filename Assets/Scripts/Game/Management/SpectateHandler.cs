using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpectateHandler : MonoBehaviour
{
    private bool isSpectateActive = false;

    private List<Transform> activeFollowPoints = new();
    private Dictionary<CarDriver, Transform> driverFollowPoints = new();

    private bool changedSpectateTarget;

    private int currentTargetIndex = 0;

    private void Start()
    {
        RaceProgressManager.Instance.OnDriverFinished += OnDriverFinished;

        List<CarDriver> drivers = (List<CarDriver>)MatchManager.Instance.Drivers;

        for (int i = 0; i < drivers.Count; i++)
        {
            CarDriver driver = drivers[i];
            Transform point = driver.Car.CameraTarget;

            driverFollowPoints[driver] = point;
            activeFollowPoints.Add(point);
        }
    }

    private void OnDriverFinished(CarDriver driver)
    {
        if (!driverFollowPoints.TryGetValue(driver, out Transform point))
            return;

        StartCoroutine(HandleFinishCamera(point));

        activeFollowPoints.Remove(point);

        if (!driver.IsPlayer || isSpectateActive)
            return;

        isSpectateActive = true;
    }

    private void Update()
    {
        if (!isSpectateActive)
            return;

        InputState input = PlayerInputCarControl.Instance.GetInput();

        if (input.Steer > 0.9f && !changedSpectateTarget)
        {
            ChangeSpectateTarget(true);
            changedSpectateTarget = true;
        }
        else if (input.Steer < -0.9f && !changedSpectateTarget)
        {
            ChangeSpectateTarget(false);
            changedSpectateTarget = true;
        }
        else if (Mathf.Abs(input.Steer) < 0.2f)
        {
            changedSpectateTarget = false;
        }
    }

    private void ChangeSpectateTarget(bool isPositive)
    {
        int change = isPositive ? 1 : -1;

        if (activeFollowPoints.Count == 0) return;

        currentTargetIndex = (currentTargetIndex + change + activeFollowPoints.Count) % activeFollowPoints.Count;

        Transform target = activeFollowPoints[currentTargetIndex];

        CameraController.Instance.Initialise(target, target.root.GetComponent<Rigidbody>());
        CameraController.Instance.TransitionToGameCam();
    }

    private IEnumerator HandleFinishCamera(Transform point)
    {
        if (CameraController.Instance.CamFollowPoint == point)
        {
            CameraController.Instance.Denitialise();
        }

        yield return new WaitForSeconds(2f);

        if (CameraController.Instance.CamFollowPoint == null)
        {
            ChangeSpectateTarget(true);
        }
    }
}
