using UnityEngine;
using UnityEngine.UI;

public class CustomisationScreen : MenuScreen
{
    [Header("References")]
    [SerializeField] private GameObject dedicatedBackButton;
    [SerializeField] private CarEditor editor;

    [Header("Buttons")]
    [SerializeField] private Button[] buttons;

    [Header("Screens")]
    [SerializeField] private MenuScreen bodyScreen;
    [SerializeField] private MenuScreen bonnetScreen;
    [SerializeField] private MenuScreen wheelsScreen;
    [SerializeField] private MenuScreen motorScreen;
    [SerializeField] private MenuScreen exhaustScreen;
    [SerializeField] private MenuScreen frontFendersScreen;
    [SerializeField] private MenuScreen rearFendersScreen;
    [SerializeField] private MenuScreen frontBumpersScreen;
    [SerializeField] private MenuScreen rearBumpersScreen;

    private void Start()
    {
        editor.OnFitmentChanged += OnCarUpdated;
        
        OnCarUpdated(0);
    }

    private void OnCarUpdated(int _)
    {
        // 0 body, 1 bonnet, 2 wheels, 3 motor
        
        bool hasBody = editor.HasBody;
        bool hasBonnet = editor.HasBonnet;
        bool hasEngineSlot = editor.HasEngineSlot;
        
        for (int i = 0; i < buttons.Length; i++)
        {
            switch (i)
            {
                case 0:
                    buttons[i].interactable = true;
                    break;
                case 1:
                    buttons[i].interactable = hasBody;
                    break;
                case 2:
                    buttons[i].interactable = hasBonnet;
                    break;
                case 3:
                    buttons[i].interactable = hasEngineSlot;
                    break;
                default:
                    if (!hasBody || !hasBonnet)
                        buttons[i].interactable = false;
                    break;
            }
        }
    }

    public override void Show()
    {
        base.Show();
        dedicatedBackButton.SetActive(false);
    }

    public void BodyButton()
    {
        UIManager.Instance.ShowNewScreen(bodyScreen);
    }

    public void BonnetButton()
    {
        UIManager.Instance.ShowNewScreen(bonnetScreen);
    }

    public void WheelsButton()
    {
        UIManager.Instance.ShowNewScreen(wheelsScreen);
    }

    public void MotorButton()
    {
        UIManager.Instance.ShowNewScreen(motorScreen);
    }

    public void ExhaustButton()
    {
        UIManager.Instance.ShowNewScreen(exhaustScreen);
    }

    public void FrontFendersButton()
    {
        UIManager.Instance.ShowNewScreen(frontFendersScreen);
    }

    public void RearFendersButton()
    {
        UIManager.Instance.ShowNewScreen(rearFendersScreen);
    }

    public void FrontBumpersButton()
    {
        UIManager.Instance.ShowNewScreen(frontBumpersScreen);
    }

    public void RearBumpersButton()
    {
        UIManager.Instance.ShowNewScreen(rearBumpersScreen);
    }
}
