using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectGrabber : MonoBehaviour
{
    [Header("Input Actions")]
    public InputActionReference grabAction;          // Left Mouse Button
    public InputActionReference rotateLeftAction;    // e.g. Camera Left
    public InputActionReference rotateRightAction;   // e.g. Camera Right

    [Header("References")]
    public Camera cam;
    public LayerMask grabbableLayers = ~0;

    [Header("Dragging")]
    public float dragForcePerMass = 100f;
    public float dampingRatio = 1f;                  // 1 = no bouncing, lower = bouncier
    public float frequency = 5f;                     // how stiff the pull feels

    [Header("Rotation")]
    public float rotateSpeed = 180f;                 // degrees per second at full speed
    public float rotateAcceleration = 720f;          // how quickly it speeds up / slows down

    private Rigidbody2D heldBody;                   // Whatever it is that you're currently holding
    private TargetJoint2D joint;                    // Weird name but it's basically the new location the physics wants to take it.
    private float rotationInput;

    private void OnEnable()
    {
        grabAction.action.Enable();
        rotateLeftAction.action.Enable();
        rotateRightAction.action.Enable();
    }

    private void OnDisable()
    {
        Release();
        grabAction.action.Disable();
        rotateLeftAction.action.Disable();
        rotateRightAction.action.Disable();
    }

    private void Update()
    {
        // If no mouse, stop
        if (Mouse.current == null)
            return;

        // mouseWorld is where our Mouse will be in the world.
        Vector2 mouseWorld = MouseWorldPosition();

        // Start dragging
        if (grabAction.action.WasPressedThisFrame() && heldBody == null)
        {
            TryGrab(mouseWorld);
        }

        // Stop dragging (also covers the object getting destroyed while held)
        if (heldBody != null && (!grabAction.action.IsPressed() || joint == null))
        {
            Release();
        }

        if (heldBody == null)
        {
            rotationInput = 0f;
            return;
        }

        // The joint pulls the grabbed point toward the mouse.
        joint.target = mouseWorld;

        // Q or E give -1, 0, or 1.
        rotationInput = (rotateRightAction.action.IsPressed() ? 1f : 0f)
                      - (rotateLeftAction.action.IsPressed() ? 1f : 0f);
    }

    private void FixedUpdate()
    {
        if (heldBody == null)
            return;

        // Speed up and slow down smoothly instead of snapping to full speed.
        // E turns clockwise, which is a negative angle in 2D, so we flip the sign.
        float targetAngularVelocity = -rotationInput * rotateSpeed;
        heldBody.angularVelocity = Mathf.MoveTowards(
            heldBody.angularVelocity, targetAngularVelocity, rotateAcceleration * Time.fixedDeltaTime);
    }

    private void TryGrab(Vector2 mouseWorld)
    {
        // If the mouse's point overlaps with any layer tagged grabbable
        Collider2D hit = Physics2D.OverlapPoint(mouseWorld, grabbableLayers);
        if (hit == null)
            return;

        // attachedRigidbody returns the root body, so clicking any collider of a compound object (the table) grabs the whole thing.
        Rigidbody2D body = hit.attachedRigidbody;
        if (body == null || body.bodyType != RigidbodyType2D.Dynamic)
            return;

        // makes whatever you're
        heldBody = body;
        heldBody.WakeUp();

        if (heldBody.TryGetComponent(out GrabSound grabSound))
            grabSound.OnGrabbed();

        // This one is the actual joint
        joint = heldBody.gameObject.AddComponent<TargetJoint2D>();

        // doesn't let Unity pick the pull destination
        joint.autoConfigureTarget = false;
        // instead of moving it to the center, makes it stay where you grabbed
        joint.anchor = heldBody.transform.InverseTransformPoint(mouseWorld);
        // the target is your mouse
        joint.target = mouseWorld;
        // this is how much force your grab can apply
        joint.maxForce = dragForcePerMass * heldBody.mass;
        // this is how strictly it follows your mouse, 1 = instant, less than 1 equals bouncy
        joint.dampingRatio = dampingRatio;
        // The speed it will follow the mouse.
        joint.frequency = frequency;
    }

    private void Release()
    {
        if (heldBody != null && heldBody.TryGetComponent(out GrabSound grabSound))
            grabSound.OnReleased();

        // the joint created on grab gets deleted
        if (joint != null)
            Destroy(joint);

        joint = null;
        heldBody = null;
        rotationInput = 0f;
    }


    private Vector2 MouseWorldPosition()
    {
        // Converts the mouse's position to world units
        return cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
    }
}