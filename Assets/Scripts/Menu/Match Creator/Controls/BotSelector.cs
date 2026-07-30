using TMPro;
using UnityEngine;

public class BotSelector : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textResult;

    private int currentAmount = 0;
    private int maxBotAmount = 3;

    public event System.Action<int> OnBotAmountChanged;

    public void IncrementBotAmount()
    {
        currentAmount++;

        if (currentAmount > maxBotAmount)
        {
            currentAmount = maxBotAmount;
        }

        OnBotAmountChanged?.Invoke(currentAmount);
        textResult.text = currentAmount.ToString();
    }

    public void DecrementBotAmount()
    {
        currentAmount--;

        if (currentAmount < 0)
        {
            currentAmount = 0;
        }

        OnBotAmountChanged?.Invoke(currentAmount);
        textResult.text = currentAmount.ToString();
    }
}
