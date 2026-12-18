using UnityEngine;

public class Game : MonoBehaviour
{
    public static WorldState World = new();

    private void Awake()
    {
        // Clear stuff
        // Start loop
        // Add & build beats/scenarios
    }

    public static void Fail() {}

    public static void Win() { }
}
