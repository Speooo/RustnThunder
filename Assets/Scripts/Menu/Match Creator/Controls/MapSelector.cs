using TMPro;
using UnityEngine;

public class MapSelector : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textResult;
    [SerializeField] private int mapTotal = 1;

    private int currentIndex = 1;

    public event System.Action<int> OnMapIndexChanged;

    public void IncrementMapIndex()
    {
        currentIndex++;

        if (currentIndex > mapTotal)
        {
            currentIndex = 1;
        }

        OnMapIndexChanged?.Invoke(currentIndex);
        textResult.text = currentIndex.ToString();
    }

    public void DecrementMapIndex()
    {
        currentIndex--;

        if (currentIndex < 1)
        {
            currentIndex = mapTotal;
        }

        OnMapIndexChanged?.Invoke(currentIndex);
        textResult.text = currentIndex.ToString();
    }
}
