using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// Put this on an empty object in the results scene.
public class ResultsScreen : MonoBehaviour
{
    public TMP_Text youCollectedText;
    public TMP_Text strawberryText;
    public Animator resultAnimator;             // background Image
    public InputActionReference pauseAction;    // Esc
    public string titleScene = "TitleScreen";

    [Header("Timing")]
    public float textDelay = 2f;                // wait before each section takes
    public float updateInterval = 0.1f;         // seconds between each number
    public int randomNumberCount = 20;          // how many random numbers show before the real one
    public float resultDelay = 1.5f;            // wait after the real number before the happy / sad image

    [Header("Result")]
    public int strawberriesNeeded = 50;         // this many or more = happy
    public string GoodResult = "GoodResult";    // names of the states in the Animator
    public string BadResult = "BadResult";

    private bool finished;

    void OnEnable()
    {
        pauseAction.action.Enable();
    }

    void OnDisable()
    {
        pauseAction.action.Disable();
    }

    void Start()
    {
        youCollectedText.text = "";
        strawberryText.text = "";
        StartCoroutine(ShowResults());
    }

    IEnumerator ShowResults()
    {
        yield return new WaitForSecondsRealtime(textDelay);
        youCollectedText.text = "You Collected...";

        yield return new WaitForSecondsRealtime(textDelay);
        strawberryText.text = "Strawberries: ";

        yield return new WaitForSecondsRealtime(textDelay);
        // random numbers first
        for (int i = 0; i < randomNumberCount; i++)
        {
            yield return new WaitForSecondsRealtime(updateInterval);
            strawberryText.text = "Strawberries = " + Random.Range(1, 101);   // 1 to 100 (the top number is excluded)
        }

        // then the real one
        yield return new WaitForSecondsRealtime(updateInterval);
        strawberryText.text = "Strawberries = " + GameState.Strawberries;

        yield return new WaitForSecondsRealtime(resultDelay);

        if (GameState.Strawberries >= strawberriesNeeded)
        {
            resultAnimator.Play(GoodResult);
        }
        else
        {
            resultAnimator.Play(BadResult);
        }

        finished = true;   // Esc only works from here on
    }

    void Update()
    {
        if (!finished || !pauseAction.action.WasPressedThisFrame())
        {
            return;
        }

        GameState.ResetAll();
        SceneFader.Instance.LoadScene(titleScene);
    }
}