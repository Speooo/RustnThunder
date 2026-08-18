using System.Collections;
using UnityEngine;

public class CarResetHandler : MonoBehaviour
{
    [SerializeField] private GameObject destroyedCar;
    [SerializeField] private SoundDefinition destroyedSfx;
    [SerializeField] private float stuckCheckDuration;
    [SerializeField] private LayerMask trackBoundsLayer;

    private GameObject carVisual;


    private Rigidbody rb;
    private CarController controller;
    private CarHealth health;
    private CarDriver driver;

    private AiDriver ai;

    private ResetPointTrigger currentRespawnPoint;

    private float offBoundsCheckTimer;
    private float offBoundsTimer;
    private float stuckCheckTimer;
    private bool isOnPath;

    private bool isDead;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<CarController>();
        health = GetComponent<CarHealth>();
        driver = controller.Driver;
        TryGetComponent<AiDriver>(out ai);

        carVisual = transform.GetComponentInChildren<CarSockets>().gameObject;
    }

    public void UpdateCheckpoint(ResetPointTrigger point)
    {
        currentRespawnPoint = point;
    }

    private void Update()
    {
        if (isDead || controller.Input.IsInputLocked || currentRespawnPoint == null) return;

        offBoundsCheckTimer += Time.deltaTime;

        if (offBoundsCheckTimer > 0.75f)
        {
            isOnPath = (Physics.CheckSphere(transform.position, 4f, trackBoundsLayer, QueryTriggerInteraction.Collide)); //Debug.Log(isOnPath);

            offBoundsCheckTimer = 0f;
        }

        if (!isOnPath)
        {
            offBoundsTimer += Time.deltaTime;

            if (offBoundsTimer > 2f)
            {
                health.Die();
            }
        }
        else
        {
            offBoundsTimer = 0f;
        }

        if (rb.linearVelocity.magnitude < 1)
        {
            stuckCheckTimer += Time.deltaTime;

            if (stuckCheckTimer > stuckCheckDuration)
            {
                health.Die();
                stuckCheckTimer = 0f;
            }
        }
        else
            stuckCheckTimer = 0f;
    }

    private void ResetCar()
    {
        if (currentRespawnPoint == null)
            return;

        carVisual.SetActive(true);
        destroyedCar.SetActive(false);

        rb.Move(currentRespawnPoint.transform.parent.position + Vector3.up * 0.5f, currentRespawnPoint.transform.parent.rotation);

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        driver.ClosestGuideIndex = currentRespawnPoint.closestSplineIndex;

        if (ai != null)
            ai.ResetPath(currentRespawnPoint.closestSplineIndex);

        rb.isKinematic = false;

        controller.Input.SetInputLocked(false);

        isOnPath = true;
        isDead = false;
    }

    [ContextMenu("Kill car")]
    public void BeginCarDestruction()
    {
        StartCoroutine(CarDestruction());
    }

    public IEnumerator CarDestruction()
    {
        if (isDead) yield break;

        isDead = true;
        controller.Input.SetInputLocked(true);

        if (carVisual == null)
            carVisual = transform.GetComponentInChildren<CarSockets>().gameObject;

        carVisual.SetActive(false);
        destroyedCar.SetActive(true);
        AudioManager.PlayAtPosition(destroyedSfx, transform.position);

        yield return new WaitForSeconds(3f);

        ResetCar();
    }
}
