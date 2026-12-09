using UnityEngine;
using System;

// When you touch a berry, delete it and add to counter
public class CollectableStrawberry : MonoBehaviour
{
    // SerializeField doesn't just mean "show in inspector" it also means the value inside is saved into the scene. AKA, even after we leave.
    // The inspector is literally just a window that displays serialized fields. 
    // id should never be changed, so private
    [SerializeField, HideInInspector] private string id;

    public int value = 1;
    public AudioClip strawberrySound;

    // Fixes an issue from MinigameReturnHandler, so all in level berries must be ticked true
    public bool rememberCollected = true;
    private bool collected;

    private void Awake()
    {
        // Delete collected strawberries
        if (GameState.CollectedIds.Contains(id))
            Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            Collect();
    }

    public void Collect()
    {
        if (collected) return;          // guard against double triggers
        collected = true;

        GameState.CollectedIds.Add(id);

        CollectableUI.Instance.AddCollectable(value);
        AudioManager.Instance.PlaySFX(strawberrySound);
        Destroy(gameObject);
    }

#if UNITY_EDITOR
    // OnValidate runs in the editor only, basically when any change happens
    private void OnValidate()
    {
        // Checks if you are the strawberry prefab itself
        if (UnityEditor.PrefabUtility.IsPartOfPrefabAsset(this)) return;

        // if that berry has no id, it's brand new to the scene, or you duplicated it, accidentally copying its ID too
        if (string.IsNullOrEmpty(id) || IsDuplicate())
        {
            //GUID is a randomly generated 128-bit number. ToString turns it to text
            id = Guid.NewGuid().ToString();
            // Tells Unity this value changed through code, so treat it as something that needs to be saved like a file change
            UnityEditor.EditorUtility.SetDirty(this);
        }
    }

    private bool IsDuplicate()
    {
        // grabs every single CollectableStrawberry in the scene. No sorting needed
        foreach (var other in FindObjectsByType<CollectableStrawberry>(FindObjectsSortMode.None))
        {
            // if a different berry has the same id, then it's a duplicate,
            // other.id == id prevents it from checking itself
            if (other != this && other.id == id)
                return true;
        }
        return false;
    }
#endif
}
