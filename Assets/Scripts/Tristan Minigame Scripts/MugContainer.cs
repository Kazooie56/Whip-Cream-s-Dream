using UnityEngine;

// Exists inside the cup as a sole Box Collider 2D trigger
// to delete objects inside it and add their score
public class CupTrigger : MonoBehaviour
{
    public AudioClip AddedSugar;
    public AudioClip AddedItem;


    private void OnTriggerEnter2D(Collider2D other)
    {
        // grabs objects with rigidbodies, ignores if there are none.
        Rigidbody2D body = other.attachedRigidbody;
        if (body == null)
            return;

        // grab the objects with the script TastyItem attached to it
        TastyItem item = body.GetComponent<TastyItem>();
        if (item == null || item.consumed)
            return;

        item.consumed = true;

        if (item.isSugar)
        {
            TastinessManager.Instance.AddSugar();
            AudioManager.Instance.PlaySFX(AddedSugar);
        }

        else
        {
            TastinessManager.Instance.AddScore(item.value);
            AudioManager.Instance.PlaySFX(AddedItem);
        }

        Destroy(item.gameObject);
    }
}