using UnityEngine;
using UnityEngine.InputSystem;

// Literally just a script that makes pressing exit here load the title screen.
public class ControlsScreenQuit : MonoBehaviour
{
    public InputActionReference pauseAction;
    public string fallbackScene = "TitleScreen";

    private void OnEnable()
    {
        pauseAction.action.Enable();
    }

    private void OnDisable()
    {
        pauseAction.action.Disable();
    }

    private void Update()
    {
        if (!pauseAction.action.WasPressedThisFrame())
        {
            return;
        }

        string sceneToLoad;

        if (string.IsNullOrEmpty(SceneHistory.PreviousScene))
        {
            sceneToLoad = fallbackScene;
        }
        else
        {
            sceneToLoad = SceneHistory.PreviousScene;
        }


        SceneFader.Instance.LoadScene(sceneToLoad);
        AudioManager.Instance.PlayButtonClick();
    }
}
