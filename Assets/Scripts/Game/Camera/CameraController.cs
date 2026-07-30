using Unity.Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour 
{ 
    public static CameraController Instance { get; private set; }

    [SerializeField] private float forwardToVelocityDirPreference;
    [SerializeField] private float rotationSpeed;

    private CinemachineCamera cineCam;
    private Rigidbody rb;

    public Transform CamFollowPoint => cineCam.Follow;

    private bool isInitialised;
    
    private void Awake() 
    { 
        Instance = this; 

        Cursor.visible = false; 
        Cursor.lockState = CursorLockMode.Locked; 

        cineCam = GetComponent<CinemachineCamera>();
    }

    public void TransitionToGameCam()
    {
        cineCam.Priority = 30;
        isInitialised = true;
    }

    public void Initialise(Transform newTarget, Rigidbody rigidbody)
    {
        cineCam.Follow = newTarget;
        rb = rigidbody;

        transform.rotation = CamFollowPoint.rotation;
    }

    public void Denitialise()
    {
        cineCam.Follow = null;
        isInitialised = false;
    }

    private void LateUpdate()
    {
        if (!isInitialised || rb.linearVelocity.sqrMagnitude < 0.1f)
            return;

        Vector3 moveDir = rb.linearVelocity.normalized;
        Vector3 forward = CamFollowPoint.forward;

        float dot = Vector3.Dot(forward, moveDir);

        if (dot < 0f)
        {
            moveDir = forward;
        }

        Vector3 dir = Vector3.Slerp(forward, moveDir, forwardToVelocityDirPreference);

        Quaternion desiredRot = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, rotationSpeed * Time.deltaTime);
    }
}