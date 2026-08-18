using System;
using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private const string FileName = "save.json";

    private static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

    public static SaveData CurrentSave { get; private set; }

    public static void Initialise()
    {
        if (!TryLoad(out SaveData loadedSave))
        {
            loadedSave = CreateDefaultSave();
            Save(loadedSave);
        }

        CurrentSave = loadedSave;
    }

    public static void Save()
    {
        Save(CurrentSave);
    }

    public static void Save(SaveData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(FilePath, json);
            Debug.Log("Saved Successfully.");
        }
        catch (Exception e)
        {
            Debug.LogError($"Save failed: {e}.");
        }
    }

    public static bool TryLoad(out SaveData data)
    {
        data = null;

        try
        {
            if (!File.Exists(FilePath))
                return false;

            string json = File.ReadAllText(FilePath);

            if (string.IsNullOrWhiteSpace(json))
                return false;

            data = JsonUtility.FromJson<SaveData>(json);

            if (data == null)
                return false;

            if (data.saveVersion != Application.version)
                return false;

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"Load failed: {e}.");
            return false;
        }
    }

    public static bool HasValidCarRecipe()
    {
        if (CurrentSave == null) return false;

        CarRecipe recipe = CurrentSave.activeCarRecipe;

        if (recipe == null) return false;
        if (string.IsNullOrEmpty(recipe.bodyId)) return false;
        if (string.IsNullOrEmpty(recipe.weaponId)) return false;
        if (recipe.sockets == null) return false;

        return true;
    }

    public static bool HasAnyUpgrade()
    {
        return CurrentSave.activeCarRecipe.upgrades.Count > 0;
    }

    private static SaveData CreateDefaultSave()
    {
        return new SaveData();
    }

    public static void DeleteSave()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                File.Delete(FilePath);
                Debug.Log("Successfully deleted save file.");
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Save deletion failed. " + e);
        }
    }
}
