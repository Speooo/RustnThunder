using TMPro;
using UnityEngine;

public class DifficultySelector : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textResult;

    private const string easyDifficulty = "Easy";
    private const string mediumDifficulty = "Medium";
    private const string hardDifficulty = "Hard";

    private int currentDifficulty = 0;
    private int maxDifficulty = 2;

    public event System.Action<int> OnDifficultyChanged;

    public void IncrementDifficulty()
    {
        currentDifficulty++;

        if (currentDifficulty > maxDifficulty)
        {
            currentDifficulty = maxDifficulty;
        }

        OnDifficultyChanged?.Invoke(currentDifficulty);

        switch (currentDifficulty)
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
        currentDifficulty--;

        if (currentDifficulty < 0)
        {
            currentDifficulty = 0;
        }

        OnDifficultyChanged?.Invoke(currentDifficulty);

        switch (currentDifficulty)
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
