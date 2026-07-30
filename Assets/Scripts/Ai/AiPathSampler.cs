using System.Collections.Generic;
using UnityEngine;

public class AiPathSampler
{
    private readonly int searchWindow = 40;

    public int CurrentNearestIndex => currentNearestIndex;

    private List<Vector3> points;
    private int currentNearestIndex;

    public void InitialisePath(List<Vector3> newPoints, int index)
    {
        points = newPoints;
        currentNearestIndex = index;
    }

    public void ResetPath(int index)
    {
        currentNearestIndex = index;
    }

    public void UpdateNearestIndex(Vector3 position)
    {
        if (points == null)
        {
            currentNearestIndex = 0;
            return;
        }

        int bestIndex = currentNearestIndex;
        float bestSqrDistance = (points[currentNearestIndex] - position).sqrMagnitude;

        for (int i = -searchWindow; i <= searchWindow; i++)
        {
            int index = WrapIndex(currentNearestIndex + i, points.Count);
            float sqrDistance = (points[index] - position).sqrMagnitude;

            if (sqrDistance < bestSqrDistance)
            {
                bestSqrDistance = sqrDistance;
                bestIndex = index;
            }
        }

        currentNearestIndex = bestIndex;
    }

    public Vector3 GetPoint(int index)
    {
        if (points == null)
            return Vector3.zero;

        index = WrapIndex(index, points.Count);
        return points[index];
    }

    public Vector3 GetForward(int index)
    {
        if (points == null)
            return Vector3.forward;

        int currentIndex = WrapIndex(index, points.Count);
        int nextIndex = WrapIndex(currentIndex + 1, points.Count);

        Vector3 forward = (points[nextIndex] - points[currentIndex]).normalized;

        if (forward.sqrMagnitude < 0.0001f)
            return Vector3.forward;

        return forward;
    }

    public int GetLookaheadIndex(int startIndex, float lookaheadDistance)
    {
        if (points == null)
            return 0;

        startIndex = WrapIndex(startIndex, points.Count);

        float travelled = 0f;
        int currentIndex = startIndex;
        int maxSteps = points.Count; // safety

        for (int step = 0; step < maxSteps; step++)
        {
            int nextIndex = WrapIndex(currentIndex + 1, points.Count);

            float segmentLength = Vector3.Distance(points[currentIndex], points[nextIndex]);
            travelled += segmentLength;

            currentIndex = nextIndex;

            if (travelled >= lookaheadDistance)
                break;
        }

        return currentIndex;
    }

    private int WrapIndex(int index, int length)
    {
        if (length <= 0)
            return 0;

        index %= length;

        if (index < 0)
            index += length;

        return index;
    }
}
