using UnityEngine;

public class CreateMatchCategorySelector : MonoBehaviour
{
    [SerializeField] private CreateMatchMenuManager manager;
    [SerializeField] private CreateMatchMenuManager.MatchTypeState visibleIn;

    public void SetNewState()
    {
        manager.SetMatchTypeState(visibleIn);
    }
}
