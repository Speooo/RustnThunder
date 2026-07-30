using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class OptionsUIManager : MonoBehaviour
{
    [SerializeField] private GameObject gameplayView;
    [SerializeField] private GameObject videoView;
    [SerializeField] private GameObject audioView;

    [SerializeField] private Selectable firstSelectedObject;

    private void OnEnable()
    {
        ChangeOptionsTab(0);
        EventSystem.current.SetSelectedGameObject(firstSelectedObject.gameObject);
    }

    public void ChangeOptionsTab(int index)
    {
        gameplayView.SetActive(false);
        videoView.SetActive(false);
        audioView.SetActive(false);

        switch (index)
        {
            case 0:
                gameplayView.SetActive(true);
                break;
            case 1:
                videoView.SetActive(true); 
                break;
            case 2:
                audioView.SetActive(true);
                break;
        }
    }

    [ContextMenu("Reset Save File")]
    private void ResetSaveFile()
    {
        SaveSystem.DeleteSave();
    }
}
