using System.Collections;
using UnityEngine;

public class TristanMeme : MonoBehaviour
{
    [Header("Spawning")]
    public GameObject prefab;           // baby tristans
    public AudioClip evilBabyMusic;     // song that plays

    [Header("Timing")]
    public float startDelay = 5f;         // how long it will wait before it starts
    public float minInterval = 0.1f;      // shortest interval of baby
    public float maxInterval = 0.3f;      // longest interval of baby

    private void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    // infinitely spawn babies
    private IEnumerator SpawnLoop()
    {
        // wait until start delay is over, then play evilBabyMusic
        yield return new WaitForSeconds(startDelay);
        AudioManager.Instance.PlayMusic(evilBabyMusic);
        
        // spawn babies
        while (true)
        {
            Spawn();
            yield return new WaitForSeconds(Random.Range(minInterval, maxInterval));
        }
    }

    private void Spawn()
    {
        if (prefab == null) return;

        Instantiate(prefab, transform.position, Quaternion.identity);
    }
}