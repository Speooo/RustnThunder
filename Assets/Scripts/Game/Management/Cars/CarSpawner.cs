using UnityEngine;

public class CarSpawner : MonoBehaviour
{
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private SplineGuideAsset guide;
    [SerializeField] private GameObject basePlayerCarPrefab;
    [SerializeField] private GameObject baseBotCarPrefab;
    [SerializeField] private LayerMask groundLayer;

    private CarBuilder builder;

    private void Awake()
    {
        builder = GetComponent<CarBuilder>();
    }

    public CarController SpawnCar(CarDriver driver, bool isRespawn)
    {
        // orientation
        Vector3 spawnPosition = isRespawn ? ReturnViablePosition(driver.ClosestGuideIndex) : spawnPoints[driver.Id].position;
        Quaternion rotation = isRespawn ? CalculateRespawnOrientation(driver.ClosestGuideIndex) : spawnPoints[driver.Id].rotation;

        // player or Ai root spawn
        GameObject prefab = driver.IsPlayer ? basePlayerCarPrefab : baseBotCarPrefab;
        GameObject car = Instantiate(prefab, spawnPosition, rotation);

        CarController controller = car.GetComponent<CarController>();

        if (!driver.IsPlayer)
        {
            AiDriver aiDriver = car.GetComponent<AiDriver>();
            controller.InitialiseCarController(aiDriver);

            Transform visualRoot = null;

            foreach (Transform child in car.transform)
            {
                if (!child.CompareTag("Car Visual"))
                    continue;

                visualRoot = child;
            }

            if (visualRoot == null)
            {
                Debug.LogError("Could not find a child Car Visual tag for a bot car.");
                return null;
            }

            builder.BuildRandomised(visualRoot);

            aiDriver.SetPath(guide, driver.ClosestGuideIndex);
        }
        else
        {
            controller.InitialiseCarController(PlayerInputCarControl.Instance);

            Transform visualRoot = null;

            foreach (Transform child in car.transform)
            {
                if (!child.CompareTag("Car Visual"))
                    continue;

                visualRoot = child;
            }

            if (visualRoot == null)
            {
                Debug.LogError("Could not find a child Car Visual tag.");
                return null;
            }

            if (SaveSystem.HasValidCarRecipe() && SaveSystem.TryLoad(out SaveData data))
                builder.BuildFromRecipe(data.activeCarRecipe, visualRoot);
            else
                builder.BuildRandomised(visualRoot);
        }

        controller.ConfigureCarStats();

        return controller;
    }

    private Quaternion CalculateRespawnOrientation(int closestIndex)
    {
        int count = guide.points.Count;
        if (count < 2) return Quaternion.identity;

        int next = closestIndex + 1;
        if (guide.isLoop) next %= count;
        else next = Mathf.Min(next, count - 1);

        int prev = closestIndex - 1;
        if (guide.isLoop) { if (prev < 0) prev += count; }
        else prev = Mathf.Max(prev, 0);

        // Use prev->next to get a stable tangent
        Vector3 from = guide.points[prev];
        Vector3 to = guide.points[next];

        Vector3 dir = (to - from);
        dir.y = 0;

        return Quaternion.LookRotation(dir, Vector3.up);
    }

    private Vector3 ReturnViablePosition(int closestIndex)
    {
        int attempts = 20;
        Vector3 position = guide.points[closestIndex];

        if (Physics.Raycast(position + Vector3.up, Vector3.down, 3f, groundLayer))
        {
            return position;
        }
        else
        {
            do
            {
                position = guide.points[closestIndex - 5 % guide.points.Count];
                attempts--;
            }
            while (!(Physics.Raycast(position + Vector3.up, Vector3.down, 3f, groundLayer)) && attempts > 0);
        }

        return position;
    }
}
