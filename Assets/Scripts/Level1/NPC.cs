using UnityEngine;

[RequireComponent(typeof(Collider))]
public class NPC : MonoBehaviour
{
    public string npcName = "NPC";                          // replace with name
    [TextArea] public string sentence = "Hello there!";     // replace with dialogue
    public string sceneToLoad;                              // replace with minigame
    public GameObject prompt;                               // just the text over their head saying talk with e

    [Header("After the minigame")]
    public string minigameId = "";                          // must match the Minigame Id in that minigame's scene
    [TextArea] public string goodResult = "";               // leave empty to skip the dialogue for that result
    [TextArea] public string okayResult = "";
    [TextArea] public string badResult = "";
    [TextArea(3, 15)] public string terribleResult = "";

    // disable prompt.
    private void Start()
    {
        SetPrompt(false);
    }

    // if a player enters their trigger, they become this NPC
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        DialogueUI.Instance.nearbyNPC = this;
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

    //This only makes the "Left Click to talk" image appear
    public void SetPrompt(bool visible)
    {
        if (prompt != null)
            prompt.SetActive(visible);
    }
}