using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable] public struct FactValue { [FactKey] public string key; public string value; } // just to be helpful

public class InteractablePropActor : MonoBehaviour, IInteractable
{
    [SerializeField] string prompt = "Press 'E' To Use"; // default
    public string Prompt => prompt;

    [Header("Fact prerequisites")]
    [SerializeField] List<FactValue> onlyWhen;     // ALL must be true to interact
    [Header("Modify fact when used")]
    [SerializeField] List<FactValue> thenSet;      // all of these get set on interact


    //TODO: may want to display highlight or osmething if they can interact
    public bool CanInteract() => onlyWhen.All(fact => Game.World.Is(fact.key, fact.value));


    public void Interact()
    { 
        foreach (var f in thenSet) Game.World.Set(f.key, f.value);

        Debug.Log($"{this.name} was interacted with");
        //TODO: Other visual effects
    }
}
