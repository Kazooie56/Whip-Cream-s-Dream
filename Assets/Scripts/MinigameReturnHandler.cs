using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Put this on an empty GameObject in Level1.
public class MinigameReturnHandler : MonoBehaviour
{
    [Header("Player")]
    public Transform player;
    public Behaviour[] disableWhileFrozen;

    [Header("Reward")]
    public bool okayCountsAsWin = false;   // tea minigame: should 'Okay' also earn strawberries?
    public GameObject strawberryPrefab;    // spawns on win
    public int strawberryCount = 10;       // how many
    public float spawnInterval = 0.2f;
    public float startDelay = 0.75f;       // lets the fade-in and position restore finish
    public float settleTime = 0.75f;        // wait after the last drop before unfreezing

    [Header("Reactions (optional)")]
    public UnityEvent onGood;
    public UnityEvent onOkay;
    public UnityEvent onBad;

    // Other Level1 scripts can read these after arrival (e.g. to change dialogue).
    public static string LastMinigameId { get; private set; } = "";
    public static MinigameOutcome LastOutcome { get; private set; } = MinigameOutcome.None;

    private void Start()
    {
        if (!MinigameResultData.HasPending)
            return;

        LastMinigameId = MinigameResultData.MinigameId;
        LastOutcome = MinigameResultData.Outcome;
        MinigameResultData.Clear();        // consume it so reloads don't repeat the reward

        StartCoroutine(ReturnSequence(LastOutcome));
    }

    private IEnumerator ReturnSequence(MinigameOutcome outcome)
    {
        switch (outcome)
        {
            case MinigameOutcome.Good: onGood.Invoke(); break;
            case MinigameOutcome.Okay: onOkay.Invoke(); break;
            case MinigameOutcome.Bad: onBad.Invoke(); break;
        }

        bool won = outcome == MinigameOutcome.Good
                || (okayCountsAsWin && outcome == MinigameOutcome.Okay);

        // Only the first win of each minigame pays out.
        if (!won || MinigameResultData.HasBeenRewarded(LastMinigameId))
            yield break;                   // no reward, no freeze

        // you win
        MinigameResultData.MarkRewarded(LastMinigameId);

        // freeze player and begin giving a reward
        SetFrozen(true);
        yield return new WaitForSeconds(startDelay);

        for (int i = 0; i < strawberryCount; i++)
        {
            Vector3 pos = player.position + Vector3.up * 0.5f;
            GameObject berry = Instantiate(strawberryPrefab, pos, Quaternion.identity);

            // Reward berries aren't part of the level, so they shouldn't be remembered by position.
            // This runs before the berry's Start(), so the flag is set in time.
            if (berry.TryGetComponent(out CollectableStrawberry collectable))
                collectable.rememberCollected = false;

            // TODO: add 1 strawberry to your inventory/counter here if you have one.
            yield return new WaitForSeconds(spawnInterval);
        }

        yield return new WaitForSeconds(settleTime);
        SetFrozen(false);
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