using TMPro;
using UnityEngine;

public class DriverResultsUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI driverIdText;
    [SerializeField] private TextMeshProUGUI finishTimeText;

    public void UpdateDriverResult(CarDriver driver)
    {
        if (driver.Id == 0)
            driverIdText.text = "Awesomest Player";
        else
            driverIdText.text = "Bot " + driver.Id.ToString();

        finishTimeText.text = driver.FinishedTime.ToString("F2");
    }
}
