using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DebugOverlay : MonoBehaviour
{
    [SerializeField] BeatManager manager;
    [SerializeField] GameObject[] props;          // oven, phone, stepstool... drag them in
    Vector2 scroll; string result = "";
    [SerializeField, FactKey] List<string> watchedFacts;
    [SerializeField] bool showAllFacts;

    void OnEnable() { Game.ReloadOnFail = false; Game.Failed += OnFailed; Game.Won += OnWon; }
    void OnDisable() { Game.Failed -= OnFailed; Game.Won -= OnWon; }
    void OnFailed(string r) { result = "FAILED: " + r; Debug.Log(result); }
    void OnWon() { result = "WON"; Debug.Log(result); }


    void OnGUI()
    {
        GUI.contentColor = Color.black;
        GUILayout.BeginArea(new Rect(10, 10, 440, Screen.height - 20));
        GUILayout.Label($"t = {Game.Clock.Now:F1}s   phase = {Game.World.Get(Facts.Phase)}   {result}");

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("x1")) 
            Time.timeScale = 1;
        if (GUILayout.Button("x5")) 
            Time.timeScale = 5;
        if (GUILayout.Button("x20")) 
            Time.timeScale = 20;
        if (GUILayout.Button("Restart loop")) 
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        GUILayout.EndHorizontal();

        foreach (var prop in props)
        {
            IInteractable interact;
            if (prop.TryGetComponent(out IInteractable interactable))
            { 
                interact = prop.GetComponent<IInteractable>();

                GUI.enabled = interact.CanInteract();
                if (GUILayout.Button($"{prop.name}: {interact.Prompt}"))
                    interact.Interact();
            }
        }
        GUI.enabled = true;

        scroll = GUILayout.BeginScrollView(scroll);
        GUILayout.Label("FACTS");
        if(showAllFacts)
        {        
            foreach (var f in Game.World.All.OrderBy(x => x.Key))
                GUILayout.Label($"  {f.Key} = {f.Value}");
        }
        else
        {
            foreach (var key in watchedFacts)
            {
                string value = Game.World.Get(key);
                if(value == "false")
                    GUI.contentColor = Color.red;
                else if(value == "true")
                    GUI.contentColor = Color.green;
                else
                    GUI.contentColor = Color.blue;
                GUILayout.Label($"  {key} = {(value == "" ? "(unset)" : value)}");
            }
        }
        GUI.contentColor = Color.black;
        GUILayout.Label("BEATS");
        foreach (var b in manager.Beats)
        {
            if(b.state == BeatState.Pending)
                GUI.contentColor = Color.black;
            if(b.state == BeatState.Running)
                GUI.contentColor = Color.yellow;
            if(b.state == BeatState.Done)
                GUI.contentColor = Color.white;
            GUILayout.Label($"  {b.state,-8} {b.ID}");
        }
        GUI.contentColor = Color.black;

        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }
}