using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [Header("Needs Sliders")]
    [SerializeField] Slider energySlider;
    [SerializeField] Slider bladderSlider;
    [SerializeField] Slider hygieneSlider;
    [SerializeField] Slider hungerSlider;
    [SerializeField] Slider socialSlider;
    [SerializeField] Slider entertainmentSlider;

    [Header("Skills Sliders")]
    [SerializeField] Slider cookingSlider;
    [SerializeField] Slider cleaningSlider;
    [SerializeField] Slider socialSkillSlider;
    [SerializeField] TMPro.TextMeshProUGUI cookingLevelText;
    [SerializeField] TMPro.TextMeshProUGUI cleaningLevelText;
    [SerializeField] TMPro.TextMeshProUGUI socialLevelText;

    [Header("Pages")]
    [SerializeField] private GameObject needsPage;
    [SerializeField] private GameObject skillsPage;



    CharacterManagerSimplified characterManagerSimplified;
    CharacterSelection characterSelector;
    GameObject selectedCharacter;
    private string pageShowing;


    private void Start()
    {
        pageShowing = "Needs";
        if(pageShowing == "Needs")
        {
            needsPage.SetActive(true);
            skillsPage.SetActive(false);
        }
        else if(pageShowing == "Skills")
        {
            needsPage.SetActive(false);
            skillsPage.SetActive(true);
        }
        characterSelector = GetComponent<CharacterSelection>() ?? FindObjectOfType<CharacterSelection>();
        if (characterSelector == null)
        {
            Debug.LogError("UIController: CharacterSelection not found on this GameObject or in scene.");
            return;
        }
        selectedCharacter = characterSelector.characters[characterSelector.currentCharacter];
        characterManagerSimplified = selectedCharacter.GetComponent<CharacterManagerSimplified>();


    }

    private void Update()
    {
        if (pageShowing == "Needs")
        {
            NeedsShowing();
        }
        else if(pageShowing == "Skills")
        {
            SkillsShowing();
        }

    }
    
    public void ChangeCharacter()
    {
        selectedCharacter = characterSelector.characters[characterSelector.currentCharacter];
        characterManagerSimplified = selectedCharacter.GetComponent<CharacterManagerSimplified>();
    }

    private void NeedsShowing()
    {
        // Update the sliders based on the character's needs
        energySlider.value = characterManagerSimplified.energy / characterManagerSimplified.max;
        bladderSlider.value = characterManagerSimplified.bladder / characterManagerSimplified.max;
        hygieneSlider.value = characterManagerSimplified.hygiene / characterManagerSimplified.max;
        hungerSlider.value = characterManagerSimplified.hunger / characterManagerSimplified.max;
        socialSlider.value = characterManagerSimplified.social / characterManagerSimplified.max;
        entertainmentSlider.value = characterManagerSimplified.fun / characterManagerSimplified.max;

        // Update slider colors based on thresholds
        Color background = new Color32(225, 217, 224, 255);
        Color sliderGood = new Color32(155, 255, 089, 255);
        Color sliderLow = new Color32(255, 117, 0, 255);
        Color sliderWarning = new Color32(255, 0, 0, 255);

        energySlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = sliderGood;
        energySlider.gameObject.transform.Find("Background").GetComponent<Image>().color = background;

        bladderSlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = sliderGood;
        bladderSlider.gameObject.transform.Find("Background").GetComponent<Image>().color = background;

        hygieneSlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = sliderGood;
        hygieneSlider.gameObject.transform.Find("Background").GetComponent<Image>().color = background;

        hungerSlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = sliderGood;
        hungerSlider.gameObject.transform.Find("Background").GetComponent<Image>().color = background;

        socialSlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = sliderGood;
        socialSlider.gameObject.transform.Find("Background").GetComponent<Image>().color = background;

        entertainmentSlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = sliderGood;
        entertainmentSlider.gameObject.transform.Find("Background").GetComponent<Image>().color = background;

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

        if(bladderSlider.value <= 0.15f)
        {
            bladderSlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = background;
            bladderSlider.gameObject.transform.Find("Background").GetComponent<Image>().color = Color.red;
        }
        else if(bladderSlider.value <= 0.3f)
        {
            bladderSlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = background;
            bladderSlider.gameObject.transform.Find("Background").GetComponent<Image>().color = Color.orange;
        }

        if(hygieneSlider.value <= 0.15f)
        {
            hygieneSlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = background;
            hygieneSlider.gameObject.transform.Find("Background").GetComponent<Image>().color = Color.red;
        }
        else if(hygieneSlider.value <= 0.3f)
        {
            hygieneSlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = background;
            hygieneSlider.gameObject.transform.Find("Background").GetComponent<Image>().color = Color.orange;
        }

        if(hungerSlider.value <= 0.15f)
        {
            hungerSlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = background;
            hungerSlider.gameObject.transform.Find("Background").GetComponent<Image>().color = Color.red;
        }
        else if(hungerSlider.value <= 0.3f)
        {
            hungerSlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = background;
            hungerSlider.gameObject.transform.Find("Background").GetComponent<Image>().color = Color.orange;
        }

        if(socialSlider.value <= 0.15f)
        {
            socialSlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = background;
            socialSlider.gameObject.transform.Find("Background").GetComponent<Image>().color = Color.red;
        }
        else if(socialSlider.value <= 0.3f)
        {
            socialSlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = background;
            socialSlider.gameObject.transform.Find("Background").GetComponent<Image>().color = Color.orange;
        }

        if(entertainmentSlider.value <= 0.15f)
        {
            entertainmentSlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = background;
            entertainmentSlider.gameObject.transform.Find("Background").GetComponent<Image>().color = Color.red;
        }
        else if(entertainmentSlider.value <= 0.3f)
        {
            entertainmentSlider.gameObject.transform.Find("Fill Area").Find("Fill").GetComponent<Image>().color = background;
            entertainmentSlider.gameObject.transform.Find("Background").GetComponent<Image>().color = Color.orange;
        }
    }

    private void SkillsShowing()
    {
        cookingSlider.value = characterManagerSimplified.cooking_exp / characterManagerSimplified.max;
        cleaningSlider.value = characterManagerSimplified.cleaning_exp / characterManagerSimplified.max;
        socialSkillSlider.value = characterManagerSimplified.social_exp / characterManagerSimplified.max;

        cookingLevelText.text = characterManagerSimplified.cookingSkill.ToString();
        cleaningLevelText.text = characterManagerSimplified.cleaningSkill.ToString();
        socialLevelText.text = characterManagerSimplified.socialSkill.ToString();
    }


    public void ShowNeedsPage()
    {
            pageShowing = "Needs";
            needsPage.SetActive(true);
            skillsPage.SetActive(false);
    }
    public void ShowSkillsPage()
    {
            pageShowing = "Skills";
            needsPage.SetActive(false);
            skillsPage.SetActive(true);
            
            
    }
}