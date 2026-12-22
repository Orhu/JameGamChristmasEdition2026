using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[AutoStaticsCleanup]
[DefaultExecutionOrder(-100)] // oh my god i just learned about this, nice cheat
public partial class Game : MonoBehaviour
{
    public static WorldState World = new();
    public static LoopClock Clock = new();
    public static BeatManager Beats;
    public static PlayerInventory Inventory;
    List<Scenario> Scenarios;

    public static event Action<string> Failed;
    public static event Action Won;

    public static bool ReloadOnFail = true;
    static bool loopEnded;

    private void Awake()
    {
        Beats = GetComponent<BeatManager>();
        Inventory = FindAnyObjectByType<PlayerInventory>();
        Scenarios = new List<Scenario>(GetComponentsInChildren<Scenario>());

        // Also takes care of initing the facts
        ResetLoop();

        foreach (var scenario in Scenarios)
            if (scenario != null && scenario.isEnabled)
                Beats.Add(scenario.BuildScenario());
    }

    private void OnEnable()
    {
        Failed += ReloadScene;
    }

    private void OnDisable()
    {
        Failed -= ReloadScene;
    }

    static void ReloadScene(string reason)
    {
        if(ReloadOnFail)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public static void ResetLoop()
    {
        loopEnded = false;
        World.Clear();
        Clock.Reset();
        Inventory.ClearInventory();

        World.InitLoopFacts();
    }

    public static void Fail(string reason) 
    {
        if (loopEnded)
            return;
        loopEnded = true;

        Failed?.Invoke(reason);
    }

    public static void Win() 
    {
        if (loopEnded)
            return;
        loopEnded = true;
        
        Won?.Invoke();
    }
}
