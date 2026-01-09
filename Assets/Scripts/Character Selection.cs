using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using System;
using UnityEngine.UI;


public class CharacterSelection : MonoBehaviour
{
    public int currentCharacter;
    public int previousCharacter;
    public GameObject[] characters;
    public GameObject[] characterGems;
    public GameObject[] characterButtons;

    Color selected = new Color32(201, 138, 231, 255);
    Color defaultC = new Color32(242, 115, 134, 255);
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

        characterButtons[currentCharacter].GetComponent<Image>().color = selected;
    }
    public void SelectCharacter()
    {
        previousCharacter = currentCharacter;
        characterGems[currentCharacter].SetActive(false);
        characterButtons[previousCharacter].GetComponent<Image>().color = defaultC;

        currentCharacter = Int32.Parse(EventSystem.current.currentSelectedGameObject.name);

        //enable new gem
        characterGems[currentCharacter].SetActive(true);
        characterButtons[currentCharacter].GetComponent<Image>().color = selected;
    }
}