using UnityEngine;

public class DroppedSound : MonoBehaviour
{
    public AudioClip offScreenSound;
    private bool hasPlayedOffScreenSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasPlayedOffScreenSound) return;
        if (!other.CompareTag("OffScreen")) return;

        hasPlayedOffScreenSound = true;

        if (offScreenSound != null)
        {
            AudioManager.Instance.PlaySFX(offScreenSound);
        }
    }
}
