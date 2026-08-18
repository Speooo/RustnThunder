using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class OptionsScreen : MenuScreen
{
    [SerializeField] private GameObject gameplayView;
    [SerializeField] private GameObject videoView;
    [SerializeField] private GameObject audioView;

    protected override void OnEnable()
    {
        base.OnEnable();
        ChangeOptionsTab(0);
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
