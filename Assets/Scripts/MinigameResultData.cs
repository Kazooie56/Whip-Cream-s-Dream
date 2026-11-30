public enum MinigameOutcome { None, Bad, Okay, Good }

// Static, so it survives scene loads (same idea as SceneHistory).
// Any minigame writes its result here, Level1 reads and clears it on arrival.
public static class MinigameResultData
{
    public static string MinigameId = "";
    public static MinigameOutcome Outcome = MinigameOutcome.None;
    public static int Score;

    // Minigames that have already paid out their reward. Not cleared by Clear().
    private static readonly System.Collections.Generic.HashSet<string> rewarded =
        new System.Collections.Generic.HashSet<string>();

    public static bool HasPending => Outcome != MinigameOutcome.None;

    public static bool HasBeenRewarded(string minigameId) => rewarded.Contains(minigameId);
    public static void MarkRewarded(string minigameId) => rewarded.Add(minigameId);

    // Call this from GameState.ResetAll() so a new game can earn rewards again.
    public static void ResetAll()
    {
        Clear();
        rewarded.Clear();
    }

    public static void Submit(string minigameId, MinigameOutcome outcome, int score = 0)
    {
        MinigameId = minigameId;
        Outcome = outcome;
        Score = score;
    }

    public static void Clear()
    {
        MinigameId = "";
        Outcome = MinigameOutcome.None;
        Score = 0;
    }
}