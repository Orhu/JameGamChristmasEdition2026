using UnityEngine;

public static class Facts
{
    // Phase and player
    public const string Phase = "Phase"; // should be set to a phase
    public const string PlayerRoom = "Player.Room"; // should be set to a place
    public const string PlayerHeld = "Player.Held"; // should be set to an item

    // Ham, oven, phone
    public const string OvenOn = "Oven.On";
    public const string HamCooking = "Ham.Cooking";
    public const string HamBurned = "Ham.Burned";
    public const string HamServed = "Ham.Served";
    public const string PhoneRinging = "Phone.Ringing";
    public const string PhoneRang = "Phone.Rang";
    public const string PhoneInterrupted = "Phone.Interrupted";
    public const string HostPhoneDone = "Host.PhoneDone";

    // Music and cops
    public const string MusicLoud = "Music.Loud";
    public const string StereoOn = "Stereo.On";
    public const string NeighborCalledCops = "Neighbor.CalledCops";
    public const string CopsArrived = "Cops.Arrived";

    // Da others
    public const string ToiletClogged = "Toilet.Clogged";
    public const string TvOn = "TV.On";
    public const string MouseAlive = "Mouse.Alive";
    public const string MouseTrapArmed = "Mouse.TrapArmed";
    public const string CatTrappedIn = "Cat.TrappedIn"; // should be set to a place
    public const string HairdryerOn = "Hairdryer.On";
    public const string TreePluggedIn = "Tree.PluggedIn";
    public const string TreeLit = "Tree.Lit";

    // Per-actor facts built from an actor id
    public static string Room(string actorId) => actorId + ".Room";
    public static string Watching(string actorId) => actorId + ".Watching"; // probably only used for that couple?
    public static string Kissing(string actorId) => actorId + ".Kissing"; // in case we need this for host and other partiers
}

public static class Who
{
    public const string Host = "Host",
                        Cat = "Cat", 
                        Couple = "Couple", 
                        Mouse = "Mouse", 
                        Cops = "Cops", 
                        Wisher = "Wisher", 
                        Spilled = "Spilled",
                        Partier = "Partier";
}

public static class Place
{
    public const string Den = "Den",
                        Kitchen = "Kitchen",
                        Hallway = "Hallway",
                        MainRoom = "MainRoom",
                        LivingRoom = "LivingRoom",
                        DiningRoom = "DiningRoom",
                        Bathroom = "Bathroom",
                        Basement = "Basement",
                        FrontDoor = "FrontDoor",
                        Outside = "Outside", // the backyard area? for the cat idk
                        Mistletoe = "Mistletoe",
                        None = "None";
}

public static class Phases 
{ 
    public const string PreDinner = "PreDinner", 
                        Dinner = "Dinner", 
                        PostDinner = "PostDinner", 
                        TreeLighting = "TreeLighting"; 
}

public static class Items
{
    public const string None = "None",
                        Stepstool = "Stepstool",
                        Plunger = "Plunger";
}



