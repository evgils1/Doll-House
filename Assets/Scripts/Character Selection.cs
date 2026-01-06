using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using System;


public class CharacterSelection : MonoBehaviour
{
    public int currentCharacter;
    public GameObject[] characters;
    public GameObject[] characterGems;


    void Start()
    {
        //disable all gems at start
        for (int i = 0; i < characterGems.Length; i++)
        {
            characterGems[i].SetActive(false);
        }
        currentCharacter = 0;
        characterGems[currentCharacter].SetActive(true);
        Debug.Log("Current character " + characters[currentCharacter].name);
    }
    public void SelectCharacter()
    {
        Debug.Log("Character Selected: " + currentCharacter);
        if (currentCharacter <= 3)
       {

            characterGems[currentCharacter].SetActive(false);
            currentCharacter = Int32.Parse(EventSystem.current.currentSelectedGameObject.name);
            Debug.Log("Character changed to: " + currentCharacter);
            //enable new gem
            characterGems[currentCharacter].SetActive(true);
            
        }
       else
       {
            currentCharacter = 0;
        }
    }
}