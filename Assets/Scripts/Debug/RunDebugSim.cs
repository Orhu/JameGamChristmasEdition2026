using System;
using System.Collections.Generic;
using UnityEngine;

public class RunDebugSim
{
    static BeatManager manager;
    static readonly List<TestNPC> npcs = new();
    static readonly List<GameObject> spawned = new();
    public static string FailReason;
    public static bool Won;

    public static T Start<T>(params string[] npcIds) where T : Scenario
    {
        var go = new GameObject(typeof(T).Name);
        var scenario = go.AddComponent<T>();   
        Start(scenario.BuildScenario(), npcIds);
        spawned.Add(go);
        return scenario;
    }

    static void OnFailed(string reason) => FailReason = reason;
    static void OnWon() => Won = true;

    public static void Start(IEnumerable<Beat> beats, params string[] npcIds)
    {
        Cleanup();
        Game.ResetLoop();
        Game.Failed += OnFailed;
        Game.Won += OnWon;
        FailReason = null; Won = false;

        var go = new GameObject("DebugSim");
        spawned.Add(go);
        manager = go.AddComponent<BeatManager>();
        manager.Add(beats);

        foreach (var id in npcIds)
        {
            var npcObject = new GameObject(id);
            npcObject.SetActive(false); // inactive, so actorID is set before OnEnable registers it
            var npc = npcObject.AddComponent<TestNPC>();
            npc.actorID = id;
            npcObject.SetActive(true);
            npcs.Add(npc); spawned.Add(npcObject);
        }
    }

    public static void Step(float dt = 0.1f)
    {
        foreach (var npc in npcs) npc.Tick();
        manager.DebugTick(dt); // ticks the clock, then evaluates the beats
    }

    public static void Run(float seconds) { for (float t = 0; t < seconds; t += 0.1f) Step(); }

    public static bool RunUntil(Func<bool> done, float maxSeconds = 300)
    {
        for (float t = 0; t < maxSeconds; t += 0.1f) { if (done()) return true; Step(); }
        return false;
    }

    public static void Cleanup()
    {
        Game.Failed -= OnFailed;
        Game.Won -= OnWon;
        foreach (var go in spawned) if (go != null) UnityEngine.Object.DestroyImmediate(go);
        spawned.Clear(); npcs.Clear(); manager = null;
    }
}
