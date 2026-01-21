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

    //All skills
    public float cookingSkill;
    public float cleaningSkill;
    public float socialSkill;

    public float cleaning_exp;
    public float cooking_exp;
    public float social_exp;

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
        hunger = 100f;
        cooking_exp = 0f;
        social_exp = 0f;
        cleaning_exp = 0f;
        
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

    public void IncreaseEnergy(float amount)
    {
        energy += amount;
        statChanging = "Energy";
        Clamp();
    }

    public void IncreaseHunger(float amount)
    {
        hunger += amount;
        statChanging = "Hunger";
        Debug.Log("Hunger increased to: " + hunger);
        Clamp();
    }
    public void IncreaseBladder(float amount)
    {
        bladder += amount;
        statChanging = "Bladder";
        Clamp();
    }
    public void IncreaseHygiene(float amount)
    {
        hygiene += amount;
        statChanging = "Hygiene";
        Clamp();
    }
    public void IncreaseSocial(float amount)
    {
        social += amount;
        statChanging = "Social";
        Clamp();
    }
    public void IncreaseFun(float amount)
    {
        fun += amount;
        statChanging = "Fun";
        Clamp();
    }

    private void Clamp()
    {
        if (statChanging == "Energy")
        {
            energy = Mathf.Clamp(energy, min, max);
        }
        else if (statChanging == "Hunger")
        {
            hunger = Mathf.Clamp(hunger, min, max);
        }
        else if (statChanging == "Bladder")
        {
            bladder = Mathf.Clamp(bladder, min, max);
        }
        else if (statChanging == "Hygiene")
        {
            hygiene = Mathf.Clamp(hygiene, min, max);
        }
        else if (statChanging == "Social")
        {
            social = Mathf.Clamp(social, min, max);
        }
        else if (statChanging == "Fun")
        {
            fun = Mathf.Clamp(fun, min, max);
        }
        return;
    }

    //Skills 
    public void IncreaseCookingSkill(float amount)
    {
        if (cookingSkill != 10)
        {
            cooking_exp += amount;
            if (cooking_exp >= 100)
            {
                cookingSkill += 1;
                cooking_exp = 0;
            }
        }
            Debug.Log("Cooking skill maxed!");
    }

    public void IncreaseSocialSkill(float amount)
    {
        if (socialSkill != 10)
        {
            Debug.Log("Social skill maxed!");
            social_exp += amount;
            if (social_exp >= 100)
            {
                socialSkill += 1;
                //change number labe
                social_exp = 0;
            }
        }
        Debug.Log("Social skill maxed!");

    }
    public void IncreaseCleaningSkill(float amount)
    {
        if (cleaningSkill != 10)
        {
            cleaning_exp += amount;
            if (cleaning_exp >= 100)
            {
                cleaningSkill += 1;

            }
        }
        
            Debug.Log("Cleaning skill maxed!");
        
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

        this.cookingSkill = data.cookingSkill;
        this.cleaningSkill = data.cleaningSkill;
        this.socialSkill = data.socialSkill;
        this.cooking_exp = data.cookingExp;
        this.cleaning_exp = data.cleaningExp;
        this.social_exp = data.socialExp;

    }
    public void SaveData(ref GameData data)
    {
        data.energyLevel = this.energy;
        data.bladderLevel = this.bladder;
        data.hungerLevel = this.hunger;
        data.funLevel = this.fun;
        data.socialLevel = this.social;
        data.hygieneLevel = this.hygiene;

        data.cookingSkill = this.cookingSkill;
        data.cleaningSkill = this.cleaningSkill;
        data.socialSkill = this.socialSkill;
        data.cookingExp = this.cooking_exp;
        data.cleaningExp = this.cleaning_exp;
        data.socialExp = this.social_exp;

    }
}
