using NUnit.Framework.Internal;
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Splines;

public class NPCActor : Actor
{
    [SerializeField] Spline navPath; // do we want this to be an array/list, will they need to know multiple spline paths to rooms?
    string destination; 
    Action pendingDone;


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


    public void MoveTo(string room, Action done)
    {
        //TODO: Figure out how we wanna do this using the spline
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
