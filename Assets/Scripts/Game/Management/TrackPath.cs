using UnityEngine;

public class TrackPath : MonoBehaviour
{
    private Transform[] points;

    public Transform[] Points => points;

    private void Awake()
    {
        RefreshPoints();
    }

    private void OnValidate()
    {
        RefreshPoints();
    }

    public void RefreshPoints()
    {
        points = new Transform[transform.childCount];
        for (int i = 0; i < points.Length; i++)
            points[i] = transform.GetChild(i);
    }

    public int GetClosestIndex(Vector3 worldPos)
    {
        int best = 0;
        float bestDistSqr = float.PositiveInfinity;

        for (int i = 0; i < points.Length; i++)
        {
            float d = (points[i].position - worldPos).sqrMagnitude;

            if (d < bestDistSqr)
            {
                bestDistSqr = d;
                best = i;
            }
        }

        return best;
    }

    public int GetLookAheadIndex(int currentIndex, int stepsAhead)
    {
        if (points.Length == 0) return 0;

        return (currentIndex + stepsAhead) % points.Length;
    }
}
