using System.Collections.Generic;
using UnityEngine;

// Static data survives scene loads, just like SceneHistory.
// Saves the player's Position, Strawberries collected, Minigames beat, resetting progress
public static class GameState
{
    public static int Strawberries;
    public static HashSet<string> CollectedIds = new HashSet<string>();   // which strawberries are already taken

    public static bool HasSavedPosition;
    public static Vector3 SavedPosition;
    public static Quaternion SavedRotation;
    public static Quaternion SavedSpriteRotation;

    public static bool SavedFlipX;          // which way the sprite was facing
    public static float SavedCameraYaw;     // which way the camera was turned

    // Call right before leaving the level for any reason.
    public static void SavePlayer(Transform player)
    {
        SavedPosition = player.position;

        // This saves the player's camera's position. PlayerCamera.cs uses this value on awake.
        PlayerCamera playerCamera = Object.FindFirstObjectByType<PlayerCamera>();
        if (playerCamera != null)
            SavedCameraYaw = playerCamera.Yaw;

        HasSavedPosition = true;
    }

    // Call when starting a NEW game. Static data lasts until the game is closed,
    // so without this, a new game would keep the old progress.
    public static void ResetAll()
    {
        Strawberries = 0;
        CollectedIds.Clear();
        HasSavedPosition = false;
        MinigameResultData.ResetAll();
    }
}