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

class MoveStep : StepDefinition   // walk an NPC to a room: the link between a beat (just data) and an NPC (a GameObject)
{
    readonly string id, room; 
    IMoveable npc; 
    bool done;
    public MoveStep(string id, string room) { this.id = id; this.room = room; }
    public override void Begin()
    {
        npc = Actor.Find(id) as IMoveable;
        if (npc == null)
        {   
            Debug.LogWarning($"[Beat] no NPC '{id}' to move to {room}; skipping"); // for right now as im testing scenarios
            done = true; 
            return;
        }
        npc.MoveTo(room, () => done = true);
    }
    public override bool IsDone => done;
    public override void Cancel() => npc?.CancelAll();
}


// Factory to make specific kinds of steps based on the base methods
public static class Step
{
    public static StepDefinition SetFact(string factID, string val) => new InstantStep(() => Game.World.Set(factID, val));
    public static StepDefinition SetFact(string factID, bool val)   => new InstantStep(() => Game.World.Set(factID, val)); // bool override again
    public static StepDefinition MoveTo(string npcId, string room)  => new MoveStep(npcId, room);
    public static StepDefinition Wait(float s) => new WaitStep(s);

    public static StepDefinition Fail(string reason) => new InstantStep(() => Game.Fail(reason));
    public static StepDefinition Win()               => new InstantStep(Game.Win);
}
