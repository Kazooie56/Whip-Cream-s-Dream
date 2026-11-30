using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 targetOffset = new Vector3(0f, 1.5f, 0f);
    public float distance = 6f;
    public float pitch = 20f;

    public float snapAngle = 30f;
    public float snapSpeed = 240f;  // speed the camera turns at

    public InputActionReference rotateLeftAction;
    public InputActionReference rotateRightAction;

    // this is the player camera's yaw
    private float yaw;
    public float Yaw => yaw;    // exists so GameState.cs can read the camera's rotation
    private float pendingRotation;  // remainer of how much turn needs to happen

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
        yaw = target.eulerAngles.y; // start behind the player
        
        // makes the Camera's Yaw the same as it was when it was last saved
        if (GameState.HasSavedPosition)
            yaw = GameState.SavedCameraYaw;   // pick up where the camera was turned
    }

    // LateUpdate so the camera moves after the player does.
    private void LateUpdate()
    {
        HandleSnapRotation();

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.position = target.position + targetOffset + rotation * Vector3.back * distance;
        transform.rotation = rotation;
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

        float delta = Mathf.MoveTowards(0f, pendingRotation, snapSpeed * Time.deltaTime);
        yaw += delta;
        pendingRotation -= delta;
    }
}