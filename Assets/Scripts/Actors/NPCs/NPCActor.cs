using NUnit.Framework;
using System;
using UnityEngine;
using UnityEngine.Splines;



public class NPCActor : Actor, IMoveable
{
    [SerializeField] Spline navPath; // do we want this to be an array/list, will they need to know multiple spline paths to rooms?
    string destination; 
    Action pendingDone;

    //TODO: Set their room Fact on awake? (ActorID+.Room) that gets generated peractor

    private void Update()
    {
        if (pendingDone != null && Arrived())
        {
            Game.World.Set(Facts.Room(actorID), destination); // Post a fact about the room change
            var done = pendingDone;
            pendingDone = null;
            done?.Invoke();
        }
    }


    public void MoveTo(string room, Action onDone)
    {
        //TODO: Figure out how we wanna do this using the spline
        destination = room;
        pendingDone = onDone;
        // Arrived();
    }

    bool Arrived()
    {
        //TODO
        return true;
    }

    public override void CancelAll()
    {
        //TODO: stop them from following
        var done = pendingDone;
        pendingDone = null;
        done?.Invoke();
    }


}
