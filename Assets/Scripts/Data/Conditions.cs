using System;
using System.Linq;

// A "yes/no" question or defined prerequisite. Everytime a beat is checked it will ask its question to see if its been answered and can run.

public static class Conditions
{
    // basic "is this = that" comparison
    public static Func<bool> FactIs(string factID, string val)      => () => Game.World.Is(factID, val);
    public static Func<bool> FactIs(string factID, bool val = true) => () => Game.World.Is(factID, val ? "true" : "false"); // bool override alternative

    // The fact has held this value for at least "t" seconds
    public static Func<bool> FactHeldFor(string factID, string val, float t) => () => Game.World.Is(factID, val) && Game.World.SecondsSinceChange(factID) >= t;
    public static Func<bool> FactHeldFor(string factID, bool val, float t) => () => Game.World.Is(factID, val ? "true" : "false") && Game.World.SecondsSinceChange(factID) >= t;

    // "t" amount of time has passed in the game
    public static Func<bool> ElapsedTime(float t) => () => Game.Clock.Now >= t;

    // The current phase is = 
    public static Func<bool> Phase(string phase) => FactIs(Facts.Phase, phase);

    // Any of these conditions were met (basically an "OR" operation)
    public static Func<bool> Any(params Func<bool>[] c) => () => c.Any(x => x());

    // This condition is NOT met (inverse)
    public static Func<bool> Not(Func<bool> c) => () => !c();
}
