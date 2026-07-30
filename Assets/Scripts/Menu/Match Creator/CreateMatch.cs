using UnityEngine;
using UnityEngine.SceneManagement;

public class CreateMatch : MonoBehaviour
{
    [SerializeField] private MapSelector mapSelector;
    //[SerializeField] private BotSelector botSelector;
    [SerializeField] private DifficultySelector difficultySelector;
    [SerializeField] private ConfirmationPopup popup;

    private int mapIndex = 1;
    private int botCount;
    private int difficulty;

    private bool map2Unlocked;
    private bool map3Unlocked;

    private void Start()
    {
        map2Unlocked = UnlocksManager.MapDifficultiesBeaten.ContainsKey(1);
        map3Unlocked = UnlocksManager.MapDifficultiesBeaten.ContainsKey(2);
    }

    private void OnEnable()
    {
        mapSelector.OnMapIndexChanged += SetMapIndex;
        //botSelector.OnBotAmountChanged += SetBotCount;
        difficultySelector.OnDifficultyChanged += SetDifficulty;
    }

    private void OnDisable()
    {
        mapSelector.OnMapIndexChanged -= SetMapIndex;
        //botSelector.OnBotAmountChanged -= SetBotCount;
        difficultySelector.OnDifficultyChanged -= SetDifficulty;
    }

    private void SetMapIndex(int index)
    {
        mapIndex = index;
    }

    private void SetBotCount(int count)
    {
        botCount = count;
    }

    private void SetDifficulty(int index)
    {
        difficulty = index;
    }

    public void AttemptStartMatch()
    {
        if (mapIndex == 2 && !map2Unlocked)
        {
            popup.Show("You have to beat map 1 to unlock map 2!", null);
            return;
        }
        else if (mapIndex == 3 && !map3Unlocked)
        {
            popup.Show("You have to beat map 2 to unlock map 3!", null);
            return;
        }

        if (difficulty > 0)
        {
            if (UnlocksManager.MapDifficultiesBeaten.Count < 1)
            {
                popup.Show("You need to beat all levels on the previous difficulty to unlock the next!", null);
                return;
            }

            int levelsBeat = 0;
            foreach (var kvp in UnlocksManager.MapDifficultiesBeaten)
            {
                if (kvp.Value >= difficulty - 1)
                {
                    levelsBeat++;
                }
            }

            if (levelsBeat < UnlocksManager.MapDifficultiesBeaten.Count)
            {
                popup.Show("You need to beat all levels on the previous difficulty to unlock the next!", null);
                return;
            }
        }

        if (SaveSystem.HasValidCarRecipe())
            StartMatch();
        else
            popup.Show("You do not have a car. Would you like a randomised car?", StartMatch);
    }

    public void StartMatch()
    {
        if (mapIndex == 0)
        {
            Debug.LogError("Tried to start match with map index 0. Aborted.");
            return;
        }

        MatchSettings.SetNewMatchSettings(mapIndex, 3, difficulty);
        SceneManager.LoadScene(mapIndex);
    }
}
