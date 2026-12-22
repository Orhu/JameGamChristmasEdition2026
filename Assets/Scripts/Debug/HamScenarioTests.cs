using NUnit.Framework;
using UnityEngine;

public class HamScenarioTests
{
    // USING UNITY'S TESTasmdef 
    [SetUp] public void Setup() => RunDebugSim.Start(HamScenario.BuidScenario(), Who.Host);
    [TearDown] public void Teardown() => RunDebugSim.Cleanup();

    [Test]
    public void Doing_nothing_burns_the_ham()
    {
        RunDebugSim.Run(200);
        Assert.AreEqual("The ham burned and dinner was cancelled", RunDebugSim.FailReason);
    }

    [Test]
    public void Turning_off_the_oven_saves_the_ham()
    {
        Assert.IsTrue(RunDebugSim.RunUntil(() => Game.World.IsTrue(Facts.PhoneRinging)));
        Game.World.Set(Facts.OvenOn, false);                       // what the oven PropActor does
        RunDebugSim.Run(200);
        Assert.IsNull(RunDebugSim.FailReason);
        Assert.IsTrue(Game.World.IsTrue(Facts.HamServed));
    }

    [Test]
    public void Interrupting_the_phone_call_serves_the_ham_and_leaves_the_oven_on()
    {
        Assert.IsTrue(RunDebugSim.RunUntil(() => Game.World.IsTrue(Facts.PhoneRinging)));
        Game.World.Set(Facts.PhoneRinging, false);                 // what the phone PropActor does
        Game.World.Set(Facts.PhoneInterrupted, true);
        RunDebugSim.Run(200);
        Assert.IsNull(RunDebugSim.FailReason);
        Assert.IsTrue(Game.World.IsTrue(Facts.HamServed));
        Assert.IsFalse(Game.World.IsTrue(Facts.HamBurned));
        Assert.IsTrue(Game.World.IsTrue(Facts.OvenOn));            // intentional: sets up the breaker scenario
        Assert.AreEqual(Place.DiningRoom, Game.World.Get(Facts.Room(Who.Host)));
    }
}
