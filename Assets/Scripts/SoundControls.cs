using UnityEngine;
using UnityEngine.UI;

public class SoundControls : MonoBehaviour
{
    [Header("Audio Sliders")]
    [SerializeField] private Slider systemSlider;
    [SerializeField] private Slider musicSound;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource systemSound;
    [SerializeField] private AudioSource music;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(!PlayerPrefs.HasKey("SystemSound") && !PlayerPrefs.HasKey("MusicSound"))
        {
            PlayerPrefs.SetFloat("SystemSound", 1f);
            PlayerPrefs.SetFloat("MusicSound", 1f);
        }
        else
        {
            Load();

        }
    }

    public void AdjustSystemSound()
    {
        systemSound.volume = systemSlider.value;
        Save();
    }
    public void AdjustMusicSound()
    {
        music.volume = musicSound.value;
        Save();
    }

    private void Load()
    {
        systemSlider.value = PlayerPrefs.GetFloat("SystemSound");
        musicSound.value = PlayerPrefs.GetFloat("MusicSound");
    }

    private void Save()
    {
        PlayerPrefs.SetFloat("SystemSound", systemSlider.value);
        PlayerPrefs.SetFloat("MusicSound", musicSound.value);
    }
}
