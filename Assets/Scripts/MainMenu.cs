using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Main Menu")]
    [SerializeField] private GameObject mainMenu;
    [Header("Settings Menu")]
    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private GameObject background;

    public void Start()
    {
        mainMenu.SetActive(true);
        settingsMenu.SetActive(false);
        background.SetActive(false);
    }
    public void PlayGame()
    {
        SceneManager.LoadScene("Family One"); // Opens Game Scene
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void OpenSettings()
    {
        mainMenu.SetActive(false);
        background.SetActive(true);
        settingsMenu.SetActive(true);
    }
    public void CloseSettings()
    {
        settingsMenu.SetActive(false);
        background.SetActive(false);
        mainMenu.SetActive(true);
    }
}