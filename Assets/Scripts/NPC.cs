using UnityEngine;

[RequireComponent(typeof(Collider))]
public class NPC : MonoBehaviour
{
    public string npcName = "NPC";                          // replace with name
    [TextArea] public string sentence = "Hello there!";     // replace with dialogue
    public string sceneToLoad;                              // replace with minigame
    public GameObject prompt;

    // disable prompt.
    private void Start()
    {
        SetPrompt(false);
    }

    // if a player enters their trigger, they become this NPC and 
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        DialogueUI.Instance.nearbyNPC = this;

        // Don't pop the prompt back up in the middle of a conversation.
        SetPrompt(!DialogueUI.Instance.IsTalking);
    }

    // disable prompt if the player leaves it
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (DialogueUI.Instance.nearbyNPC == this)
            DialogueUI.Instance.nearbyNPC = null;

        SetPrompt(false);
    }

    // This only makes the "Left Click to talk" image appear
    public void SetPrompt(bool visible)
    {
        if (prompt != null)
            prompt.SetActive(visible);
    }
}