using System.Linq;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public partial class LoopClock
{
    public float Now;
    //TODO(B): Make these public somewhere so they can be changed externally
    [NoAutoStaticsCleanup]
    static readonly (string name, float startsAt)[] phases =
        { ("PreDinner", 0), ("Dinner", 200), ("PostDinner", 400), ("TreeLighting", 600)};

    public void Reset() => Now = 0;

    public void GameTick(float dt)
    {
        Now += dt;
        string phase = phases.Last(i => Now >= i.startsAt).name;
        Game.World.Set("Phase", phase);
    }
}
