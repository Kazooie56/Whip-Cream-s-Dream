using UnityEngine;

// NEEDS TO BE ON THE RIGIDBODY
public class GrabSound : MonoBehaviour
{
    public AudioClip[] grabSounds;        // Add whatever noises you want
    public float minInterval = 1f;
    public float maxInterval = 4f;

    private bool isHeld;
    private float nextSoundTime;

    // Called by ObjectGrabber when this object is picked up
    public void OnGrabbed()
    {
        isHeld = true;
        ScheduleNextSound();
    }

    // Called by ObjectGrabber when this object is let go
    public void OnReleased()
    {
        isHeld = false;
    }

    private void Update()
    {
        if (!isHeld) return;

        if (Time.time >= nextSoundTime)
        {
            PlayRandomSound();
            ScheduleNextSound();
        }
    }

    private void PlayRandomSound()
    {
        if (grabSounds == null || grabSounds.Length == 0) return;

        AudioClip clip = grabSounds[Random.Range(0, grabSounds.Length)];
        if (clip != null)
            AudioManager.Instance.PlaySFX(clip);
    }

    private void ScheduleNextSound()
    {
        nextSoundTime = Time.time + Random.Range(minInterval, maxInterval);
    }
}