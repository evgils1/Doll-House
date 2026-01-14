using System.Diagnostics.Contracts;
using UnityEngine;

[CreateAssetMenu(fileName = "NeedsData", menuName = "Scriptable Objects/NeedsData")]
public class NeedsData : ScriptableObject
{
    //All needs fields
    public float energy;
    public float bladder;
    public float hunger;
    public float fun;
    public float social;
    public float hygiene;

    //All Skill fields

    //All relationship fields
    //-> each relationship will be a list ranging from -100 to 100, friendship & romance + official title e.g. "Best Friend", "Partner", "Rival" etc.
}
