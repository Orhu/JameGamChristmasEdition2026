using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Polls every beat each frime 

public class BeatManager : MonoBehaviour
{
    readonly List<Beat> Beats = new();
    public void Add(IEnumerable<Beat> _bs) => Beats.AddRange(_bs);

    private void Update()
    {
        Game.Clock.GameTick(Time.deltaTime);

        foreach (var beat in Beats)
        {
            if (!beat.enabled)
                continue;
            if (beat.state == BeatState.Pending && beat.When.All(condition => condition()))
                StartBeat(beat);
            if (beat.state == BeatState.Running)
                AdvanceBeat(beat);
        }
    }

    void StartBeat(Beat beat)
    {
        beat.state = BeatState.Running;
        beat.stepIndex = 0;
        if (beat.Do.Count > 0)
            beat.Do[0].Begin();
    }

    void AdvanceBeat(Beat beat)
    {
        // If any of the "abort" conditions are met...
        if (beat.AbortWhen.Any(condition => condition()))
        {
            // ...Cancel the step and finish the beaet
            if (beat.stepIndex < beat.Do.Count)
                beat.Do[beat.stepIndex].Cancel();
            FinishBeat(beat);
            return;
        }

        // After the current step finishes, if theres more steps left to do...
        while(beat.stepIndex < beat.Do.Count && beat.Do[beat.stepIndex].IsDone)
        {
            // ...Run the next step 
            beat.stepIndex++;
            if (beat.stepIndex < beat.Do.Count)
                beat.Do[beat.stepIndex].Begin();
        }

        // Finish the beat if we've completed all steps
        if (beat.stepIndex >= beat.Do.Count)
            FinishBeat(beat);
    }

    void FinishBeat(Beat beat)
    {
        beat.state = beat.repeatable ? BeatState.Pending : BeatState.Done;
    }

}
