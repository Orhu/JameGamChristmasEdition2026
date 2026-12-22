using System.Collections.Generic;
using System;
using System.Linq;

public class WorldState
{
    #region Variables
    class FactDataEntry { public string Value; public float ChangedAt; } // Data container so we can record a value and when it changed
    readonly Dictionary<string, FactDataEntry> WorldFacts = new();                    // The List of all Facts: <FactID, DataEntry>

    // Events
    public event Action<string, string> FactChanged;                     // The Event called when a FAct Changes: <FactID (key), new (value)>

    // FOR DEBUG TESTS:
    public IEnumerable<KeyValuePair<string, string>> All => WorldFacts.Select(f => new KeyValuePair<string, string>(f.Key, f.Value.Value));
    #endregion


    #region Access Methods
    public string Get(string factID) => WorldFacts.TryGetValue(factID, out var fact) ? fact.Value : string.Empty;

    public void Set(string factID, string value)
    {
        if (Get(factID) == value)
            return;

        WorldFacts[factID] = new FactDataEntry { Value = value, ChangedAt = Game.Clock.Now };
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

    public float SecondsSinceChange(string factID) => WorldFacts.TryGetValue(factID, out var fact) ? Game.Clock.Now - fact.ChangedAt : float.MaxValue;

    public void Clear() => WorldFacts.Clear();
    #endregion


    #region Helpers
    public void InitLoopFacts()
    {
        Set(Facts.Phase, Phases.PreDinner);
        Set(Facts.PlayerRoom, Place.MainRoom);
        Set(Facts.PlayerHeld, Items.None);

        Set(Facts.OvenOn, false);
        Set(Facts.HamCooking, false);
        Set(Facts.HamBurned, false);
        Set(Facts.HamServed, false);
        Set(Facts.PhoneRinging, false);
        Set(Facts.PhoneRang, false);
        Set(Facts.PhoneInterrupted, false);
        Set(Facts.HostPhoneDone, false);

        Set(Facts.MusicLoud, false);
        Set(Facts.StereoOn, false);
        Set(Facts.NeighborCalledCops, false);
        Set(Facts.CopsArrived, false);

        Set(Facts.ToiletClogged, false);
        Set(Facts.TvOn, false);

        Set(Facts.MouseAlive, true); // TRUE
        Set(Facts.MouseTrapArmed, true); // TRUE
        Set(Facts.CatTrappedIn, Place.None);
        Set(Facts.HairdryerOn, false);
        Set(Facts.TreePluggedIn, false);
        Set(Facts.TreeLit, false);
    }
    #endregion
}
