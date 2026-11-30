using UnityEngine;
using UnityEngine.UI;

// Put this on the Submit button in the Tristan tea minigame.
// Don't set 'sceneName' on a UIButtons on the same button, or it will
// load the scene before this script stores the result.
public class SubmitTeaButton : MonoBehaviour
{
    [Header("References")]
    public UIButtons sceneLoader;          // any UIButtons in the scene
    public string returnScene = "Level1";
    public string minigameId = "Tea";

    [Header("Score Thresholds")]
    public int goodThreshold = 100;        // score >= this is Good (a win)
    public int okayThreshold = 70;         // score >= this is Okay, below is Bad

    public void Submit()
    {
        int score = TastinessManager.Instance.Score;

        MinigameOutcome outcome =
            score >= goodThreshold ? MinigameOutcome.Good :
            score >= okayThreshold ? MinigameOutcome.Okay :
                                     MinigameOutcome.Bad;

        MinigameResultData.Submit(minigameId, outcome, score);
        sceneLoader.LoadScene(returnScene);
    }
}