using UnityEngine;

public class GarageScreen : MenuScreen
{
    [Header("Screens")]
    [SerializeField] private MenuScreen customisationScreen;
    [SerializeField] private MenuScreen weaponsScreen;
    [SerializeField] private MenuScreen upgradesScreen;

    [Header("Camera")]
    [SerializeField] private CameraMenuTransition cam;

    public override void Show()
    {
        gameObject.SetActive(true);
        cam.SwitchCamera(true);
    }

    public override void Hide()
    {
        if (!UIManager.Instance.ContainsScreen(this))
            cam.SwitchCamera(false);
        gameObject.SetActive(false);
    }

    public void CustomisationButton()
    {
        UIManager.Instance.ShowNewScreen(customisationScreen);
    }

    public void WeaponsButton()
    {
        UIManager.Instance.ShowNewScreen(weaponsScreen);
    }

    public void UpgradesButton()
    {
        UIManager.Instance.ShowNewScreen(upgradesScreen);
    }
}
