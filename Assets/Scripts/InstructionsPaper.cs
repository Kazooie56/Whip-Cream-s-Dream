using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class InstructionsPaper : MonoBehaviour
{
    public RectTransform paper;

    public float slideDuration = 0.4f;   // seconds.
    public float slideDistance = 7000f;

    [Header("Music")]
    public AudioClip instructionsMusic;
    public AudioClip levelMusic;

    [Header("Scripts Disabled")]
    public MonoBehaviour[] scriptsToPause;

    private bool dismissing;        // a bool for when we have begun the slide away animation
    private bool frozen;

    private void Start()
    {
        // make active, play music, freeze game and frozen = true
        paper.gameObject.SetActive(true);
        AudioManager.Instance.PlayMusic(instructionsMusic);
        Time.timeScale = 0f;
        frozen = true;

        foreach (MonoBehaviour script in scriptsToPause)
        {
            if (script != null)
                script.enabled = false;
        }
    }

    private void Update()
    {
        // don't start dupe coroutines
        if (dismissing)
            return;

        if (ConfirmPressed())
            StartCoroutine(SlideOutAndUnfreeze());
    }

    // Reads the devices directly, so it doesn't depend on any input actions being enabled.
    private bool ConfirmPressed()
    {
        // If you left click or press space bar
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            return true;

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            return true;

        return false;
    }

    private IEnumerator SlideOutAndUnfreeze()
    {
        dismissing = true;
        AudioManager.Instance.PlayPaperSlide();

        Vector2 start = paper.anchoredPosition;
        Vector2 end = start + Vector2.down * slideDistance;

        float timer = 0f;

        while (timer < slideDuration)
        {
            timer += Time.unscaledDeltaTime;   // unscaled, because timeScale is 0 right now
            paper.anchoredPosition = Vector2.Lerp(start, end, timer / slideDuration);
            yield return null;
        }

        // Unfreeze everything
        Time.timeScale = 1f;
        frozen = false;

        foreach (MonoBehaviour script in scriptsToPause)
        {
            if (script != null)
                script.enabled = true;
        }

        AudioManager.Instance.PlayMusic(levelMusic);

        // SetActive(false) stops the coroutine
        // so nothing placed after this line will work.
        paper.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (frozen)
            Time.timeScale = 1f;
    }
}