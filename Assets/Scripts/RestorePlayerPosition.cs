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

        // A CharacterController overrides direct position changes unless it's switched off first.
        controller.enabled = false;
        transform.SetPositionAndRotation(GameState.SavedPosition, GameState.SavedRotation);
        controller.enabled = true;

        SpriteRenderer sprite = GetComponentInChildren<SpriteRenderer>();
        if (sprite != null)
            sprite.transform.localRotation = GameState.SavedSpriteRotation;
    }
}