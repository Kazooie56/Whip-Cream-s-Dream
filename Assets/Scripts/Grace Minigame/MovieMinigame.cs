using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class MovieMinigame : MonoBehaviour
{
    [Header("Input")]
    public InputActionReference talkAction;      // your Jump action

    [Header("Gameplay Values")]
    public float movieLength = 120f;             // seconds (2 minutes)

    // Meters, all go from 0 - 1
    public float conversationFillRate = 0.03f;   // holding space
    public float backgroundNoiseAnger = 0.015f;  // when Grace is trying to watch the movie
    public float caughtTalkingAnger = 1f;        // talking in Grace's face
    public float GraceCalmingRate = 0.05f;       // while not talking

    public string angryParameter = "Angry";     // bool for the animator
    public float angryThreshold = 0.8f;        // when angry animations play
    private bool graceAngry;

    [Header("Grace Looking")]
    public float minTimeBetweenLooks = 1f;      // how long before she looks
    public float maxTimeBetweenLooks = 8f;
    public float minLookDuration = 1f;        // How long she stares
    public float maxLookDuration = 3f;

    [Header("UI")]
    public Slider conversationBar;
    public Slider angerBar;
    public TMP_Text timerText;
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Animation")]
    public Animator graceAnimator;
    public string lookingParameter = "Looking";  // bool on Grace's animator
    public Animator playerAnimator;
    public string talkingParameter = "Talking";  // bool on the player's animator

    [Header("Return")]
    public UIButtons sceneLoader;
    public string returnScene = "Level1";
    public string minigameId = "Movie";

    // Three States. Playing, Win, and Lose. Start as Playing
    private enum State { Playing, Won, Lost }
    private State state = State.Playing;

    // three floats for each of the meters
    private float conversation;
    private float anger;
    private float timeLeft;

    private bool graceLooking;
    private float lookTimer;

    private void OnEnable()
    {
        talkAction.action.Enable();
    }

    private void OnDisable()
    {
        talkAction.action.Disable();
    }

    private void Start()
    {
        // start timer and begin with Grace not paying attention
        timeLeft = movieLength;
        lookTimer = Random.Range(minTimeBetweenLooks, maxTimeBetweenLooks);

        // Set both panels off
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        if (losePanel != null)
        {
            losePanel.SetActive(false);
        }

        UpdateUI();
    }

    private void Update()
    {
        // If not playing, stop.
        if (state != State.Playing)
            return;

        // You are talking if you hold Jump / Space bar.
        bool talking = talkAction.action.IsPressed();

        UpdateGrace();

        if (talking)
        {
            // your meter goes up by default when talking
            conversation += conversationFillRate * Time.deltaTime;

            // grace gets super angry if she catches you talking, not angry if you aren't
            if (graceLooking)
            {
                anger += caughtTalkingAnger * Time.deltaTime;
            }
            else
            {
                anger += backgroundNoiseAnger * Time.deltaTime;
            }
        }
        else
        {
            anger -= GraceCalmingRate * Time.deltaTime;
        }

        // prevents the meters from going below 0
        conversation = Mathf.Clamp01(conversation);
        anger = Mathf.Clamp01(anger);

        UpdateGraceAngry();

        // Subtracts time and is used for ending the game
        timeLeft -= Time.deltaTime;

        // play talking animation for Player
        if (playerAnimator != null)
            playerAnimator.SetBool(talkingParameter, talking);

        UpdateUI();

        // if conversation is full
        if (conversation >= 1f)
        {
            EndGame(true);
        }

        // if you make Grace too angry or run out of time
        else if (anger >= 1f || timeLeft <= 0f)
        {
            EndGame(false);
        }
    }

    // Grace flips between looking at the movie and looking at the player on random timers.
    private void UpdateGrace()
    {
        // timer goes down, 
        lookTimer -= Time.deltaTime;

        // if it's not 0, then ignore the rest
        if (lookTimer > 0f)
        {
            return;
        }

        // Writing bool = !bool makes it switch on or off, I didn't know that!
        // Makes Grace switch between looking at the movie or looking at the screen.
        graceLooking = !graceLooking;

        if (graceLooking)
            lookTimer = Random.Range(minLookDuration, maxLookDuration);
        else
            lookTimer = Random.Range(minTimeBetweenLooks, maxTimeBetweenLooks);

        // Grace looking animation plays
        if (graceAnimator != null)
            graceAnimator.SetBool(lookingParameter, graceLooking);
    }

    private void UpdateUI()
    {
        // updates the bar to match the values
        if (conversationBar != null)
        {
            conversationBar.value = conversation;
        }
        if (angerBar != null)
        {
            angerBar.value = anger;
        }


        if (timerText != null)
        {
            // basically turns the time remaining to round up always, then into a string for the text
            timerText.text = Mathf.CeilToInt(timeLeft).ToString();
        }
    }

    private void UpdateGraceAngry()
    {
        bool nowAngry = anger > angryThreshold;

        // only tell the Animator when it actually changes
        if (nowAngry == graceAngry)
            return;

        graceAngry = nowAngry;

        if (graceAnimator != null)
            graceAnimator.SetBool(angryParameter, graceAngry);
    }

    private void EndGame(bool won)
    {
        if (won)
        {
            state = State.Won;
        }
        else
        {
            state = State.Lost;
        }

        if (won && winPanel != null)
        {
            winPanel.SetActive(true);
        }

        if (!won && losePanel != null)
        {
            losePanel.SetActive(true);
        }

        MinigameResultData.Submit(minigameId, won ? MinigameOutcome.Good : MinigameOutcome.Bad);
    }
}