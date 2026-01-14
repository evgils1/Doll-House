using UnityEngine;


public class NeedsHolder : MonoBehaviour
{
    public NeedsData needsData;

    public float energy;
    public float hygiene;
    public float hunger;
    public float bladder;
    public float fun;
    public float social;

    private void Start()
    {
        energy = needsData.energy;
        hunger = needsData.hunger;
        bladder = needsData.bladder;
        fun = needsData.fun;
        social = needsData.social;
        hygiene = needsData.hygiene;

    }

}