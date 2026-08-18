using TMPro;
using UnityEngine;

public class MapSelector : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textResult;
    [SerializeField] private MapData[] maps;

    private int currentIndex;

    public event System.Action<MapData> OnMapSelectedChanged;

    public void OnStart()
    {
        currentIndex = 0;
        UpdateSelection();
    }

    public void IncrementMapIndex()
    {
        currentIndex++;

        if (currentIndex >= maps.Length)
            currentIndex = 0;

        UpdateSelection();
    }

    public void DecrementMapIndex()
    {
        currentIndex--;

        if (currentIndex < 0)
            currentIndex = maps.Length;

        UpdateSelection();
    }

    private void UpdateSelection()
    {
        MapData map = maps[currentIndex];

        OnMapSelectedChanged?.Invoke(map);
        textResult.text = map.displayName;
    }
}
