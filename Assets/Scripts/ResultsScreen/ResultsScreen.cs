using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ResultsScreen : MonoBehaviour
{
    public TMP_Text youCollectedText;
    public TMP_Text strawberryText;
    public Animator resultAnimator;             // background Image
    public InputActionReference pauseAction;    // Esc
    public string titleScene = "TitleScreen";

    [Header("Timing")]
    public float textDelay = 1.5f;              // wait before each section takes
    public float updateInterval = 0.1f;         // seconds between each number
    public int randomNumberCount = 20;          // how many random numbers show before the real one
    public float resultDelay = 1.5f;            // wait after the real number before the happy / sad image

    [Header("Result")]
    public int strawberriesNeeded = 50;         // this many or more = happy
    public string GoodResult = "GoodResult";    // names of the states in the Animator
    public string BadResult = "BadResult";

    public AudioClip drumRoll;
    public AudioClip crowdYay;
    public AudioClip crowdBoo;

    private bool finished;                      // Esc only works from here on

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
        // both text should be blank and then it should start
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


        // plays a drum roll as it spits out a new random number every updateInterval seconds
        // then ends on the real one.
        yield return new WaitForSecondsRealtime(textDelay);
        AudioManager.Instance.PlaySFX(drumRoll);
        for (int i = 0; i < randomNumberCount; i++)
        {
            
            yield return new WaitForSecondsRealtime(updateInterval);

            // 1 to 100 (the top number is excluded)
            strawberryText.text = "Strawberries = " + Random.Range(1, 101);
        }
        yield return new WaitForSecondsRealtime(updateInterval);
        strawberryText.text = "Strawberries = " + GameState.Strawberries;

        // waits for a moment before showing whether you got the good or bad result
        yield return new WaitForSecondsRealtime(resultDelay);

        if (GameState.Strawberries >= strawberriesNeeded)
        {
            AudioManager.Instance.PlaySFX(crowdYay);
            resultAnimator.Play(GoodResult);
        }
        else
        {
            AudioManager.Instance.PlaySFX(crowdBoo);
            resultAnimator.Play(BadResult);
        }

        finished = true;   
    }

    void Update()
    {
        // If you press escape once it's over, reset all your saved data and load the title screen
        if (!finished || !pauseAction.action.WasPressedThisFrame())
        {
            return;
        }
        GameState.ResetAll();
        SceneFader.Instance.LoadScene(titleScene);
    }
}