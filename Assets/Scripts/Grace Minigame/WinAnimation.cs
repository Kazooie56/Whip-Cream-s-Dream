using System.Collections;
using UnityEngine;

// I put this on the WinScreen. Play() gets called by MovieMinigame.cs when the player wins.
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

    // only gets called by MovieMinigame.cs when the player wins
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

        
        yield return UIFade.Fade(winImage, 0f, 1f, imageFadeTime);

        // setting Time.timeScale to 1 here lets us pause again if we want to replay after winning
        Time.timeScale = 1f;

        yield return UIFade.Fade(resultsButton, 0f, 1f, buttonFadeTime);

        // now the button can be seen and clicked
        resultsButton.interactable = true;
        resultsButton.blocksRaycasts = true;
    }
}