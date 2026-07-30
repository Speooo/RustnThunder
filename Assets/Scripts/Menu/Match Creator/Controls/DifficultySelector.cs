using TMPro;
using UnityEngine;

public class DifficultySelector : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textResult;

    private const string easyDifficulty = "Easy";
    private const string mediumDifficulty = "Medium";
    private const string hardDifficulty = "Hard";

    private int currentAmount = 0;
    private int maxDifficulty = 2;

    public event System.Action<int> OnDifficultyChanged;

    public void IncrementDifficulty()
    {
        currentAmount++;

        if (currentAmount > maxDifficulty)
        {
            currentAmount = maxDifficulty;
        }

        OnDifficultyChanged?.Invoke(currentAmount);

        switch (currentAmount)
        {
            case 0:
                textResult.text = easyDifficulty;
                break;
            case 1:
                textResult.text = mediumDifficulty;
                break;
            case 2:
                textResult.text = hardDifficulty;
                break;
        }
    }

    public void DecrementDifficulty()
    {
        currentAmount--;

        if (currentAmount < 0)
        {
            currentAmount = 0;
        }

        OnDifficultyChanged?.Invoke(currentAmount);

        switch (currentAmount)
        {
            case 0:
                textResult.text = easyDifficulty;
                break;
            case 1:
                textResult.text = mediumDifficulty;
                break;
            case 2:
                textResult.text = hardDifficulty;
                break;
        }
    }
}
