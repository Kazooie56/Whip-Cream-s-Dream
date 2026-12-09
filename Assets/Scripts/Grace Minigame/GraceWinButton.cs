using UnityEngine;

public class GraceWinButton : MonoBehaviour
{
    [Header("References")]
    public UIButtons sceneLoader;          // any UIButtons in the scene
    public string returnScene = "Level1";
    public string minigameId = "Movie";

    // This is on the win button
    public void SubmitWin()
    {
        MinigameResultData.Submit(minigameId, MinigameOutcome.Good);
        sceneLoader.LoadScene(returnScene);
    }

    // this is on the quit button
    public void SubmitLose()
    {
        MinigameResultData.Submit(minigameId, MinigameOutcome.Bad);
        sceneLoader.LoadScene(returnScene);
    }
}