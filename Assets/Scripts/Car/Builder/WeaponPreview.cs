using UnityEngine;

public class WeaponPreview : MonoBehaviour
{
    public Weapon currentWeapon;

    public void Tick()
    {
        if (currentWeapon == null)
            return;

        currentWeapon.Tick(Time.deltaTime);
        currentWeapon.ReceiveAmmo();
        
        if (currentWeapon.CanFire)
            currentWeapon.Fire(new InputState(0, 0, false, false, true, false));
    }
}
