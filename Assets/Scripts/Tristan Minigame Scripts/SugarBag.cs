using UnityEngine;

// Put this on the sugar object.
// Create an empty child at the opening of the sugar container and assign it as 'spout'.
// Rotate that child so its green Y arrow points OUT of the opening.
public class SugarBag : MonoBehaviour
{
    [Header("References")]
    public Transform spout;
    public GameObject sugarPrefab;

    [Header("Pouring")]
    public int maxSugar = 100;
    public float sugarPerSecond = 20f;
    public float spawnSpeed = 1f;    // small push out of the spout

    public float pourThreshold = -0.3f;  // down is -1, 0 is horizontal, changing this makes it easier/harder to pour sugar
    private int remaining;
    private float spawnTimer;

    private void Awake()
    {
        remaining = maxSugar;
    }

    private void Update()
    {
        // if out of suger, or it's not tilted enough, stop
        if (remaining <= 0 || spout.up.y >= pourThreshold)
            return;

        spawnTimer += Time.deltaTime;

        // if it's been longer than 0.05 seconds, reset timer and make a sugar
        if (spawnTimer >= 1f / sugarPerSecond)
        {
            spawnTimer = 0f;
            SpawnSugar();
        }
    }

    private void SpawnSugar()
    {
        // Creating the sugar
        GameObject grain = Instantiate(sugarPrefab, spout.position, Quaternion.identity);

        // apply the force as it leaves the bag
        Rigidbody2D rb = grain.GetComponent<Rigidbody2D>();
        rb.linearVelocity = spout.up * spawnSpeed;

        // subtract one from bag
        remaining--;
    }
}