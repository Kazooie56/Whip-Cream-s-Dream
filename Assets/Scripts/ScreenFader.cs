using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

// This script makes the screen fade to black, then fade to clear after a new scene is loaded
public class SceneFader : MonoBehaviour
{
    public static SceneFader Instance;

    public CanvasGroup canvasGroup;
    public float fadeDuration = 0.5f;
    private bool isLoading;

    void Awake()
    {
        // only keep one fader, even if you return to the scene that contains it
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
    }

    public void LoadScene(string sceneName)
    {
        if (isLoading)
        {
            return;   // ignore double clicks
        }

        StartCoroutine(FadeAndLoad(sceneName));
    }

    IEnumerator FadeAndLoad(string sceneName)
    {
        isLoading = true;
        canvasGroup.blocksRaycasts = true;   // blocks clicks during the fade

        // yeild return waits until something is done, so these three steps complete one at a time
        yield return UIFade.Fade(canvasGroup, 0f, 1f, fadeDuration);   // fade to black
        yield return SceneManager.LoadSceneAsync(sceneName);           // load the new scene
        yield return UIFade.Fade(canvasGroup, 1f, 0f, fadeDuration);   // fade to clear

        canvasGroup.blocksRaycasts = false;
        isLoading = false;
    }

    // Same idea as FadeAndLoad, but instead of loading a scene it runs something while the screen is black.
    public void FadeAndRun(System.Action whileBlack)
    {
        if (isLoading)
        {
            return;   // ignore if a fade is already happening
        }

        StartCoroutine(FadeAndRunRoutine(whileBlack));
    }

    IEnumerator FadeAndRunRoutine(System.Action whileBlack)
    {
        isLoading = true;
        canvasGroup.blocksRaycasts = true;

        yield return UIFade.Fade(canvasGroup, 0f, 1f, fadeDuration);   // fade to black
        whileBlack();                                                    // the teleport happens here, hidden by the black screen
        yield return UIFade.Fade(canvasGroup, 1f, 0f, fadeDuration);   // fade to clear

        canvasGroup.blocksRaycasts = false;
        isLoading = false;

    }
}