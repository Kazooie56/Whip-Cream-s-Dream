using System.Collections;
using UnityEngine;

// Persists through scenes and deletes duplicates like ScreenFader does
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    public AudioClip buttonClickSound;
    public AudioClip paperSlide;

    private void Awake()
    {
        // only keep one, even if you return to a scene that contains another copy
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);


        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.Play();
    }

    public void PlayMusic(AudioClip clip)
    {
        // don't if the same music is playing
        if (musicSource.clip == clip && musicSource.isPlaying)
        {
            return;
        }

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        sfxSource.PlayOneShot(clip);
    }

    public void PlayButtonClick()
    {
        PlaySFX(buttonClickSound);
    }

    public void PlayPaperSlide()
    {
        PlaySFX(paperSlide);
    }

    public void StopSFX()
    {
        sfxSource.Stop();
    }
}
