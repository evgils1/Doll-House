using Cinemachine;
using UnityEngine;

public class GoalsSystem : MonoBehaviour
{

    CharacterManagerSimplified characterManager;
    CharacterSelection characterSelection;
    GameObject currentCharacter;
    public GameObject winWindow;
    void Start()
    {
        characterSelection = FindObjectOfType<CharacterSelection>();
        currentCharacter = characterSelection.characters[characterSelection.currentCharacter];
        characterManager = currentCharacter.GetComponent<CharacterManagerSimplified>();
    }

    // Update is called once per frame
    void Update()
    {

        if(characterManager.cookingSkill == 10f && characterManager.socialSkill == 10f)
        {
            Debug.Log(Equals("Goals Achieved!"));
            winWindow.SetActive(true);
        }
    }
}
