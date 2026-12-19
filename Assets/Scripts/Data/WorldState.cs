using System.Collections.Generic;
using System;

public class WorldState
{
    #region Variables
    class FactDataEntry { public string Value; public float ChangedAt; } // Data container so we can record a value and when it changed
    readonly Dictionary<string, FactDataEntry> Facts;                    // The List of all Facts: <FactID, DataEntry>

    // Events
    public event Action<string, string> FactChanged;                     // The Event called when a FAct Changes: <FactID (key), new (value)>
    #endregion


    #region Access Methods
    public string Get(string factID) => Facts.TryGetValue(factID, out var fact) ? fact.Value : string.Empty;

    public void Set(string factID, string value)
    {
        if (Get(factID) == value)
            return;

        Facts[factID] = new FactDataEntry { Value = value, ChangedAt = Game.Clock.Now };
        FactChanged?.Invoke(factID, value);
    }

    // Boolean override helper for funsies
    public void Set(string factID, bool value) => Set(factID, value ? "true" : "false");
    #endregion


    #region Public Methods
    // Equality check with one rule: a fact nobody has set yet counts as "false",
    public bool Is(string factID, string value) => Get(factID) == value || (value == "false" && Get(factID) == "");

    // Lazy conditional check so I can read better :P
    public bool IsTrue(string factID) => Get(factID) == "true";

    public float SecondsSinceChange(string factID) => Facts.TryGetValue(factID, out var fact) ? Game.Clock.Now - fact.ChangedAt : float.MaxValue;

    public void Clear() => Facts.Clear();
    #endregion
}
