using UnityEngine;

public class DeathZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        // FadeAndRun is almost identical to FadeAndLoad, except this will do TeleportPlayer instead
        SceneFader.Instance.FadeAndRun(() => TeleportPlayer(other));
    }

    void TeleportPlayer(Collider player)
    {
        CharacterController controller = player.GetComponent<CharacterController>();

        controller.enabled = false;   // a CharacterController fights you if you move it while it's enabled
        player.transform.position = Checkpoint.lastCheckpoint;
        controller.enabled = true;

        player.GetComponent<PlayerMovement>().StopMovement();   // stops the falling speed from carrying over
    }
}