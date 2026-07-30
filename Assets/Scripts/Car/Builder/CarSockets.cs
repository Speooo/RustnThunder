using System.Collections.Generic;
using UnityEngine;

public sealed class CarSockets : MonoBehaviour
{
    private readonly Dictionary<SocketKey, Socket> partSockets = new();
    private readonly Dictionary<WeaponSocket.WeaponType, WeaponSocket> weaponSockets = new();

    private void Awake()
    {
        RebuildRegistry();
    }

    public void RebuildRegistry()
    {
        partSockets.Clear();
        weaponSockets.Clear();

        Socket[] socketsFound = GetComponentsInChildren<Socket>(true);

        foreach (Socket socket in socketsFound)
        {
            if (partSockets.ContainsKey(socket.Key))
            {
                Debug.LogError($"a part socket key of type {socket.Key} was trying to enter in an already occupied slot");
                continue;
            }

            partSockets.Add(socket.Key, socket);
        }


        WeaponSocket[] weaponSocketsFound = GetComponentsInChildren<WeaponSocket>(true);

        foreach (WeaponSocket weaponSocket in weaponSocketsFound)
        {
            if (weaponSockets.ContainsKey(weaponSocket.Type))
            {
                Debug.LogError($"a weapon socket key of type {weaponSocket.Type} was trying to enter in an already occupied slot");
                continue;
            }

            weaponSockets.Add(weaponSocket.Type, weaponSocket);
        }
    }

    public bool TryGetSocket(SocketKey key, out Transform mount)
    {
        if (partSockets.TryGetValue(key, out Socket socket))
        {
            mount = socket.transform;
            return true;
        }

        mount = null;
        return false;
    }

    public bool IsAllowed(CarPartDefinition part)
    {
        if (!partSockets.TryGetValue(part.socketKey, out Socket socket))
            return false;

        if (socket.AllowedType != part.type)
            return false;

        return true;
    }

    public bool TryGetWeaponSocket(WeaponSocket.WeaponType type, out Transform mount)
    {
        if (weaponSockets.TryGetValue(type, out WeaponSocket socket))
        {
            mount = socket.transform;
            return true;
        }

        mount = null;
        return false;
    }

    public bool IsWeaponAllowed(WeaponDefinition weapon)
    {
        if (!weaponSockets.TryGetValue(weapon.type, out WeaponSocket socket))
            return false;

        if (socket.Type != weapon.type)
            return false;

        return true;
    }
}
