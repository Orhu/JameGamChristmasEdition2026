using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[AutoStaticsCleanup]
[DefaultExecutionOrder(-100)] // oh my god i just learned about this, nice cheat
public partial class Game : MonoBehaviour
{
    public static WorldState World = new();
    public static LoopClock Clock = new();

    static bool loopEnded;

    private void Awake()
    {
        loopEnded = false;

        //TODO: Clear stuff
        World.Clear();
        Clock.Reset();

        //TODO: Start loop


        //TODO: Add & build beats/scenarios

    }

    public static void Fail() 
    {
        if (loopEnded)
            return;
        loopEnded = true;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public static void Win() 
    {
        if (loopEnded)
            return;
        loopEnded = true;
        
        //TODO: Do win thing
    }
}
