// This enum needs to be written outside the class so it doesn't belong to it anymore
public enum MinigameOutcome
{
    None,       // You didn't come from a minigame
    Bad,        // You took a fat L
    Okay,       // Good enough to pass
    Good,       // Perfect
    Terrible    // You did the worst possible
}

// Static, so it survives scene loads (same idea as SceneHistory).
// Any minigame writes its result here, Level1 reads and clears it on arrival.
public static class MinigameResultData
{
    // this is the info for the new minigame you just came from
    public static string MinigameId = "";
    public static MinigameOutcome Outcome = MinigameOutcome.None;
    public static int Score;

    // completed minigames call this to give their information of how it went
    public static void Submit(string minigameId, MinigameOutcome outcome, int score = 0)
    {
        MinigameId = minigameId;
        Outcome = outcome;
        Score = score;
    }

    // returns true so long as your Minigame has an outcome as long as it isn't None
    public static bool HasPending() => Outcome != MinigameOutcome.None;

    // Clears the most recent result.
    public static void Clear()
    {
        MinigameId = "";
        Outcome = MinigameOutcome.None;
        Score = 0;
    }
}