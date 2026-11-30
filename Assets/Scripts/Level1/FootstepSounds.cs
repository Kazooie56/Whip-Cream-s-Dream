using UnityEngine;

public class FootstepSounds : MonoBehaviour
{
    public AudioClip footstep1;
    public AudioClip footstep2;

    public void PlayFootstep1()
    {
        AudioManager.Instance.PlaySFX(footstep1);
    }

    public void PlayFootstep2()
    {
        AudioManager.Instance.PlaySFX(footstep2);
    }
}