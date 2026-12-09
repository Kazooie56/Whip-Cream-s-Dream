using System.Collections.Generic;
using UnityEngine;

// Static data survives scene loads, just like SceneHistory.
// Saves the player's Position, Strawberries collected, Minigames beat, resetting progress
public static class GameState
{
    public static int Strawberries;                         // how many strawberries you collected
    public static List<string> CollectedIds = new();        // which strawberries are already taken
    public static List<string> RewardedMinigames = new();   // Minigames that have already paid out their reward get added to this List

    public static bool HasSavedPosition;                    // if the player has a position to restore
    public static Vector3 SavedPosition;                    // where it is
    public static float SavedCameraYaw;                     // which way the camera was turned

    // Call right before leaving level1 for any reason.
    public static void SavePlayer(Transform player)
    {
        SavedPosition = player.position;

        // This saves the player's camera's position. PlayerCamera.cs uses this value on awake.
        PlayerCamera playerCamera = Object.FindFirstObjectByType<PlayerCamera>();
        if (playerCamera != null)
            SavedCameraYaw = playerCamera.yaw;

        HasSavedPosition = true;
    }

    // Checks if a minigame has already given out its reward
    public static bool HasBeenRewarded(string minigameId)
    {
        return RewardedMinigames.Contains(minigameId);
    }

    // Marks that minigame as rewarded. Cleared by ResetAll() so a new game can earn it again.
    public static void MarkRewarded(string minigameId)
    {
        if (!RewardedMinigames.Contains(minigameId))
            RewardedMinigames.Add(minigameId);
    }

    // Call when starting a NEW game. Static data lasts until the game is closed,
    // so without this, a new game would keep the old progress.
    public static void ResetAll()
    {
        Strawberries = 0;
        CollectedIds.Clear();
        RewardedMinigames.Clear();
        HasSavedPosition = false;
        MinigameResultData.Clear();     // just the mailbox now
    }
}