using UnityEngine;

public class CombatScreen : MenuScreen
{
    [SerializeField] private MenuScreen weaponsScreen;

    public void WeaponsButton()
    {
        UIManager.Instance.ShowNewScreen(weaponsScreen);
    }
}
