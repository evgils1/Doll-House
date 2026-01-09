using Unity.VisualScripting;
using UnityEngine;

public class CharacterManager : MonoBehaviour, IDataPersistence
{
    // Character Stats
    public float energyLevel;
    public float bladderLevel;
    public float hungerLevel;
    public float funLevel;
    public float socialLevel;
    public float hydieneLevel;

    //stat boundaries
    private float min = 0;
    public float max;

    //keep track of stat being changed
    private string statChanging;

    //Keep track of stat decay
    private float energyDecayRate = 20;
    private float bladderDecayRate = 5;
    private float hungerDecayRate = 10;

    private void Awake()
    {
        // Initialize character stats
        energyLevel = 35f;
        bladderLevel = 50f;
        hungerLevel = 50f;
        funLevel = 25f;
        socialLevel = 50f;
        hydieneLevel = 100f;
        max = 100f;
        Debug.Log("Character Manager Initialized with full stats.");
    }

    private void Update()
    {
        CalculateNeeds();
    }

    private void CalculateNeeds()
    {
        DecreaseEnergy(energyDecayRate); //decrease energy over time
        DecreaseBladder(bladderDecayRate); //increase bladder over time
    }

    private void DecreaseEnergy(float energyUsed) //method when not sleeping -- will have to decrease the speed of decay
    {
        energyLevel -= energyUsed * (Time.deltaTime/energyDecayRate);
        statChanging = "Energy";
        Clamp();
    }
    private void IncreaseEnergy(float energyGained) //method when sleeping
    {
        energyLevel += energyGained * (Time.deltaTime/energyDecayRate);
        statChanging = "Energy";
        Clamp();
    }
    private void IncreaseBladder(float bladderPercentage) //method when using the toilet
    { 
        bladderLevel += bladderPercentage * Time.deltaTime;
        statChanging = "Bladder";
        Clamp();
    }

    private void DecreaseBladder(float bladderPercentage) //method when bladder is filling up
    {
        bladderLevel -= bladderPercentage * (Time.deltaTime/bladderDecayRate);
        statChanging = "Bladder";
        Clamp();
    }

    private void Clamp()
    {
        if( statChanging == "Energy")
        {
            energyLevel = Mathf.Clamp(energyLevel, min, max);
            
        }
        else if( statChanging == "Bladder")
        {
            bladderLevel = Mathf.Clamp(bladderLevel, min, max);
        }
    }

    public float GetEnergyLevel()
    {
        return energyLevel;
    }



    //save data methods

    public void LoadData(GameData data)
    {
        this.energyLevel = data.energyLevel;
        this.bladderLevel = data.bladderLevel;
        this.hungerLevel = data.hungerLevel;
        this.funLevel = data.funLevel;
        this.socialLevel = data.socialLevel;
        this.hydieneLevel = data.hydieneLevel;

    }
    public void SaveData(ref GameData data)
    {
        data.energyLevel = this.energyLevel;
        data.bladderLevel = this.bladderLevel;
        data.hungerLevel = this.hungerLevel;
        data.funLevel = this.funLevel;
        data.socialLevel = this.socialLevel;
        data.hydieneLevel = this.hydieneLevel;

    }
}
