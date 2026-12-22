using System;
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

    public static event Action<string> Failed;
    public static event Action Won;

    public static bool ReloadOnFail = true;
    static bool loopEnded;

    private void Awake()
    {
        Beats = GetComponent<BeatManager>();
        // Also takes care of initing the facts
        ResetLoop();

        //TODO: Add & build beats/scenarios
        Beats.Add(HamScenario.BuidScenario());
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
