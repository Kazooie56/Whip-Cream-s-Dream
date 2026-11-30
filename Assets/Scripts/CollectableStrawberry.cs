using UnityEngine;
using UnityEngine.SceneManagement;

// When you touch a berry, delete it and add to counter
public class CollectableStrawberry : MonoBehaviour
{
    public int value = 1;
    private string id;
    public AudioClip strawberrySound;

    // Fixes an issue from MinigameReturnHandler, so all in level berries must be ticked true
    public bool rememberCollected = true;

    private void Start()
    {
        // fixes a bug from MinigameReturnHandler spawning them inside the player
        if (!rememberCollected)
            return;

        // Scene name + position makes a unique ID for this strawberry.
        id = SceneManager.GetActiveScene().name + transform.position;

        // Destroys all collected strawberries
        if (GameState.CollectedIds.Contains(id))
            Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameState.CollectedIds.Add(id);
            CollectableUI.Instance.AddCollectable(value);
            AudioManager.Instance.PlaySFX(strawberrySound);
            Destroy(gameObject);
        }
    }
}
