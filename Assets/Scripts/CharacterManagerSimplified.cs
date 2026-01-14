using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Rendering;
using System.Dynamic;

public class CharacterManagerSimplified : MonoBehaviour, IDataPersistence //Simplified character manager logic
{
    public float max;
    public float min;
    private string statChanging;

    //All needs
    public float energy;
    public float bladder;
    public float hygiene;
    public float hunger;
    public float fun;
    public float social;

    //Keep track of stat decay
    private float energyDecayRate = 2;
    private float bladderDecayRate = 5;
    private float hungerDecayRate = 3;
    private float funDecayRate = 1;
    private float socialDecayRate = 1.5f;
    private float hygieneDecayRate = 3;

    private void Start()
    {
        max = 100;
        min = 0;
        energy = 100f;
        bladder = 100f;
        hygiene = 100f;
        fun = 100f;
        social = 100f;
        if (energy == 100f && bladder == 100f && hygiene == 100f && fun == 100f && social == 100f)
        {
            Debug.Log(energy + " " + bladder + hygiene + fun + hunger + social);
        }
    }

    private void Update()
    {
        
        CalculateNeeds();

    }

    private void CalculateNeeds()
    {
            DecreaseEnergy(energyDecayRate);
            DecreaseBladder(bladderDecayRate);
            DecreaseFun(funDecayRate);
            DecreaseHunger(hungerDecayRate);
            DecreaseHygiene(hygieneDecayRate);
            DecreaseSocial(socialDecayRate);

    }

    //All Need decay methods
    private void DecreaseEnergy(float energyDecayRate)
    {
       energy -= energyDecayRate * (Time.deltaTime / energyDecayRate);
        statChanging = "Energy";
        Clamp(); //ensure it doesn't go below 0

        //FUTURE: Add consquence logic for >5
    }
    private void DecreaseHunger(float hungerDecayRate)
    {
         hunger -= hungerDecayRate * (Time.deltaTime / hungerDecayRate);
        statChanging = "Hunger";
        Clamp();
    }
    private void DecreaseBladder(float bladderDecayRate)
    {
         bladder -= bladderDecayRate * (Time.deltaTime / bladderDecayRate);
        statChanging = "Bladder";
        Clamp();
    }
    private void DecreaseHygiene(float hygieneDecayRate)
    {
         hygiene -= hygieneDecayRate * (Time.deltaTime / hygieneDecayRate);
        statChanging = "Hygiene";
        Clamp();
    }
    private void DecreaseSocial(float socialDecayRate)
    {
         social -= socialDecayRate * (Time.deltaTime / socialDecayRate);
        statChanging = "Social";
        Clamp();
    }
    private void DecreaseFun(float fundecayRate)
    {
         fun -= fundecayRate * (Time.deltaTime / fundecayRate);
        statChanging = "Fun";
        Clamp();
    }
    private void Clamp()
    {
        if (statChanging == "Energy")
        {
             energy = Mathf.Clamp( energy, min, max);
        }
        else if (statChanging == "Hunger")
        {
             hunger = Mathf.Clamp( hunger, min, max);
        }
        else if (statChanging == "Bladder")
        {
             bladder = Mathf.Clamp( bladder, min, max);
        }
        else if (statChanging == "Hygiene")
        {
             hygiene = Mathf.Clamp( hygiene, min, max);
        }
        else if (statChanging == "Social")
        {
             social = Mathf.Clamp( social, min, max);
        }
        else if (statChanging == "Fun")
        {
             fun = Mathf.Clamp( fun, min, max);
        }
        return;
    }
    //save data methods

    public void LoadData(GameData data)
    {
        this.energy = data.energyLevel;
        this.bladder = data.bladderLevel;
        this.hunger = data.hungerLevel;
        this.fun = data.funLevel;
        this.social = data.socialLevel;
        this.hygiene = data.hygieneLevel;

    }
    public void SaveData(ref GameData data)
    {
        data.energyLevel = this.energy;
        data.bladderLevel = this.bladder;
        data.hungerLevel = this.hunger;
        data.funLevel = this.fun;
        data.socialLevel = this.social;
        data.hygieneLevel = this.hygiene;

    }
}
