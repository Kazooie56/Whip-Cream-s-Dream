using UnityEngine;

// Put this on the lose animation's sprite object (the one with the Animator).
// Animation Events on the lose clip call these two methods.
public class LoseAnimation : MonoBehaviour
{
    public AudioClip[] sounds;       // the sound effects, in order
    public GameObject losePanel;     // the "You lose" screen
    public AudioClip music;

    // Animation Event: pick this method, then type which sound in the Int box (0 = first clip, 1 = second...)
    public void PlaySound(int index)
    {
        if (index < 0 || index >= sounds.Length)
            return;

        AudioManager.Instance.PlaySFX(sounds[index]);
    }

    // Animation Event on the last frame of the clip
    public void ShowLosePanel()
    {
        losePanel.SetActive(true);
        AudioManager.Instance.PlayMusic(music);
    }
}