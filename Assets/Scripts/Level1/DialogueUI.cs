using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

// One copy of this per Level, on an object under your Canvas.
// Handles the click, the dialogue box, and the Yes / No choice for whichever NPC is nearby.
public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance;

    [Header("Input")]
    public InputActionReference clickAction;        // Left Mouse Button
    //public InputActionReference jumpAction;         // Space

    [Header("Dialogue Box")]
    public GameObject dialoguePanel;
    public TMP_Text nameText;
    public TMP_Text sentenceText;

    [Header("Choice Panel")]
    public GameObject choicePanel;
    public Button yesButton;
    public Button noButton;

    [Header("Player")]
    public PlayerMovement playerMovement;

    public NPC nearbyNPC;
    public bool canTalk = true;
    
    private enum State 
    { 
        Idle, 
        Dialogue, 
        Choice,
        Result
    }

    private State state = State.Idle;
    private NPC currentNPC;

    public bool IsTalking => state != State.Idle;

    private void Awake()
    {
        Instance = this;

        dialoguePanel.SetActive(false);
        choicePanel.SetActive(false);
    }

    private void OnEnable()
    {
        clickAction.action.Enable();
        //jumpAction.action.Enable();
    }

    private void OnDisable()
    {
        clickAction.action.Disable();
        //jumpAction.action.Disable();
    }

    private void Update()
    {
        // The prompt only shows when the player is next to an NPC, allowed to talk, and not mid-conversation.
        if (nearbyNPC != null)
            nearbyNPC.SetPrompt(canTalk && state == State.Idle);

        // makes it so you can't talk to someone by pressing resume after pausing.
        if (Time.timeScale == 0f)
            return;

        // no dupe presses
        if (!clickAction.action.WasPressedThisFrame())
            return;

        // Only this script reads the click, and the switch runs once per frame,
        // so the click that opens the dialogue can't also advance it.
        switch (state)
        {
            case State.Idle:
                if (canTalk && nearbyNPC != null)
                    StartConversation(nearbyNPC);
                break;

            case State.Dialogue:
                ShowChoices();
                break;
            case State.Result:
                EndConversation();
                break;
        }
    }

    private void StartConversation(NPC npc)
    {
        state = State.Dialogue;
        OpenDialogue(npc, npc.sentence);
    }

    // Called by MinigameReturnHandler after coming back from a minigame.
    public void ShowResult(string minigameId, MinigameOutcome outcome)
    {
        Debug.Log("ShowResult called");        // first line inside ShowResult

        // find the NPC whose minigame this was
        NPC npc = null;
        foreach (NPC n in FindObjectsByType<NPC>(FindObjectsSortMode.None))
        {
            if (n.minigameId == minigameId)
                npc = n;
        }

        if (npc == null)
            return;

        // pick the line that matches how it went
        string text = "";
        if (outcome == MinigameOutcome.Good)
            text = npc.goodResult;
        else if (outcome == MinigameOutcome.Okay)
            text = npc.okayResult;
        else if (outcome == MinigameOutcome.Bad)
            text = npc.badResult;
        else if (outcome == MinigameOutcome.Terrible)
            text = npc.terribleResult;

        // nothing written for this result, so skip it
        if (text == "")
            return;

        state = State.Result;
        OpenDialogue(npc, text);
    }

    // Shared by the normal conversation and the after-minigame one.
    private void OpenDialogue(NPC npc, string text)
    {
        currentNPC = npc;

        npc.SetPrompt(false);

        nameText.text = npc.npcName;
        sentenceText.text = text;
        dialoguePanel.SetActive(true);
        AudioManager.Instance.PlayPaperSlide();

        if (playerMovement != null)
        {
            playerMovement.StopMovement();
            playerMovement.enabled = false;
        }
    }

    // This is the ConfirmationMenu enabler
    private void ShowChoices()
    {
        state = State.Choice;

        dialoguePanel.SetActive(false);

        yesButton.interactable = true;
        noButton.interactable = true;
        choicePanel.SetActive(true);
    }

    public void OnYes()
    {
        // Stops a double click from loading the scene twice.
        yesButton.interactable = false;
        noButton.interactable = false;

        // save the player's position since we're right about to move to a different scene
        if (playerMovement != null)
            GameState.SavePlayer(playerMovement.transform);

        SceneFader.Instance.LoadScene(currentNPC.sceneToLoad);
    }

    public void OnNo()
    {
        EndConversation();
    }

    private void EndConversation()
    {
        Debug.Log("EndConversation called");   // first line inside EndConversation

        state = State.Idle;

        dialoguePanel.SetActive(false);
        choicePanel.SetActive(false);

        if (playerMovement != null)
            playerMovement.enabled = true;

        // If the player is still standing in the NPC's box, bring the prompt back.
        if (currentNPC != null && nearbyNPC == currentNPC)
            currentNPC.SetPrompt(true);

        currentNPC = null;
    }
}

