using UnityEngine;

// Put this on the sugar object.
// Create an empty child at the opening of the sugar container and assign it as 'spout'.
// Rotate that child so its green Y arrow points OUT of the opening.
public class SugarBag : MonoBehaviour
{
    [Header("References")]
    public Transform spout;
    public GameObject sugarPrefab;   // small circle with Rigidbody2D, CircleCollider2D, TastyItem (isSugar ticked)

    [Header("Pouring")]
    public int maxSugar = 100;
    public float sugarPerSecond = 20f;

    [Tooltip("0 = pours once spout points sideways, 1 = only when pointing straight down.")]
    [Range(0f, 1f)] public float pourThreshold = 0.3f;

    public float spawnSpeed = 1f;    // small push out of the spout
    public float particleLifetime = 15f; // cleans up sugar that misses the cup

    private int remaining;
    private float spawnTimer;

    private void Awake()
    {
        remaining = maxSugar;
    }

    private void Update()
    {
        if (remaining <= 0)
            return;

        // How much the spout points downward: 1 = straight down, 0 = sideways, -1 = up.
        float downness = Vector2.Dot(spout.up, Vector2.down);

        if (downness < pourThreshold)
        {
            spawnTimer = 0f;
            return;
        }

        spawnTimer += Time.deltaTime;
        float interval = 1f / sugarPerSecond;

        while (spawnTimer >= interval && remaining > 0)
        {
            spawnTimer -= interval;
            SpawnSugar();
        }
    }

    private void SpawnSugar()
    {
        Vector2 jitter = Random.insideUnitCircle * 0.05f;
        GameObject grain = Instantiate(sugarPrefab, (Vector2)spout.position + jitter, Quaternion.identity);

        Rigidbody2D rb = grain.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = spout.up * spawnSpeed; // use rb.velocity on Unity 2022 or older

        Destroy(grain, particleLifetime);
        remaining--;
    }
}