using UnityEngine;

// Put this on the player. This handles returning the player to where they last left off.
public class RestorePlayerPosition : MonoBehaviour
{
    // Awake instead of Start so the position is fixed before the camera's Start reads it.
    private void Awake()
    {
        if (!GameState.HasSavedPosition)
            return;

        CharacterController controller = GetComponent<CharacterController>();

        // Prevent the playercontroller from causing a ruckus
        controller.enabled = false;
        transform.position = GameState.SavedPosition;
        controller.enabled = true;
    }
}