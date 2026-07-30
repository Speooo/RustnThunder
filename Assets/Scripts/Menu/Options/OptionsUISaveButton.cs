using UnityEngine;

public class OptionsUISaveButton : MonoBehaviour
{
    public void SaveToDisk()
    {
        Debug.Log("Saved new settings.");
        SaveSystem.Save();
    }
}
