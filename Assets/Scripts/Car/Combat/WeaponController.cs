using UnityEngine;

public class WeaponController : MonoBehaviour
{
    private ICarInputSource inputSource;
    private Weapon currentWeapon;
    private CarHealth friendly;

    public Weapon Weapon => currentWeapon;
    public CarHealth Friendly => friendly;

    private void Awake()
    {
        friendly = GetComponent<CarHealth>();
    }

    public void AttachWeapon(Weapon weapon)
    {
        currentWeapon = weapon;

        if (TryGetComponent<AiDriver>(out _))
            inputSource = GetComponent<ICarInputSource>();
        else
        {
            inputSource = PlayerInputCarControl.Instance;

            if (currentWeapon.Data.autoTargeting)
            {
                AutotargetingCrosshair.Instance.Initialise(currentWeapon);
            }
        }

        currentWeapon.LinkCarToWeapon(friendly);
    }

    private void Update()
    {
        if (inputSource == null) return;

        InputState input = inputSource.GetInput();

        currentWeapon.Tick(Time.deltaTime);
        //currentWeapon.HandleRotation(input.AimDirection);

        if (input.PrimaryFire && currentWeapon.CanFire)
        {
            currentWeapon.Fire(input);
        }
    }
}
