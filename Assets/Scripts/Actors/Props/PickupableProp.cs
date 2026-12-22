using NUnit.Framework;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class PickupableProp : MonoBehaviour, IInteractable
{
    [SerializeField, Value(typeof(Items), Strict = true)] string itemId;
    [SerializeField] string prompt = "Pick up";
    public string Prompt => prompt;

    // Every holdable in the scene by id. They stay registered while hidden so the one being put down can be found again.
    static readonly Dictionary<string, PickupableProp> all = new();

    void Awake() => all[itemId] = this;
    public bool CanInteract() => true;

    void OnDestroy() 
    { 
        if (all.TryGetValue(itemId, out var p) && p == this) 
            all.Remove(itemId); 
    }

    public void Interact()
    {
        string held = Game.World.Get(Facts.PlayerHeld);

        // Put the old item down in this item's spot
        if (held != Items.None && all.TryGetValue(held, out var old))
        {
            old.transform.SetPositionAndRotation(transform.position, transform.rotation);
            old.gameObject.SetActive(true);
        }

        gameObject.SetActive(false); 
        Game.World.Set(Facts.PlayerHeld, itemId);
    }
}
