using UnityEngine;

public class CreateMatch : MonoBehaviour
{
    [SerializeField] private MapSelector mapSelector;
    [SerializeField] private DifficultySelector difficultySelector;

    private int difficulty;

    private MapData selectedMap;

    private void OnEnable()
    {
        mapSelector.OnMapSelectedChanged += SetMap;
        difficultySelector.OnDifficultyChanged += SetDifficulty;

        mapSelector.OnStart();
    }

    private void OnDisable()
    {
        mapSelector.OnMapSelectedChanged -= SetMap;
        difficultySelector.OnDifficultyChanged -= SetDifficulty;
    }

    private void SetMap(MapData map)
    {
        selectedMap = map;
    }

    private void SetDifficulty(int index)
    {
        difficulty = index;
    }

    public void AttemptStartMatch()
    {
        if (selectedMap == null) return;

        if (selectedMap.unlockRequirement > UnlocksManager.CampaignLevelReached)
        {
            NotificationPopup.Instance.ShowPopup("You have to progress the campaign to unlock this map!", null);
            return;
        }

        bool hasCar = SaveSystem.HasValidCarRecipe();

        if (difficulty > 0 && !hasCar)
            NotificationPopup.Instance.ShowPopup("To play above easy difficulty, you need to have your own car! Make one in the garage!", null);
        else if (!hasCar)
            ConfirmationPopup.Instance.ShowPopup("You do not have a car. Would you like a randomised car?", StartMatch);
        else
            StartMatch();
            
    }

    private void StartMatch()
    {
        MatchSettings.SetNewMatchSettings(selectedMap.sceneName, 3, difficulty, false);
        
        GameFlowManager.Instance.StartRace();
    }
}
