using System.Collections.Generic;
using UnityEngine;

public class HamScenario : Scenario
{
    [Header("Timing (seconds)")]
    [SerializeField] float cookStartTime = 20;
    [SerializeField] float phoneRingDelay = 15;   // after the oven goes on
    [SerializeField] float phoneCallLength = 20;
    [SerializeField] float burnTime = 45;

    public override IEnumerable<Beat> BuildScenario()
    {
        // One whole block on the timeline/flowchart
        yield return new Beat("Ham.PutInOven").If(Conditions.ElapsedTime(cookStartTime))
                                              .Then(Step.MoveTo(Who.Host, Place.Kitchen),
                                                    Step.SetFact(Facts.OvenOn, true),
                                                    Step.SetFact(Facts.HamCooking, true));

        // One whole block on the timeline/flowchart
        yield return new Beat("Phone.Rings").If(Conditions.FactIs(Facts.HamCooking),
                                                Conditions.FactHeldFor(Facts.OvenOn, true, phoneRingDelay)) 
                                            .Then(Step.SetFact(Facts.PhoneRinging, true),
                                                  Step.SetFact(Facts.PhoneRang, true)); // in case we need to know it already happened l8r

        // One whole block on the timeline/flowchart
        yield return new Beat("Host.AnswersPhone").If(Conditions.FactIs(Facts.PhoneRinging))
                                                   .AbortIf(Conditions.FactIs(Facts.PhoneRinging, false))
                                                   .Then(Step.MoveTo(Who.Host, Place.Hallway),
                                                         Step.Wait(40), //TODO: Arbitrary float, save this number somewhere and use as reference for rest of beat
                                                         Step.SetFact(Facts.PhoneRinging, false),
                                                         Step.SetFact(Facts.HostPhoneDone, true));


        // BRANCHING ENDINGS ===========================================================================
        // HAM IS EITHER BURNED OR SERVED
        yield return new Beat("Ham.Burns").If(Conditions.FactIs(Facts.HamCooking), Conditions.FactHeldFor(Facts.OvenOn, true, phoneCallLength)) //TODO: Use previous saved floats to calculate this instead of magic number
                                          .Then(Step.SetFact(Facts.HamBurned, true));

        // Can resolve this scenario by getting the host off the phone, or turning the oven off. 
        // HOST PHONE IS DONE: Was the host interrupted early, or did they finish their phonecall?
        var callIsOver = Conditions.Any(Conditions.FactIs(Facts.HostPhoneDone), Conditions.FactIs(Facts.PhoneInterrupted)); // Phone interrupted is probably guaranteed save, need to make sure its hooked up safely this way
        // Host finished call on their own (FAILURE):
        yield return new Beat("Host.FindsBurntHam").If(callIsOver, Conditions.FactIs(Facts.HamBurned)) //TODO: Think I need to rework what conditions used here for safer cause & effect
                                                   .Then(Step.MoveTo(Who.Host, Place.Kitchen),
                                                         Step.Fail("The ham burned and dinner was cancelled"));

        // Host was interrupted and got back to take out ham in time (except, I assume they leave the oven on by accident for the breaker scenario? need to make sure we account for this in the conditions):
        // NOTE: I think im def missing some conditions for this beat
        yield return new Beat("Host.ServesHam").If(callIsOver, Conditions.FactIs(Facts.HamBurned, false))
                                               .Then(Step.MoveTo(Who.Host, Place.Kitchen),               
                                                     Step.SetFact(Facts.HamCooking, false),
                                                     Step.MoveTo(Who.Host, Place.DiningRoom),
                                                     Step.SetFact(Facts.HamServed, true));


        //TODO: NEED TO ACCOUNT FOR REACTIONS, ANIMATIONS, ETC. IN BETWEEN STEPS
    }
}
