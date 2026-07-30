using System.Collections.Generic;

[System.Serializable]
public class CarRecipe
{
    public string bodyId;

    public List<SocketSelection> sockets;

    public List<Upgrade> upgrades;

    public string weaponId;
}

[System.Serializable]
public class SocketSelection
{
    public string partId;
    public SocketKey socketKey;
}

[System.Serializable]
public class Upgrade
{
    public string upgradeId;
}