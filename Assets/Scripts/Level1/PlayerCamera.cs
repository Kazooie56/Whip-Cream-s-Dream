using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCamera : MonoBehaviour
{
    public Transform target;                            // what the camera follows, the player
    public Vector3 targetOffset = new(0f, 1f, 0f);      // the camera's targetOffset
    public float distance = 6f;                         // it's local distance away
    public float pitch = 20f;                           // how much it's rotated down on the x

    public float snapAngle = 30f;   // how many degrees it turns each q or e press
    public float snapSpeed = 240f;  // speed the camera turns at

    public InputActionReference rotateLeftAction;
    public InputActionReference rotateRightAction;

    
    public float yaw;               // this is the player camera's yaw. public for GameState
    private float pendingRotation;  // remainder of how much turn needs to happen

    private void OnEnable()
    {
        rotateLeftAction.action.Enable();
        rotateRightAction.action.Enable();
    }

    private void OnDisable()
    {
        rotateLeftAction.action.Disable();
        rotateRightAction.action.Disable();
    }

    private void Start()
    {
        yaw = target.eulerAngles.y; //eulerAngles is just the Y rotation in world transform
        
        // makes the Camera's Yaw the same as it was when it was last saved
        if (GameState.HasSavedPosition)
            yaw = GameState.SavedCameraYaw;   // pick up where the camera was turned
    }

    // LateUpdate so the camera moves after the player does.
    private void LateUpdate()
    {
        HandleSnapRotation();

        // rotates the camera based on your x (which is the up and down) and the y (which is the left and right, which is weird but I kinda get it)
        // the last is zero because who rotates the z in a 3D platformer.
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        // this sets both position and rotation.
        // position is your target, then moved by the offset, then the rotation which is pitch, aka 20* downwards, and vector3.back is (0,0,-1) and since we multiply it by rotation, it's essentially local
        transform.SetPositionAndRotation(target.position + targetOffset + rotation * Vector3.back * distance, rotation);
    }

    private void HandleSnapRotation()
    {
        // now you can't turn the camera while paused.
        if (Time.timeScale == 0f)
            return;

        // if Q was pressed, add the negative amount to the pendingRotation
        if (rotateLeftAction.action.WasPressedThisFrame())
        {
            pendingRotation -= snapAngle;
        }

        // if E was pressed, add the positive amount to the pendingRotation
        if (rotateRightAction.action.WasPressedThisFrame())
        {
            pendingRotation += snapAngle;
        }

        // do both of those until you've rotated enough to get your goal.
        if (pendingRotation == 0f)
            return;

        // this depletes the remaining rotation left
        float delta = Mathf.MoveTowards(0f, pendingRotation, snapSpeed * Time.deltaTime);
        yaw += delta;
        pendingRotation -= delta;
    }
}