using UnityEngine;

public class UpgradesScreen : MenuScreen
{
    [SerializeField] private MenuScreen engineScreen;
    [SerializeField] private MenuScreen speedScreen;
    [SerializeField] private MenuScreen brakesScreen;
    [SerializeField] private MenuScreen steeringScreen;
    [SerializeField] private MenuScreen gripScreen;

    public void EngineButton()
    {
        UIManager.Instance.ShowNewScreen(engineScreen);
    }

    public void SpeedButton()
    {
        UIManager.Instance.ShowNewScreen(speedScreen);
    }

    public void BrakesButton()
    {
        UIManager.Instance.ShowNewScreen(brakesScreen);
    }

    public void SteeringButton()
    {
        UIManager.Instance.ShowNewScreen(steeringScreen);
    }

    public void GripButton()
    {
        UIManager.Instance.ShowNewScreen(gripScreen);
    }
}
