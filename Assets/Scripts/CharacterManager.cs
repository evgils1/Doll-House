using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Rendering;
using System.Dynamic;

public class CharacterManager : MonoBehaviour, IDataPersistence
{
    public NeedsData needsData;

    CharacterSelection characterSelector;
    GameObject currentCharacter;
    [SerializeField] GameObject gameController;

    public float max;
    public float min;
    private string statChanging;

    //Keep track of stat decay
    private float energyDecayRate = 200;
    private float bladderDecayRate = 5;
    private float hungerDecayRate = 10;
    private float funDecayRate = 15;
    private float socialDecayRate = 15;
    private float hygieneDecayRate = 8;

    private void Start()
    {
        max = 100f;
        min = 0f;
        characterSelector = gameController.GetComponent<CharacterSelection>();
        currentCharacter = characterSelector.characters[characterSelector.currentCharacter];
        int charLength = characterSelector.characters.Length;
        for (int i = 0; charLength > i; i++)
        {
            ScriptableObject charInfo = ScriptableObject.CreateInstance<NeedsData>();
            
            
        }
    }

    private void Update()
    {
        Debug.Log(needsData.energy);
        CalculateNeeds();

    }

    private void CalculateNeeds()
    {
        for (int i = 0; i < characterSelector.characters.Length; i++)
        {
            DecreaseEnergy(energyDecayRate);
            DecreaseBladder(bladderDecayRate);
            DecreaseFun(funDecayRate);
            DecreaseHunger(hungerDecayRate);
            DecreaseHygiene(hygieneDecayRate);
            DecreaseSocial(socialDecayRate);
           // Debug.Log(needsData.energy);
        }

    }

    //All Need decay methods
    private void DecreaseEnergy(float energyDecayRate)
    {
        needsData.energy -= energyDecayRate * (Time.deltaTime / energyDecayRate);
        statChanging = "Energy";
        Clamp(); //ensure it doesn't go below 0

        //FUTURE: Add consquence logic for >5
    }
    private void DecreaseHunger(float hungerDecayRate)
    {
        needsData.hunger -= hungerDecayRate * (Time.deltaTime / hungerDecayRate);
        statChanging = "Hunger";
        Clamp();
    }
    private void DecreaseBladder(float bladderDecayRate)
    {
        needsData.bladder -= bladderDecayRate * (Time.deltaTime / bladderDecayRate);
        statChanging = "Bladder";
        Clamp();
    }
    private void DecreaseHygiene(float hygieneDecayRate)
    {
        needsData.hygiene -= hygieneDecayRate * (Time.deltaTime / hygieneDecayRate);
        statChanging = "Hygiene";
        Clamp();
    }
    private void DecreaseSocial(float socialDecayRate)
    {
        needsData.social -= socialDecayRate * (Time.deltaTime / socialDecayRate);
        statChanging = "Social";
        Clamp();
    }
    private void DecreaseFun(float fundecayRate)
    {
        needsData.fun -= fundecayRate * (Time.deltaTime / fundecayRate);
        statChanging = "Fun";
        Clamp();
    }
    private void Clamp()
    {
        if (statChanging == "Energy")
        {
            needsData.energy = Mathf.Clamp(needsData.energy, min, max);
        }
        else if (statChanging == "Hunger")
        {
            needsData.hunger = Mathf.Clamp(needsData.hunger, min, max);
        }
        else if (statChanging == "Bladder")
        {
            needsData.bladder = Mathf.Clamp(needsData.bladder, min, max); 
        }
        else if (statChanging == "Hygiene")
        {
            needsData.hygiene = Mathf.Clamp(needsData.hygiene, min, max);
        }
        else if (statChanging == "Social")
        {
            needsData.social = Mathf.Clamp(needsData.social, min, max);
        }
        else if(statChanging == "Fun")
        {
            needsData.fun = Mathf.Clamp(needsData.fun, min, max);
        }
        return;
    }
    //save data methods
    public void LoadData(GameData data)
    {
    }
    public void SaveData(ref GameData data)
    {
    }
}
