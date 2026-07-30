using UnityEngine;

public class CarWheelVisualHandler : MonoBehaviour
{
    private Transform frontLeftMesh;
    private Transform frontRightMesh;
    private Transform rearLeftMesh;
    private Transform rearRightMesh;

    private CarController controller;

    private ParticleSystem leftWheelDriftVfx;
    private ParticleSystem rightWheelDriftVfx;

    private void Start()
    {
        controller = GetComponent<CarController>();

        Socket[] sockets = GetComponentsInChildren<Socket>();

        foreach (Socket socket in sockets)
        {
            if (socket.AllowedType != PartType.Wheel)
                continue;

            if (socket.Key == SocketKey.Wheel_FL)
                frontLeftMesh = socket.transform;

            if (socket.Key == SocketKey.Wheel_FR)
                frontRightMesh = socket.transform;

            if (socket.Key == SocketKey.Wheel_RL)
                rearLeftMesh = socket.transform;

            if (socket.Key == SocketKey.Wheel_RR)
                rearRightMesh = socket.transform;
        }

        controller.AssignWheelPositions(frontLeftMesh.position, frontRightMesh.position, rearLeftMesh.position, rearRightMesh.position);

        leftWheelDriftVfx = rearLeftMesh.parent.GetComponentInChildren<ParticleSystem>();
        rightWheelDriftVfx = rearRightMesh.parent.GetComponentInChildren<ParticleSystem>();
    }

    public void ApplyWheelVisuals(WheelCollider fL, WheelCollider fR, WheelCollider rL, WheelCollider rR)
    {
        UpdateWheelVisual(fL, frontLeftMesh);
        UpdateWheelVisual(fR, frontRightMesh);
        UpdateWheelVisual(rL, rearLeftMesh);
        UpdateWheelVisual(rR, rearRightMesh);
    }

    private void UpdateWheelVisual(WheelCollider collider, Transform mesh)
    {
        if (mesh == null || collider == null)
            return;

        collider.GetWorldPose(out Vector3 position, out Quaternion rotation);

        mesh.position = position;
        mesh.rotation = rotation;
    }

    public void ApplyDriftVfx(float value)
    {
        var leftMain = leftWheelDriftVfx.main;
        var leftColor = leftMain.startColor.color;
        leftColor.a = value;
        leftMain.startColor = leftColor;

        var rightMain = rightWheelDriftVfx.main;
        var rightColor = rightMain.startColor.color;
        rightColor.a = value;
        rightMain.startColor = rightColor;
    }
}
