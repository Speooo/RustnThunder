using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayMenuScreen : MenuScreen
{
    [SerializeField] private MenuScreen quickplayScreen;
    [SerializeField] private MenuScreen campaignScreen;

    public void QuickplayButton()
    {
        UIManager.Instance.ShowNewScreen(quickplayScreen);
    }

    public void CampaignButton()
    {
        UIManager.Instance.ShowNewScreen(campaignScreen);
    }
}
