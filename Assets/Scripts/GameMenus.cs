using UnityEngine;
using System;
using UnityEngine.SceneManagement;


public class GameMenus : MonoBehaviour
{
    [Header("Pause Menu")]
    [SerializeField]
    private GameObject resumeButton;
    [SerializeField]
    private GameObject settingsButton;
    [SerializeField]
    private GameObject menuButton;
    [SerializeField] 
    private GameObject xButton;
    [SerializeField] 
    private GameObject buttonBorder;
    [SerializeField]
    private GameObject background;
    [SerializeField]
    private GameObject buttonBackground1;
    [SerializeField]
    private GameObject buttonBackground2;
    [SerializeField]
    private GameObject buttonBackground3;
    [SerializeField]
    private GameObject hintMenu;

    public static bool isGamePaused;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //pause menu elements
        isGamePaused = false;
        resumeButton.SetActive(false);
        settingsButton.SetActive(false);
        menuButton.SetActive(false);
        background.SetActive(false);
        buttonBackground1.SetActive(false);
        buttonBackground2.SetActive(false);
        buttonBackground3.SetActive(false);
        background.SetActive(false);
        buttonBorder.SetActive(false);
        xButton.SetActive(false);
        hintMenu.SetActive(false);


    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if(!isGamePaused)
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
        resumeButton.SetActive(true);
        settingsButton.SetActive(true);
        menuButton.SetActive(true);
        background.SetActive(true);
        buttonBackground1.SetActive(true);
        buttonBackground2.SetActive(true);
        buttonBackground3.SetActive(true);
        background.SetActive(true);
        buttonBorder.SetActive(true);
        xButton.SetActive(true);



    }

    public void ResumeGame()
    {
        isGamePaused = false;
        resumeButton.SetActive(false);
        settingsButton.SetActive(false);
        menuButton.SetActive(false);
        background.SetActive(false);
        buttonBackground1.SetActive(false);
        buttonBackground2.SetActive(false);
        buttonBackground3.SetActive(false);
        background.SetActive(false);
        buttonBorder.SetActive(false);
        xButton.SetActive(false);
        hintMenu.SetActive(false);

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
}
