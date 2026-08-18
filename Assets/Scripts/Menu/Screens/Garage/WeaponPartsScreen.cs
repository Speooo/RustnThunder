using UnityEngine;

public class WeaponPartsScreen : MenuScreen
{
    [SerializeField] private WeaponPreview preview;

    private void Update()
    {
        preview.Tick();
    }
}
