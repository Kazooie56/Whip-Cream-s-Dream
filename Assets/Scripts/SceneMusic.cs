using UnityEngine;

// If this is in a scene, the scene's music will be this:
public class SceneMusic : MonoBehaviour
{
    public AudioClip music;

    private void Start()
    {
        AudioManager.Instance.PlayMusic(music);
    }
}