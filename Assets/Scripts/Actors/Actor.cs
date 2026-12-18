using UnityEngine;

public abstract class Actor
{
    // Everybody subscribes to OnFactChanged and evalutes if they care about what changed before doing anything
    protected virtual void OnEnable()
    {
        Game.World.FactChanged += OnFactChanged;
    }

    protected virtual void OnDisable()
    {
        Game.World.FactChanged -= OnFactChanged;
    }

    // Override when actor reacts to a fact like audio, anim, command, etc
    protected virtual void OnFactChanged(string key, string value) { }
}
