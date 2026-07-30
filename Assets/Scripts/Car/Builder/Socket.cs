using UnityEngine;

public sealed class Socket : MonoBehaviour
{
    [SerializeField] private SocketKey socketKey;
    [SerializeField] private PartType typeAllowed;

    public SocketKey Key => socketKey;
    public PartType AllowedType => typeAllowed;
}

public enum PartType
{
    None,
    Bonnet,
    Bumper_Front,
    Bumper_Rear,
    Fender_Front,
    Fender_Rear,
    Motor,
    Exhaust,
    Wheel,
}
public enum SocketKey
{
    None,
    Bonnet_Socket,
    Bumper_Front_Socket,
    Fender_Front_Socket,
    Motor_Socket,
    Exhaust_Socket,
    Bumper_Rear_Socket,
    Fender_Rear_Socket,
    Wheel_FL,
    Wheel_FR,
    Wheel_RL,
    Wheel_RR,
}
