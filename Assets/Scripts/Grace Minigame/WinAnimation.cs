using System.Collections;
using UnityEngine;

// Put this on any active object in the scene. Call Play() when the player wins.
public class WinAnimation : MonoBehaviour
{
    public CanvasGroup winImage;            // the win image (needs a CanvasGroup on it)
    public CanvasGroup resultsButton;       // the See Results button (needs a CanvasGroup on it)
    public AudioClip winMusic;              // song

    public float imageFadeTime = 5f;      // seconds to fade in the win image
    public float buttonFadeTime = 1f;       // seconds to fade in the button afterwards

    public MonoBehaviour[] disableOnWin;

    private bool playing;

    void Awake()
    {
        // Both start invisible. Turning off raycasts stops them from blocking clicks while you can't see them.
        winImage.alpha = 0f;
        winImage.blocksRaycasts = false;

        resultsButton.alpha = 0f;
        resultsButton.interactable = false;
        resultsButton.blocksRaycasts = false;
    }

    public void Play()
    {
        if (playing)
        {
            return;
        }

        playing = true;
        StartCoroutine(WinRoutine());
    }

    IEnumerator WinRoutine()
    {
        Time.timeScale = 0f;   // freeze the game

        foreach (MonoBehaviour script in disableOnWin)
        {
            if (script != null)
                script.enabled = false;
        }

        if (winMusic != null)
        {
            AudioManager.Instance.PlayMusic(winMusic);
        }

        // UIFade uses unscaled time, so these still play while the game is frozen
        yield return UIFade.Fade(winImage, 0f, 1f, imageFadeTime);
        Time.timeScale = 1f;   // freeze the game
        yield return UIFade.Fade(resultsButton, 0f, 1f, buttonFadeTime);

        // now the button can be seen and clicked
        resultsButton.interactable = true;
        resultsButton.blocksRaycasts = true;
    }
}