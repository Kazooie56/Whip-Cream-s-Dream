using UnityEngine;

// Put this on the Submit button in the Tristan tea minigame.
public class SubmitTeaButton : MonoBehaviour
{
    [Header("References")]
    public UIButtons sceneLoader;
    public string returnScene = "Level1";
    public string minigameId = "Tea";

    [Header("Score Thresholds")]
    public int goodThreshold = 100;        // score >= this is Good (a win) 
    public int okayThreshold = 70;         // score >= this is Okay (still a win)
    public int badThreshold = -109;          // score >= this is Bad

    public void Submit()
    {
        int score = TastinessManager.Instance.Score;

        // this functions as a button that can return all possible endings in one.
        MinigameOutcome outcome =
            score >= goodThreshold ? MinigameOutcome.Good :
            score >= okayThreshold ? MinigameOutcome.Okay :
            score >= badThreshold ? MinigameOutcome.Bad :
                                    MinigameOutcome.Terrible;

        MinigameResultData.Submit(minigameId, outcome, score);
        sceneLoader.LoadScene(returnScene);
    }
}