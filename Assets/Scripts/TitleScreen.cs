using UnityEngine;
using System.Collections;

// This just makes the title screen invisible and uninteractable until the unraveling
// Animation is over.
public class TitleScreen : MonoBehaviour
{
    public CanvasGroup buttonsGroup;
    public AudioClip titleMusic;
    public AudioClip crinkleSound;

    void Awake()
    {
        // Set the buttons as invisible so they don't block the screen
        buttonsGroup.alpha = 0f;
        buttonsGroup.interactable = false;
    }

    public void PlayCrinkle()
    {
        AudioManager.Instance.PlaySFX(crinkleSound);
    }

    // called by an Animation Event at the end of the Unravel clip
    public void OnUnravelFinished()
    {
        buttonsGroup.alpha = 1f;
        buttonsGroup.interactable = true;
        AudioManager.Instance.StopSFX();
        AudioManager.Instance.PlayMusic(titleMusic);
    }
}