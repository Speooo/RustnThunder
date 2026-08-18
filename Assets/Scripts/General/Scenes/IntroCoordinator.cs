using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

[DefaultExecutionOrder(50)]
public class IntroCoordinator : MonoBehaviour
{
    [SerializeField] private CarController playerCar;
    [SerializeField] private CarController botCar;
    [SerializeField] private PlayableDirector director;

    public int hintsStage { get; private set; }

    private void Awake()
    {
        // find weapon and attach
        Weapon wep = playerCar.transform.GetComponentInChildren<Weapon>();
        WeaponController wepCtrl = playerCar.transform.GetComponent<WeaponController>();

        wepCtrl.AttachWeapon(wep);
        wep.ReceiveInfiniteAmmo();
        //

        // player car
        playerCar.InitialiseCarController(PlayerInputCarControl.Instance);
        IntroCinematicCarInput cinput = new(this, false);
        playerCar.InitialiseCarController(cinput);
        //

        // bot car
        IntroCinematicCarInput botInput = new(this, true);
        botCar.InitialiseCarController(botInput);
        //

        StartCoroutine(CarStartBoost());
    }

    private void OnEnable()
    {
        director.stopped += OnTimelineFinished;
    }

    private void OnDisable()
    {
        director.stopped -= OnTimelineFinished;
    }

    private void OnTimelineFinished(PlayableDirector dir)
    {
        CameraController.Instance.TransitionToGameCam();
    }

    public void EnterNextHintStage()
    {
        hintsStage++;

        if (hintsStage == 3)
        {
            playerCar.InitialiseCarController(PlayerInputCarControl.Instance);
            playerCar.Input.SetInputLocked(false);

            botCar.GetComponent<CarHealth>().ReceiveDamage(80);
        }
    }

    private IEnumerator CarStartBoost()
    {
        float t = 2f;

        while (t > 0f)
        {
            t -= Time.fixedDeltaTime;

            playerCar.Rb.AddForce(playerCar.transform.forward * 15000f);
            yield return new WaitForFixedUpdate();
        }
    }
}
