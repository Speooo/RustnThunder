using UnityEngine;
using UnityEngine.UI;

public class GarageCustomisationCategorySelector : MonoBehaviour
{
    [SerializeField] private GarageCustomisationUIManager manager;
    [SerializeField] private GarageCustomisationUIManager.GarageCustomisationState visibleIn;
    [SerializeField] private CarEditor editor;
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        editor.OnFitmentChanged += OnFitmentChanged;

        if (visibleIn == GarageCustomisationUIManager.GarageCustomisationState.Body)
            return;

        button.interactable = false;
    }

    private void Start()
    {
        OnFitmentChanged(0);
    }

    public void ChangeToState()
    {
        manager.SetState(visibleIn);
    }

    private void OnFitmentChanged(int _)
    {
        if (visibleIn == GarageCustomisationUIManager.GarageCustomisationState.Body)
            return;
        
        if (visibleIn == GarageCustomisationUIManager.GarageCustomisationState.Bonnet)
        {
            button.interactable = editor.HasBody;
            return;
        }

        button.interactable = editor.HasBody && editor.HasBonnet;

        if (visibleIn == GarageCustomisationUIManager.GarageCustomisationState.Motor)
            button.interactable = editor.HasEngineSlot;
    }
}
