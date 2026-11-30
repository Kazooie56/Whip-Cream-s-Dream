using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIButtons : MonoBehaviour
{
    public string sceneName;

    private void Awake()
    {
        if (!string.IsNullOrEmpty(sceneName) && TryGetComponent(out Button button))
            button.onClick.AddListener(() => LoadScene(sceneName));
    }

    // WARNING: NEEDS SCENEFADER IN THE SCENE TO WORK.
    public void LoadScene(string scene)
    {
        // SceneHistory's string will be overridden by the current scene's name before loading the new one
        SceneHistory.PreviousScene = SceneManager.GetActiveScene().name;

        // This gives the player it's rotation and position to save.
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            GameState.SavePlayer(player.transform);
        }

        Time.timeScale = 1f;   // in case we were paused when the button was pressed
        SceneFader.Instance.LoadScene(scene);
    }

    public void RestartScene()
    {
        LoadScene(SceneManager.GetActiveScene().name);
    }

    // Use only for clicking start game from the main menu
    public void NewGame(string scene)
    {
        GameState.ResetAll();
        LoadScene(scene);
    }

    public void PlayClick()
    {
        AudioManager.Instance.PlayButtonClick();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // Application.Quit does nothing in the editor, this makes it turn off
#else
        Application.Quit();
#endif
    }
}