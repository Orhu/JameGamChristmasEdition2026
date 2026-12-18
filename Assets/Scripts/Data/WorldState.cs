using UnityEngine;
using System.Collections.Generic;
using System;

public class WorldState
{
    class FactDataEntry { public string Value; public float ChangedAt; }
    readonly Dictionary<string, FactDataEntry> Facts; // FactID, Data

    public event Action<string, string> FactChanged; // FactID key, new value

    // Getters

    // Set (key, value) // make a new entry in the facts dictionary based on key. invoke FactChanged

    // Clear
}
