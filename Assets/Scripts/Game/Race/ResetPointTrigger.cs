using UnityEngine;

public class ResetPointTrigger : MonoBehaviour
{
    public Vector3 closestSplinePoint { get; private set; }
    public int closestSplineIndex { get; private set; }

    private void Start()
    {
        RaceProgressManager rpm = RaceProgressManager.Instance;
        int count = rpm.Guide.points.Count;
        closestSplineIndex = rpm.FindClosestIndexRaw(transform.position);
        closestSplinePoint = rpm.Guide.points[closestSplineIndex];
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.root.TryGetComponent<CarResetHandler>(out CarResetHandler resetHandler))
        {
            resetHandler.UpdateCheckpoint(this);
        }
    }
}
