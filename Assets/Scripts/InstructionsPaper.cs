using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class InstructionsPaper : MonoBehaviour
{
    public RectTransform paper;

    public float slideDuration = 0.4f;   // seconds.

    [Header("Music")]
    public AudioClip instructionsMusic;
    public AudioClip levelMusic;

    [Header("Scripts Disabled")]
    public MonoBehaviour[] scriptsToPause;

    private bool dismissing;
    private bool frozen;

    private void Awake()
    {
        if (paper == null)
            paper = GetComponent<RectTransform>();
    }

    private void Start()
    {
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
        if (dismissing)
            return;

        if (ConfirmPressed())
            StartCoroutine(SlideOutAndUnfreeze());
    }

    // Reads the devices directly, so it doesn't depend on any input actions being enabled.
    private bool ConfirmPressed()
    {
        bool click = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool space = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;

        return click || space;
    }

    private IEnumerator SlideOutAndUnfreeze()
    {
        dismissing = true;
        AudioManager.Instance.PlayPaperSlide();

        RectTransform parent = paper.parent as RectTransform;
        Vector2 start = paper.anchoredPosition;
        float distance = parent.rect.height + paper.rect.height;   // far enough to be fully off screen
        Vector2 end = start + Vector2.down * distance;

        float duration = Mathf.Max(0.01f, slideDuration);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / duration;   // unscaled, because timeScale is 0 right now

            float eased = Mathf.Clamp01(t);
            eased *= eased;                            // ease-in: starts slow, speeds up, like it's falling away

            paper.anchoredPosition = Vector2.LerpUnclamped(start, end, eased);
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

        // ...and hide the paper LAST. If this script is on the paper, SetActive(false) stops the coroutine,
        // so nothing placed after this line would run.
        paper.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (frozen)
            Time.timeScale = 1f;
    }
}