using UnityEngine;

// Makes it so it happens last for all sprite changing things
[DefaultExecutionOrder(100)]
public class AlwaysFaceCamera : MonoBehaviour
{
    // PUT THIS ON ANY IMAGE / SPRITE THAT NEEDS TO ALWAYS FACE THE SCREEN
    public Transform cameraTransform;

    private void LateUpdate()
    {
        if (cameraTransform == null)
        {
            return;
        }

        transform.rotation = cameraTransform.rotation;        
    }
}