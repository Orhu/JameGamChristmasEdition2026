using System;
using System.Collections.Generic;

// A node on the master gameloop timeline

public enum BeatState { Pending, Running, Done }

public class Beat
{
    #region Variables
    public readonly string ID;
    public bool enabled = true;
    public bool repeatable;
    public BeatState state;

    // Conditions
    public List<Func<bool>> When = new(), AbortWhen = new();

    // Steps
    public List<StepDefinition> Do = new();
    public int stepIndex;
    #endregion


    #region Methods
    public Beat(string _id) { ID = _id; }

    public Beat If(params Func<bool>[] conditions)      
    { 
        When.AddRange(conditions); 
        return this; 
    }
    public Beat AbortIf(params Func<bool>[] conditions) 
    { 
        AbortWhen.AddRange(conditions); 
        return this; 
    }

    public Beat Then(params StepDefinition[] step)      
    { 
        Do.AddRange(step); 
        return this; 
    }
    #endregion
}
