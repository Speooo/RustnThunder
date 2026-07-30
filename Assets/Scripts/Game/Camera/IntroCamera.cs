using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class IntroCamera : MonoBehaviour
{
    public bool IsIntroCamFinished { get; private set; }

    [SerializeField] private CinemachineSplineCart dollyCart;

    [SerializeField] private float mapRotationSpeed;
    [SerializeField] private float mapRotationDuration;

    private void Start()
    {
        MatchManager.Instance.OnPhaseChanged += OnMatchPhaseChange;
    }

    private void OnMatchPhaseChange(MatchManager.MatchPhase phase)
    {
        if (phase != MatchManager.MatchPhase.Intro)
            return;
        
        StartCoroutine(BeginIntroCameraMovement());
    }

    private IEnumerator BeginIntroCameraMovement()
    {
        float t = 0f;
        
        while (t < mapRotationDuration)
        {
            t += Time.deltaTime;

            dollyCart.SplinePosition = Mathf.Repeat(dollyCart.SplinePosition + mapRotationSpeed * Time.deltaTime, 1f);

            yield return null;
        }

        CameraController.Instance.TransitionToGameCam();
        IsIntroCamFinished = true;
    }
}
