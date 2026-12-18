using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Core
{
    // ===================================================
    // Idea: every node on the master timeline = one "Beat".
    // Beats never talk to each other. They only read/write
    // shared FACTS and EVENTS. Actors do the physical stuff.
    // ===================================================


    // ---------- WORLD STATE (shared facts) ----------
    // Dictionary: key -> value
    //   "Oven.On" = true, "Cat.Containment" = "Basement", "Player.Room" = "Den"
    // Remembers WHEN each fact last changed (for "oven on for 60s?")
    //    -> could help with making sure time is always aligned if we cut anything
    // Invokes the FactChanged event for listeners
    //
    // Set(key, value)
    // IsTrue(key)
    // Get(key)
    // SecondsSinceChange(key) 


    // ---------- EVENT BUS (the "manager") ----------
    // Publish("TV.TurnedOff")
    //    -> also saves fact "evt:TV.TurnedOff" = true
    //       so a beat can later ask "has this happened?"
    //    -> notifies any optional listeners
    // Events = things that HAPPENED. Facts = how things ARE.


    // ---------- CLOCK ----------
    // Tracks loop time. Phases: PreDinner -> Dinner -> PostDinner -> TreeLighting
    // On phase change: Set("Phase", name) and Publish("Phase.<name>") event if anything cares


    // ---------- CONDITIONS ----------
    // custom reusable blocks for different kinds of conditions a fact could meet
    // FactIs("Oven.On")                    oven is on
    // FactEquals("Cat.Containment","None") fact equals value
    // FactHeldFor("Oven.On", true, 60)     held this value for 60s
    // LoopTime(20)                         loop time >= 20s
    // After("Host.PhoneDone", 5)           5s after that event
    // Phase("Dinner")
    // Any(a, b)  = OR      Not(a)  = NOT
    // (a Beat's list of conditions are ANDed together, like for the breaker box thingy probably?)


    // ---------- STEPS (the "actions") ----------
    // SetFact(fact, value)     change a fact (wrapper to tell world to write to the fact)
    // Publish(event)           announce something happened
    // Wait(seconds)
    // Do(actor, verb, arg)     e.g. Do("Host","MoveTo","Kitchen")  (waits until finished)
    // Fail(reason)             game over, loop restarts
    // Win()


    // ---------- BEAT (= ActionDefinition) ----------
    // Beat {
    //   Id             name it after the timeline node, e.g. "Ham.PutInOven"
    //   When           list of conditions (all must be true)
    //   AbortIf        optional: if this becomes true mid-run, stop the beat
    //   Do             list of steps, run in order
    //   Enabled        flip off to cut a beat
    // }


    // ---------- BEAT MANAGER (runs every frame) ----------
    // Update:
    //   tick the clock
    //   for each beat:
    //     if Pending and all When conditions true -> start it
    //     if Running:
    //        if AbortIf true -> cancel and stop
    //        else run current step; when it finishes, go to next step
    //        after last step -> beat is Done (or goes back to Pending if repeatable)


    // ---------- ACTORS ----------
    // Anything in the world: Host, Cat, Partiers, Mouse, TV, Oven, doors
    // Each has an ID ("Host") and registers itself on enable
    // Each only knows its OWN verbs:
    //    CanPerform(command)          is this verb valid for me?
    //    Perform(command, onDone)     do it, call onDone when finished
    //    CancelAll()                  stop what you're doing (also calls onDone)
    // RULE: actors never find or call other actors. Only beats connect things.
    //
    // NPC actor:
    //    verb MoveTo(room)       walk there, onDone when arrived
    //    verb SetWatching(bool)  "seek player" mode on/off
    //    every frame: if watching AND player in my room AND player not hidden -> Fail("seen")
    //
    // Interactable actor (TV, Oven, Phone, doors):
    //    CanInteract()   local rules only (e.g. oven needs stepstool)
    //    Interact()      Set a fact + Publish an event. Nothing else.
    //    TV example: Set("TV.On", false); Publish("TV.TurnedOff")
    //
    // RoomTracker: keeps "<ActorId>.Room" and "Player.Room" facts updated


    // ---------- GAME (loop control) ----------
    // Awake: clear everything, set starting facts, register scenario beats
    // Fail(reason): save reason to persistent journal, reload scene
    // Win(): show win screen
    // Loop reset = reload the scene. Only the journal persists.


    // ---------- SCENARIOS (one file per flowchart) ----------
    // Scenarios are classes we make with coroutines of chained beats. Beats already have functionality embedded to handle waiting for time if need be
    // HamScenario:
    //   Beat "Ham.PutInOven":   When Time(20)  -> Host moves to Kitchen, Oven.On = true, Ham.Cooking = true
    //   Beat "Phone.Rings":     When Ham.Cooking, 15s after Oven.On -> Phone.Ringing = true
    //   Beat "Host.AnswersPhone": When Phone.Ringing, AbortIf Phone.Ringing false (player hung up)
    //                             -> Host to Hallway, Wait 40s, publish "Host.PhoneDone"
    //   Beat "Ham.Burns":       When Oven.On for 60s -> Ham.Burned = true
    //   Beat "Host.FindsBurnedHam": When phone call over AND Ham.Burned -> Fail("ham burned")
    //   Beat "Host.ServesHam":  When phone call over AND NOT Ham.Burned -> Host to DiningRoom
    //
    // CatScenario:
    //   ONE fact: Cat.Containment = None | Closet | Basement | Bathroom | Outside
    //   Door interactables just set that fact.
    //   Each consequence is its own beat reading it:
    //     Dinner + None     -> Fail("cat knocked tree")
    //     Basement + mouse  -> Mouse.Alive = false
    //     Tree time + Outside/Closet -> Fail("cat missing")
    //     PostDinner + None -> spill -> Hairdryer.On
    //
    // Other scenarios (cops, toilet, couple/mouse/TV, breaker, ending) follow the same shape.
    // Breaker: When tree plugged in AND (TV.On OR Oven.On OR Hairdryer.On) -> Fail


    // ---------- RULES ----------
    // 1. Beats never reference other beats. Only facts/events.
    // 2. Actors never call actors. Only beats connect things.
    // 3. States = facts. Moments = events.
    // 4. Prefer relative timing ("5s after X") over absolute time so things dont break when cut or moved.
    // 5. Missing fact = false. Missing actor = warning, step skipped.
    // 6. To cut something: delete the beat or flip Enabled off.
}