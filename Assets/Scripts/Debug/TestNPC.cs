using System;
using UnityEngine;

public class TestNPC : Actor, IMoveable
{
    [SerializeField] float travelSeconds = 2f;
    string dest; 
    Action pendingDone; 
    float arriveAt;

    public void MoveTo(string room, Action onDone)
    {
        dest = room; pendingDone = onDone; arriveAt = Game.Clock.Now + travelSeconds;
        Debug.Log($"[{actorID}] walking to {room}");
    }
    void Update() => Tick();
    public void Tick()                                   // tests call this by hand
    {
        if (pendingDone == null || Game.Clock.Now < arriveAt) return;
        Game.World.Set(Facts.Room(actorID), dest);       // same as the real NPC: room fact set on arrival
        var d = pendingDone; pendingDone = null; d();
    }
    public override void CancelAll() { var d = pendingDone; pendingDone = null; d?.Invoke(); }
}
