using UnityEngine;
using System;
using UnityEngine.SceneManagement;


public class GameMenus : MonoBehaviour
{
    [SerializeField]
    private GameObject background;
    [Header("Pause Menu")]
    [SerializeField]
    private GameObject pauseMenu;
    [Header("Hint Menu")]
    [SerializeField]
    private GameObject hintMenu;
    [Header("Settings Menu")]
    [SerializeField] 
     private GameObject settingsMenu;
    [Header("Challenge Menu")]
    [SerializeField]
    private GameObject challengeMenu;
    

    public static bool isGamePaused;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //pause menu elements
        isGamePaused = false;
        pauseMenu.SetActive(false);
        hintMenu.SetActive(false);
        settingsMenu.SetActive(false);
        background.SetActive(false);


    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Escape Key Pressed");
            if (!isGamePaused)
            {
                TriggerPause();
            }
            else
            {
                ResumeGame();
            }
            
        }

        
    }
    public void TriggerPause()
    {
        isGamePaused = true;
        Debug.Log("Pause Menu");
        pauseMenu.SetActive(true);
        background.SetActive(true);



    }

    public void ResumeGame()
    {
        isGamePaused = false;
        background.SetActive(false);
        pauseMenu.SetActive(false);
        hintMenu.SetActive(false);
        settingsMenu.SetActive(false);

    }

    public void MainMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public bool PauseCheck()
    {
        return isGamePaused;
    }
    
    public void HelpPage()
    {
        isGamePaused = true;
        background.SetActive(true);
        hintMenu.SetActive(true);
    }
    
    public void SettingsPage()
    {
        pauseMenu.SetActive(false);
        background.SetActive(true);
        settingsMenu.SetActive(true);
    }

    public void AcceptChallenge()
    {
        pauseMenu.SetActive(false);
        background.SetActive(false);    
        challengeMenu.SetActive(false);
        isGamePaused = false;
        settingsMenu.SetActive(false);
        hintMenu.SetActive(false);
    }
}
