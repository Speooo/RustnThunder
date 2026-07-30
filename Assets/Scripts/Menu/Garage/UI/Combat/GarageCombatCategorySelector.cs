using UnityEngine;
using UnityEngine.UI;

public class GarageCombatCategorySelector : MonoBehaviour
{
    [SerializeField] private GarageCombatUIManager manager;
    [SerializeField] private GarageCombatUIManager.GarageCombatState visibleIn;
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void ChangeToState()
    {
        manager.SetState(visibleIn);
    }
}
