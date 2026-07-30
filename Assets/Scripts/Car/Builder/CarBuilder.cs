using UnityEngine;

public class CarBuilder : MonoBehaviour
{
    [SerializeField] private PartDatabase partDatabase;
    [SerializeField] private WeaponDatabase weaponDatabase;
    [SerializeField] private UpgradeDatabase upgradeDatabase;

    public GameObject BuildFromRecipe(CarRecipe recipe, Transform parent)
    {
        if (partDatabase == null)
        {
            Debug.LogError("Car Builder database reference was null.");
            return null;
        }

        if (recipe == null || string.IsNullOrEmpty(recipe.bodyId))
        {
            Debug.LogError("Car Builder recipe or body id was null.");
            return null;
        }

        CarPartDefinition bodyDef = partDatabase.GetById(recipe.bodyId);
        if (bodyDef == null || bodyDef.prefab == null)
        {
            Debug.LogError("Car Builder body definition / prefab was null.");
            return null;
        }

        GameObject body = Instantiate(bodyDef.prefab, parent);
        CarSockets sockets = body.GetComponent<CarSockets>();

        if (sockets == null)
        {
            Debug.LogError("Car Builder spawned body had null Car Sockets.");
            Destroy(body);
            return null;
        }

        if (recipe.sockets == null)
        {
            Debug.LogError("Car Builder recipe socket selection list was null.");
            Destroy(body);
            return null;
        }

        // bonnet first
        for (int i = 0; i < recipe.sockets.Count; i++)
        {
            SocketSelection selection = recipe.sockets[i];
            if (selection == null) 
                continue;

            CarPartDefinition partDef = partDatabase.GetById(selection.partId);
            if (partDef == null || partDef.prefab == null)
            {
                Debug.LogError($"Car Builder {partDef.partId} or its prefab was null when creating from recipe. Skipping part.");
                continue;
            }

            if (partDef.type != PartType.Bonnet)
                continue;

            if (!sockets.TryGetSocket(partDef.socketKey, out Transform mount))
            {
                Debug.LogError($"Car Builder couldn't find a socket for {partDef.partId}. Skipping part.");
                continue;
            }

            GameObject bonnet = Instantiate(partDef.prefab, mount);
        }


        sockets.RebuildRegistry();

        // remaining parts
        for (int i = 0; i < recipe.sockets.Count; i++)
        {
            SocketSelection selection = recipe.sockets[i];
            if (selection == null) continue;
            if (string.IsNullOrEmpty(selection.partId)) continue;

            CarPartDefinition partDef = partDatabase.GetById(selection.partId);
            if (partDef == null || partDef.prefab == null)
            {
                Debug.LogError($"Car Builder {partDef.partId} or its prefab was null when creating from recipe. Skipping part.");
                continue;
            }

            if (partDef.type == PartType.Bonnet)
                continue;

            if (!sockets.TryGetSocket(partDef.socketKey, out Transform mount) && partDef.type != PartType.Wheel)
            {
                Debug.LogError($"Car Builder couldn't find a socket for {partDef.partId}. Skipping part.");
                continue;
            }

            if (!sockets.IsAllowed(partDef) && partDef.type != PartType.Wheel)
            {
                Debug.LogError($"Car Builder {partDef.partId} was not allowed in its socket. Skipping part.");
                continue;
            }

            if (partDef.type == PartType.Wheel)
            {
                if (sockets.TryGetSocket(selection.socketKey, out Transform wheelMount))
                    Instantiate(partDef.prefab, wheelMount);
                else
                    Debug.LogError("Could not find a socket key for a wheel.");
            }
            else
            {
                GameObject part = Instantiate(partDef.prefab, mount);
            }
        }

        sockets.RebuildRegistry();

        // weapon
        WeaponDefinition weaponDefinition = weaponDatabase.GetById(recipe.weaponId);
        
        if (sockets.TryGetWeaponSocket(weaponDefinition.type, out Transform weaponMount))
        {
            GameObject weaponGO = Instantiate(weaponDefinition.weaponPrefab, weaponMount);
            Weapon weapon = weaponGO.GetComponent<Weapon>();
            parent.root.GetComponent<WeaponController>().AttachWeapon(weapon);
        }
        else
            Debug.LogWarning("Could not find a valid weapon socket.");

        // upgrades
        CarUpgrades upgrades = parent.root.GetComponent<CarUpgrades>();
        if (upgrades == null) Debug.LogError("No upgrades was found on car.");

        foreach (Upgrade upgrade in recipe.upgrades)
        {
            CarStatModifier modifier = upgradeDatabase.GetById(upgrade.upgradeId);

            upgrades.AddSingleModifier(modifier);
        }

        return body;
    }

    public GameObject BuildRandomised(Transform parent)
    {
        if (parent == null)
            return null;

        // helper to get part
        GameObject GetRandomCarPart(PartType type)
        {
            int randomIndex = Random.Range(0, partDatabase.GetList(type).Count - 1);

            return partDatabase.Get(type, randomIndex).prefab;
        }


        // body first
        GameObject body = Instantiate(GetRandomCarPart(PartType.None), parent);
        CarSockets sockets = body.GetComponent<CarSockets>();

        if (sockets == null)
        {
            Debug.LogError("Car Builder spawned randomised body, but it had null Car Sockets.");
            Destroy(body);
            return null;
        }


        // helper to check socket and get mount
        bool SocketExists(SocketKey key, out Transform mount)
        {
            if (!sockets.TryGetSocket(key, out mount))
            {
                if (key == SocketKey.Motor_Socket) // likely for this to not get spawned, so we skip the error log
                    return false;

                Debug.LogError($"Car Builder tried spawning randomised {key}, but a valid socket was not found.");
                return false;
            }
            return true;
        }


        // bonnet next
        if (SocketExists(SocketKey.Bonnet_Socket, out Transform bonnetMount))
        {
            GameObject bonnet = Instantiate(GetRandomCarPart(PartType.Bonnet), bonnetMount);

            sockets.RebuildRegistry();
        }
        else
            return null;


        // wheels
        GameObject wheel = GetRandomCarPart(PartType.Wheel);

        if (!SocketExists(SocketKey.Wheel_FL, out Transform wheelMountFL))
            return null;

        if (!SocketExists(SocketKey.Wheel_FR, out Transform wheelMountFR))
            return null;

        if (!SocketExists(SocketKey.Wheel_RL, out Transform wheelMountRL))
            return null;

        if (!SocketExists(SocketKey.Wheel_RR, out Transform wheelMountRR))
            return null;

        GameObject wheelFL = Instantiate(wheel, wheelMountFL);
        GameObject wheelFR = Instantiate(wheel, wheelMountFR);
        GameObject wheelLR = Instantiate(wheel, wheelMountRL);
        GameObject wheelRR = Instantiate(wheel, wheelMountRR);

        SocketKey[] keys = new SocketKey[] 
        { 
            SocketKey.Motor_Socket, 
            SocketKey.Exhaust_Socket, 
            SocketKey.Fender_Front_Socket, 
            SocketKey.Fender_Rear_Socket, 
            SocketKey.Bumper_Front_Socket, 
            SocketKey.Bumper_Rear_Socket 
        };

        PartType[] parts = new PartType[]
        {
            PartType.Motor,
            PartType.Exhaust,
            PartType.Fender_Front,
            PartType.Fender_Rear,
            PartType.Bumper_Front,
            PartType.Bumper_Rear
        };

        for (int i = 0; i < keys.Length; i++)
        {
            SocketKey key = keys[i];
            PartType part = parts[i];

            if (SocketExists(key, out Transform mount))
                Instantiate(GetRandomCarPart(part), mount);
        }

        // weapon
        WeaponDefinition weaponDefinition = weaponDatabase.GetRandom();

        if (sockets.TryGetWeaponSocket(weaponDefinition.type, out Transform weaponMount))
        {
            GameObject weaponGO = Instantiate(weaponDefinition.weaponPrefab, weaponMount);
            Weapon weapon = weaponGO.GetComponent<Weapon>();
            parent.root.GetComponent<WeaponController>().AttachWeapon(weapon);
        }
        else // safeguard in case weapon socket doesnt exist
        {
            weaponDefinition = weaponDatabase.GetRandomValid();

            if (sockets.TryGetWeaponSocket(weaponDefinition.type, out Transform weaponValidMount))
            {
                GameObject weaponGO = Instantiate(weaponDefinition.weaponPrefab, weaponValidMount);
                Weapon weapon = weaponGO.GetComponent<Weapon>();
                parent.root.GetComponent<WeaponController>().AttachWeapon(weapon);
            }
            else
                Debug.LogError("Could not find a valid weapon socket for Ai.");
        }

        // upgrades
        CarUpgrades upgrades = parent.root.GetComponent<CarUpgrades>();
        if (upgrades == null) Debug.LogError("No upgrades was found on car.");

        upgrades.AddModifierList(upgradeDatabase.GetRandomUpgrades(MatchSettings.Difficulty)); // tier of upgrades
        upgrades.AddSingleModifier(upgradeDatabase.GetRandomUpgradeFromNextTier(MatchSettings.Difficulty));

        return body;
    }
}
