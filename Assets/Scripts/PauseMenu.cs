using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// Handles esc to trigger pausing
// NOTE: MAKE SURE IT'S NOT ON THE PAUSE MENU ITSELF OR IT WON'T WORK
public class PauseMenu : MonoBehaviour
{
    public InputActionReference pauseAction;    // pause button / Esc
    public GameObject pausePanel;               // everything that should show up when paused
    public TMP_Text strawberryText;             // strawberry count text if necessary
    public AudioClip pauseSound;                
    public AudioClip pauseMusic;

    private AudioClip levelMusic;
    private float levelMusicTime;

    public MonoBehaviour[] disableWhilePaused;

    private bool isPaused;

    private void OnEnable()
    {
        pauseAction.action.Enable();
    }

    private void OnDisable()
    {
        pauseAction.action.Disable();
    }

    // Disable immediately
    private void Start()
    {
        pausePanel.SetActive(false);
    }

    // Use update to constantly check for pause presses
    private void Update()
    {
        if (!pauseAction.action.WasPressedThisFrame())
            return;

        // even if timescale changes elsewhere, it wouldn't affect isPaused
        if (isPaused)
            UnPause();
        else
        {
            // Something else (like the intro paper) already freezes the game, so don't pause on top of it.
            // Otherwise Resume would set timeScale to 1 and unfreeze the game underneath it.
            if (Time.timeScale == 0f)
            {
                return;
            }

            Pause();
        }
    }

    // When paused, freeze game, update strawberry count and show pause menu
    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;
        AudioManager.Instance.PlaySFX(pauseSound);

        if (pauseMusic != null)
        {
            // remember what was playing and where, so we can go back to it
            levelMusic = AudioManager.Instance.musicSource.clip;
            levelMusicTime = AudioManager.Instance.musicSource.time;

            AudioManager.Instance.PlayMusic(pauseMusic);
        }

        // writes however many strawberries the player has collected so far and makes pause enabled
        if (strawberryText != null)
            strawberryText.text = GameState.Strawberries.ToString();

        pausePanel.SetActive(true);

        // diables these scripts
        foreach (MonoBehaviour script in disableWhilePaused)
            script.enabled = false;
    }

    // Also hooked up to the Resume button's OnClick.
    public void UnPause()
    {
        isPaused = false;
        Time.timeScale = 1f;

        if (pauseMusic != null)
        {
            AudioManager.Instance.PlayMusic(levelMusic);

            // pick the level song back up where it left off instead of restarting it
            if (levelMusic != null)
            {
                AudioManager.Instance.musicSource.time = levelMusicTime;
            }
        }

        pausePanel.SetActive(false);

        // another "disable these scripts" thing
        foreach (MonoBehaviour script in disableWhilePaused)
            script.enabled = true;
    }
}