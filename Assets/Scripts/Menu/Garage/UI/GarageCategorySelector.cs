using UnityEngine;
using UnityEngine.UI;

public class GarageCategorySelector : MonoBehaviour
{
    [SerializeField] private GarageManager manager;
    [SerializeField] private GarageManager.GarageState visibleIn;
    [SerializeField] private CarEditor editor;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        editor.OnFitmentChanged += OnFitmentChanged;

        if (visibleIn == GarageManager.GarageState.Customisation)
            return;

        button.interactable = false;
    }

    public void ChangeToState()
    {
        manager.SetState(visibleIn);
    }

    private void OnFitmentChanged(int _)
    {
        if (visibleIn == GarageManager.GarageState.Customisation)
            return;
        
        button.interactable = editor.HasBody && editor.HasBonnet && editor.HasWheels;
    }
}
