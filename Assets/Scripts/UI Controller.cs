using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [SerializeField] Slider energySlider;
    [SerializeField] Slider bladderSlider;

    [SerializeField] CharacterManager characterManager;

    private void Awake()
    {
        
        if (characterManager == null)
            characterManager = GetComponent<CharacterManager>() ?? FindObjectOfType<CharacterManager>();

        if (characterManager == null)
            Debug.LogError("UIController: CharacterManager reference not found. Assign it in the Inspector or add CharacterManager to the scene.");

        Debug.Log("UI Controller Awake");
    }

    private void Update()
    {
        if (characterManager == null)
            return; // avoid NullReferenceException

        energySlider.value = characterManager.energyLevel / characterManager.max;
        bladderSlider.value = characterManager.bladderLevel / characterManager.max;
    }
}