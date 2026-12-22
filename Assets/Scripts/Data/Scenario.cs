using System.Collections.Generic;
using UnityEngine;

public abstract class Scenario : MonoBehaviour
{
    public bool isEnabled = true;
    public abstract IEnumerable<Beat> BuildScenario();
}
