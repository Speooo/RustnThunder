using UnityEngine;

public class SetupSceneController : MonoBehaviour
{
    public void Continue()
    {
        GameFlowManager.Instance.OnSetupFinished();
    }
}
