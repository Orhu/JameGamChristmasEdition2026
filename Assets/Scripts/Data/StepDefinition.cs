using System;
using UnityEngine;

// Different kinds of actions a beat can do / steps to be taken in a beat. Content of a beat
// Some of these are time dependent so there's also a status to indicate if its done or not
public abstract class StepDefinition
{
    public virtual void Begin() { }
    public abstract bool IsDone { get; }
    public virtual void Cancel() { }
}

class InstantStep : StepDefinition
{
    readonly Action action;
    public InstantStep(Action _action) { this.action = _action; }
    public override void Begin() => action();
    public override bool IsDone  => true;
}

class WaitStep : StepDefinition
{
    readonly float s;
    float t0;
    public WaitStep(float s) { this.s = s; }
    public override void Begin() => t0 = Game.Clock.Now;
    public override bool IsDone  => Game.Clock.Now - t0 >= s;
}

class ActorDo : StepDefinition
{
    readonly string actorID;
    bool done;
    //TODO: More implementation needed since Actors are not set up
    public override void Begin()
    {
        //TODO
    }
    
    
    public override bool IsDone => IsDone;
}


// Factory to make specific kinds of steps based on the base methods
public static class Step
{
    public static StepDefinition SetFact(string factID, string val) => new InstantStep(() => Game.World.Set(factID, val));
    public static StepDefinition SetFact(string factID, bool val)   => new InstantStep(() => Game.World.Set(factID, val)); // bool override again

    public static StepDefinition Wait(float s) => new WaitStep(s);

    //TODO:
    // Step Do() // For actors
    // Step Fail()
    // Step Win()
}
