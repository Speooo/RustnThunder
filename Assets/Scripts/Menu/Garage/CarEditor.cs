using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CarEditor : MonoBehaviour
{
    [Header("Car Visual")]
    [SerializeField] private Transform carVisual;
    [SerializeField] private WeaponPreview weaponPreview;

    [Header("Databases")]
    [SerializeField] private PartDatabase partDatabase;
    [SerializeField] private WeaponDatabase weaponDatabase;

    [Header("Upgrades Handler")]
    [SerializeField] private GarageUpgradesHandler upgradeHandler;

    [Header("Weapon Info Box")]
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text description;

    public int FitmentVersion { get; private set; }
    public event System.Action<int> OnFitmentChanged;

    public PartDatabase PartDatabase => partDatabase;
    public WeaponDatabase WeaponDatabase => weaponDatabase;

    private Dictionary<SocketKey, GameObject> addedParts;
    private GameObject currentWeaponGO;

    private SocketKey[] wheelSockets = { SocketKey.Wheel_FL, SocketKey.Wheel_FR, SocketKey.Wheel_RL, SocketKey.Wheel_RR };

    private CarRecipe currentRecipe;
    private CarSockets currentCarSockets;
    private GameObject currentBody;

    public bool HasBody => currentBody != null;
    public bool HasBonnet => hasBonnet;
    public bool HasWheels => hasWheels;
    public bool HasEngineSlot => IsEngineOpen();

    private bool hasBonnet;
    private bool hasWheels;

    private void Awake()
    {
        if (SaveSystem.HasValidCarRecipe())
            LoadRecipe(SaveSystem.CurrentSave.activeCarRecipe);
        else
            Debug.Log("No valid car recipe was found.");

        upgradeHandler.Initialise();
    }

    public bool TryInsertPart(CarPartDefinition part)
    {
        if (part.type == PartType.None)
        {
            hasBonnet = false;
            return InsertBody(part);
        }

        if (part.type == PartType.Wheel)
            return TryInsertWheelSet(part);

        if (part.type == PartType.Bonnet) // some old sockets might stick around inside bonnet specific sockets. destroy everything and rebuild.
        {
            foreach (GameObject old in addedParts.Values)
            {
                old.transform.SetParent(null, true);
                Destroy(old);
            }
            addedParts.Clear();
            hasBonnet = true;
        }

        return TryInsertSingle(part);
    }

    private bool InsertBody(CarPartDefinition bodyPart)
    {
        Destroy(currentBody);

        currentRecipe = new();

        addedParts = new();
        hasWheels = false;
        weaponPreview.currentWeapon = null;

        currentRecipe.bodyId = bodyPart.partId;
        currentRecipe.sockets = new();

        currentBody = Instantiate(bodyPart.prefab, carVisual);
        currentCarSockets = currentBody.GetComponent<CarSockets>();

        // delete particles
        ParticleSystem[] particles = currentBody.GetComponentsInChildren<ParticleSystem>();

        foreach (ParticleSystem particle in particles)
        {
            Destroy(particle.gameObject);
        }
        // ---

        BumpFitmentVersion(); // bump version

        return true;
    }

    private bool TryInsertSingle(CarPartDefinition part)
    {
        if (!currentCarSockets.TryGetSocket(part.socketKey, out Transform mount))
            return false;
        
        if (!currentCarSockets.IsAllowed(part))
            return false;

        AddNewPartToRecipe(part.socketKey, part.partId);

        if (addedParts.ContainsKey(part.socketKey))
        {
            // remove old
            addedParts[part.socketKey].transform.SetParent(null, true);
            Destroy(addedParts[part.socketKey]);
            addedParts.Remove(part.socketKey);

            // add new
            GameObject newPart = Instantiate(part.prefab, mount);
            addedParts.Add(part.socketKey, newPart);
            currentCarSockets.RebuildRegistry();

            if (part.type == PartType.Bonnet)
                BumpFitmentVersion(); // bump version

            return true;
        }
        else
        {
            GameObject newPart = Instantiate(part.prefab, mount);
            addedParts.Add(part.socketKey, newPart);
            currentCarSockets.RebuildRegistry();

            if (part.type == PartType.Bonnet)
                BumpFitmentVersion(); // bump version

            return true;
        }
    }

    private bool TryInsertWheelSet(CarPartDefinition wheelPart)
    {
        bool anyFailed = false;

        for (int i = 0; i < wheelSockets.Length; i++)
        {
            SocketKey key = wheelSockets[i];

            if (!currentCarSockets.TryGetSocket(key, out Transform mount))
            {
                anyFailed = true;
                continue;
            }

            AddNewPartToRecipe(key, wheelPart.partId);

            if (addedParts.TryGetValue(key, out GameObject old))
            {
                old.transform.SetParent(null, true);
                Destroy(old);
            }

            GameObject newWheel = Instantiate(wheelPart.prefab, mount);
            addedParts[key] = newWheel;
        }

        currentCarSockets.RebuildRegistry();
        hasWheels = !anyFailed;
        if (hasWheels)
            BumpFitmentVersion(); // bump version

        return !anyFailed;
    }

    private void AddNewPartToRecipe(SocketKey socketKey, string partId)
    {
        SocketSelection selection = new();
        selection.partId = partId;
        selection.socketKey = socketKey;

        for (int i = 0; i < currentRecipe.sockets.Count; i++)
        {
            if (currentRecipe.sockets[i].socketKey == socketKey)
            {
                currentRecipe.sockets[i] = selection;
                return;
            }
        }

        currentRecipe.sockets.Add(selection);
    }

    private void ChangeWeaponInRecipe(string weaponId)
    {
        currentRecipe.weaponId = weaponId;
    }

    private bool IsEngineOpen()
    {
        if (addedParts == null) return false;

        if (!addedParts.ContainsKey(SocketKey.Bonnet_Socket))
            return false;

        Socket[] sockets = addedParts[SocketKey.Bonnet_Socket].GetComponentsInChildren<Socket>();

        for (int i = 0; i < sockets.Length; i++)
        {
            if (sockets[i].AllowedType == PartType.Motor)
                return true;
        }

        return false;
    }

    public bool TryInsertWeapon(WeaponDefinition weapon)
    {
        if (!currentCarSockets.TryGetWeaponSocket(weapon.type, out Transform mount))
            return false;
        
        if (!currentCarSockets.IsWeaponAllowed(weapon))
            return false;
        
        ChangeWeaponInRecipe(weapon.weaponId);

        title.text = weapon.name;
        description.text = weapon.description;

        if (currentWeaponGO != null)
        {
            // remove old
            currentWeaponGO.transform.SetParent(null, true);
            Destroy(currentWeaponGO);

            // add new
            currentWeaponGO = Instantiate(weapon.weaponPrefab, mount);
            weaponPreview.currentWeapon = currentWeaponGO.GetComponent<Weapon>();

            return true;
        }
        else
        {
            currentWeaponGO = Instantiate(weapon.weaponPrefab, mount);
            weaponPreview.currentWeapon = currentWeaponGO.GetComponent<Weapon>();

            return true;
        }
    }

    private void BumpFitmentVersion()
    {
        FitmentVersion++;
        OnFitmentChanged?.Invoke(FitmentVersion);
    }

    public void SaveRecipe()
    {
        if (currentRecipe == null)
        {
            Debug.LogWarning("Tried saving recipe but it was null.");
            return;
        }

        if (!HasBody || !HasBonnet || !hasWheels)
        {
            Debug.LogWarning("Tried saving recipe but body, bonnet or wheels were null.");
            return;
        }

        Debug.Log("Applied and saved recipe.");

        if (SaveSystem.CurrentSave.activeCarRecipe != null && SaveSystem.CurrentSave.activeCarRecipe.upgrades != null)
        {
            currentRecipe.upgrades = SaveSystem.CurrentSave.activeCarRecipe.upgrades;
            Debug.Log("upgrades is not null before save.");
        }

        SaveSystem.CurrentSave.activeCarRecipe = currentRecipe;

        if (SaveSystem.CurrentSave.activeCarRecipe.upgrades == null)
        {
            Debug.Log("upgrades is null after save.");
        }

        SaveSystem.Save();
    }

    private void LoadRecipe(CarRecipe recipe)
    {
        if (TryInsertPart(partDatabase.GetById(recipe.bodyId)))
        {
            for (int i = 0; i < recipe.sockets.Count; i++)
            {
                // bonnet first
                if (recipe.sockets[i].socketKey != SocketKey.Bonnet_Socket)
                    continue;

                if (TryInsertPart(partDatabase.GetById(recipe.sockets[i].partId)))
                {
                    for (int p = 0; p < recipe.sockets.Count; p++)
                    {
                        // skip bonnet this time
                        if (recipe.sockets[p].socketKey == SocketKey.Bonnet_Socket)
                            continue;

                        if (TryInsertPart(partDatabase.GetById(recipe.sockets[p].partId)))
                        {
                            // success
                        }
                        else
                        {
                            Debug.LogError("Couldn't load recipe. A part was invalid.");
                        }
                    }
                }
                else
                {
                    Debug.LogError("Couldn't load recipe. Bonnet was invalid.");
                }
            }
        }
        else
        {
            Debug.LogError("Couldn't load recipe. Body was invalid.");
        }

        // weapon
        if (TryInsertWeapon(weaponDatabase.GetById(recipe.weaponId)))
        {
            // success
        }
        else
        {
            Debug.LogWarning("Couldn't load weapon. Weapon was invalid or not found in recipe.");
        }
    }

    public void DeleteRecipePrompt()
    {
        ConfirmationPopup.Instance.ShowPopup("Are you sure you want to reset your car build?", DeleteCurrentRecipe);
    }

    private void DeleteCurrentRecipe()
    {
        Destroy(currentBody);

        currentRecipe = null;
        addedParts?.Clear();
        hasWheels = false;
        weaponPreview.currentWeapon = null;

        currentBody = null;
        currentCarSockets = null;

        BumpFitmentVersion(); // bump version

        Debug.Log("DELETED current car recipe successfully.");
    }

    [ContextMenu("Debug Button")]
    private void DebugButton()
    {
        Debug.Log(HasBonnet);
    }
}
