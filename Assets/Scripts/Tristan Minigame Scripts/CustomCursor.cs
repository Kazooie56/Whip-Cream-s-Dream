using UnityEngine;
using UnityEngine.InputSystem;

// This makes a sprite follow the player's mouse.
public class CustomCursor : MonoBehaviour
{
    public Animator animator;
    public string clickParameter = "Clicked";   // NAME OF BOOL IN ANIMATOR
    public bool hideCursor = true;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    // Immediately hide cursor if hideCursor is true
    private void OnEnable()
    {
        if (hideCursor)
        {
            Cursor.visible = false;
        }
    }

    private void OnDisable()
    {
        Cursor.visible = true;
    }

    private void Update()
    {
        if (Mouse.current == null)
        {
            return;
        }

        // Since the canvas is overlayed, it lines up one to one.
        transform.position = Mouse.current.position.ReadValue();

        // tells the animator to close the hand when held
        animator.SetBool(clickParameter, Mouse.current.leftButton.isPressed);
    }
}