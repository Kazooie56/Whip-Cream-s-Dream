using UnityEngine;

// For minigames that only end in a win or a loss (e.g. the movie minigame).
// Hook SubmitWin() to the button on the win panel and SubmitLose() to the one on the lose panel.
public class GraceWinButton : MonoBehaviour
{
    [Header("References")]
    public UIButtons sceneLoader;          // any UIButtons in the scene
    public string returnScene = "Level1";
    public string minigameId = "Movie";

    public void SubmitWin()
    {
        MinigameResultData.Submit(minigameId, MinigameOutcome.Good);
        sceneLoader.LoadScene(returnScene);
    }

    public void SubmitLose()
    {
        MinigameResultData.Submit(minigameId, MinigameOutcome.Bad);
        sceneLoader.LoadScene(returnScene);
    }
}