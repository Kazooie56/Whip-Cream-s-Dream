using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Put this on an empty GameObject in Level1.
public class MinigameReturnHandler : MonoBehaviour
{
    [Header("Player")]
    public Transform player;                // for where to drop the berries
    public Behaviour[] disableWhileFrozen;

    [Header("Reward")]
    public GameObject strawberryPrefab;    // spawns on win
    public int strawberryCount = 10;       // how many
    public float spawnInterval = 0.2f;
    public float startDelay = 0.75f;       // lets the fade-in and position restore finish
    public float settleTime = 0.75f;        // wait after the last drop before unfreezing

    [Header("Reactions")]
    public UnityEvent onGood;
    public UnityEvent onOkay;
    public UnityEvent onBad;
    public UnityEvent onTerrible;

    // Other Level1 scripts can read these after arrival (e.g. to change dialogue).
    public static string LastMinigameId = "";
    public static MinigameOutcome LastOutcome = MinigameOutcome.None;

    private void Start()
    {
        // returns true after coming from a minigame
        if (!MinigameResultData.HasPending())
            return;

        LastMinigameId = MinigameResultData.MinigameId;
        LastOutcome = MinigameResultData.Outcome;
        MinigameResultData.Clear();

        StartCoroutine(ReturnThenTalk(LastOutcome));
    }

    private IEnumerator ReturnSequence(MinigameOutcome outcome)
    {
        switch (outcome)
        {
            case MinigameOutcome.Good: onGood.Invoke(); break;
            case MinigameOutcome.Okay: onOkay.Invoke(); break;
            case MinigameOutcome.Bad: onBad.Invoke(); break;
            case MinigameOutcome.Terrible: onTerrible.Invoke(); break;
        }

        bool won = outcome == MinigameOutcome.Good || outcome == MinigameOutcome.Okay;

        // Only the first win of each minigame pays out.
        if (!won || GameState.HasBeenRewarded(LastMinigameId))
            yield break;                   // no reward, no freeze

        // you win
        GameState.MarkRewarded(LastMinigameId);

        // freeze player and begin giving a reward
        SetFrozen(true);
        yield return new WaitForSeconds(startDelay);

        for (int i = 0; i < strawberryCount; i++)
        {
            Vector3 pos = player.position + Vector3.up * 0.5f;
            GameObject berry = Instantiate(strawberryPrefab, pos, Quaternion.identity);

            if (berry.TryGetComponent(out CollectableStrawberry collectable))
            {
                collectable.rememberCollected = false;
                collectable.Collect();
            }

            // TODO: add 1 strawberry to your inventory/counter here if you have one.
            yield return new WaitForSeconds(spawnInterval);
        }

        yield return new WaitForSeconds(settleTime);
        SetFrozen(false);
    }

    private IEnumerator ReturnThenTalk(MinigameOutcome outcome)
    {
        DialogueUI.Instance.canTalk = false;

        // Wait for the fade-in to finish.
        yield return new WaitForSeconds(startDelay);

        // Show the NPC's response first.
        DialogueUI.Instance.ShowResult(LastMinigameId, outcome);

        // Wait until the result dialogue has finished.
        while (DialogueUI.Instance.IsTalking)
        {
            yield return null;
        }

        // Now give the reward, if there is one.
        yield return ReturnSequence(outcome);

        DialogueUI.Instance.canTalk = true;
    }

    private void SetFrozen(bool frozen)
    {
        foreach (Behaviour b in disableWhileFrozen)
            if (b != null) b.enabled = !frozen;

        // Block NPC conversations while the reward is being given out.
        if (DialogueUI.Instance != null)
            DialogueUI.Instance.canTalk = !frozen;

        // 3D player: zero out PlayerMovement's stored speed so they don't slide when unfrozen.
        if (frozen && player.TryGetComponent(out PlayerMovement movement))
            movement.StopMovement();
    }
}