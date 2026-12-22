
using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public abstract partial class Actor : MonoBehaviour
{
    [Value(typeof(Who), Strict = true)] public string actorID; // only NPC's use id's right now but im too lazy to move to npc code

    static readonly Dictionary<string, Actor> all = new();
    public static Actor Find(string id) => all.GetValueOrDefault(id);
    public virtual void CancelAll() { }

    // Everybody subscribes to OnFactChanged and evalutes if they care about what changed before doing anything
    protected virtual void OnEnable()
    {
        if (!string.IsNullOrEmpty(actorID)) 
            all[actorID] = this;
        Game.World.FactChanged += OnFactChanged;
    }

    protected virtual void OnDisable()
    {
        if (!string.IsNullOrEmpty(actorID)) 
            all.Remove(actorID);
        Game.World.FactChanged -= OnFactChanged;
    }

    // Override when actor reacts to a fact like audio, anim, command, etc
    protected virtual void OnFactChanged(string factID, string value) { }
}
