using UnityEngine;

public abstract class BasePartsScreen : MenuScreen
{
    [SerializeField] private GameObject dedicatedBackButton;

    public override void Show()
    {
        base.Show();
        dedicatedBackButton.SetActive(true);
    }
}
