using UnityEngine;

public class SpriteFlip : MonoBehaviour
{
    // mirrors the direction changing logic
    public bool artFacesLeft = true;

    // Sideways speed needed before the sprite flips. Prevents flickering when slowing down
    // or when moving straight toward/away from the camera."
    public float deadZone = 0.5f; 

    public Transform cameraTransform; //Leave empty to use the camera tagged MainCamera.

    private SpriteRenderer spriteRenderer;
    private CharacterController controller;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        controller = GetComponentInParent<CharacterController>();
    }

    private void Update()
    {
        // Stop if Awake didn't work
        if (controller == null || cameraTransform == null)
            return;

        // controller.velocity uses the CharacterController's built in information that stores exactly how fast you're moving
        Vector3 velocity = controller.velocity;
        // y is made zero so that jumping and falling don't count.
        velocity.y = 0f;

        // Turns the camera's velocity which is normally in world units, and converts it to local units.
        // x is how fast we move to the right
        float sideways = cameraTransform.InverseTransformDirection(velocity).x;

        // if she's moving to the right side more than the deadzone
        if (sideways > deadZone)
        {
            spriteRenderer.flipX = artFacesLeft;      // flip sprite
                                                      // ONLY WHILE BOOL IS ACTIVE
        }
        // if moving left more than deadzone
        else if (sideways < -deadZone)
        {
            spriteRenderer.flipX = !artFacesLeft;     // don't flip
        }
    }
}