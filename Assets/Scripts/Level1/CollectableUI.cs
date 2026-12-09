using UnityEngine;
using TMPro;
using System.Collections;

// This is only for the strawberries count
public class CollectableUI : MonoBehaviour
{
    public static CollectableUI Instance;

    public TMP_Text countText;
    public CanvasGroup canvasGroup;

    public float fadeDuration = 0.27f;
    public float visibleTime = 1.5f;

    private Coroutine fadeRoutine;

    // create UI and make it invisible
    void Awake()
    {
        Instance = this;
        canvasGroup.alpha = 0f;
    }
    void Start()
    {
        // show the saved count (the group stays invisible)
        countText.text = GameState.Strawberries.ToString();
    }

    // This line means Count is whatever GameState.Strawberries is right now.
    public int Count => GameState.Strawberries;

    // code for whenever any amount is added.
    public void AddCollectable(int amount)
    {
        GameState.Strawberries += amount;
        countText.text = GameState.Strawberries.ToString();

        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }

        fadeRoutine = StartCoroutine(UIPopup());
    }

    IEnumerator UIPopup()
    {
        // fade in
        if (canvasGroup.alpha < 1f)                     // if it's not fully opaque
        {
            // fade in until it is
            yield return UIFade.Fade(canvasGroup, canvasGroup.alpha, 1f, fadeDuration);   
        }

        float timer = visibleTime;
        while (timer > 0f)                  // wait for as long as timer / visibleTime is not at zero
        {
            timer -= Time.deltaTime;
            yield return null;              // do nothing, aka wait
        }

        // fade out
        yield return UIFade.Fade(canvasGroup, 1f, 0f, fadeDuration);
    }
}
