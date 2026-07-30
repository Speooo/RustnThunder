using UnityEngine;

public class WeaponPreview : MonoBehaviour
{
    [SerializeField] private GarageCombatUIManager ui;

    public Weapon currentWeapon;

    private bool isActive;

    private void OnEnable()
    {
        ui.OnGarageCombatStateChanged += OnStateChanged;
    }

    private void OnDisable()
    {
        ui.OnGarageCombatStateChanged -= OnStateChanged;
    }

    private void OnStateChanged(GarageCombatUIManager.GarageCombatState obj)
    {
        if (obj == GarageCombatUIManager.GarageCombatState.Weapons)
            isActive = true;
        else
            isActive = false;
    }

    private void Update()
    {
        if (currentWeapon == null || !isActive)
            return;

        currentWeapon.Tick(Time.deltaTime);
        
        if (currentWeapon.CanFire)
            currentWeapon.Fire(new InputState(0, 0, false, false, true, false));
    }
}
