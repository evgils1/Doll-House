using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [SerializeField] Slider energySlider;
    [SerializeField] Slider bladderSlider;
    [SerializeField] Slider hygieneSlider;
    [SerializeField] Slider hungerSlider;
    [SerializeField] Slider socialSlider;
    [SerializeField] Slider entertainmentSlider;

    CharacterManager characterManager;
    CharacterSelection characterSelector;
    GameObject selectedCharacter;


    private void Start()
    {
        characterSelector = GetComponent<CharacterSelection>();
        if (characterManager == null)
        {
            selectedCharacter = characterSelector.characters[characterSelector.currentCharacter];
            characterManager = selectedCharacter.GetComponent<CharacterManager>();
        }
        if (characterManager == null)
            Debug.LogError("UIController: CharacterManager reference not found. Assign it in the Inspector or add CharacterManager to the scene.");


    }

    private void Update()
    {
        if (characterManager == null)
            return; // avoid NullReferenceException

        // Update the sliders based on the character's needs
        energySlider.value = characterManager.energyLevel / characterManager.max;
        bladderSlider.value = characterManager.bladderLevel / characterManager.max;
        hygieneSlider.value = characterManager.hydieneLevel / characterManager.max;
        hungerSlider.value = characterManager.hungerLevel / characterManager.max;
        socialSlider.value = characterManager.socialLevel / characterManager.max;
        entertainmentSlider.value = characterManager.funLevel / characterManager.max;

        // Update slider colors based on thresholds
        Color background = new Color32(225, 217, 224, 255);
        Color sliderGood = new Color(155f, 255f, 089, 255f);
        Color sliderLow = new Color(255f, 117f, 0f, 255f);
        Color sliderWarning = new Color(255f, 0f, 0f, 255f);

        energySlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = sliderGood;
        energySlider.gameObject.transform.Find("Background").GetComponent<Image>().color = background;

        if (energySlider.value <= 0.15f)
        {
            energySlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = background;
            energySlider.gameObject.transform.Find("Background").GetComponent<Image>().color = Color.red;
        }
        else if (energySlider.value <= 0.3f)
        {
            energySlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = background;
            energySlider.gameObject.transform.Find("Background").GetComponent<Image>().color = Color.orange;
        }



    }
}