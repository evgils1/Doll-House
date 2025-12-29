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
    private GameObject title;
    [SerializeField]
    private GameObject background;
    [SerializeField]
    private GameObject buttonBackground1;
    [SerializeField]
    private GameObject buttonBackground2;
    [SerializeField]
    private GameObject buttonBackground3;

    public static bool isGamePaused;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //pause menu elements
        isGamePaused = false;
        resumeButton.SetActive(false);
        settingsButton.SetActive(false);
        menuButton.SetActive(false);
        title.SetActive(false);
        background.SetActive(false);
        buttonBackground1.SetActive(false);
        buttonBackground2.SetActive(false);
        buttonBackground3.SetActive(false);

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
        title.SetActive(true);
        background.SetActive(true);
        buttonBackground1.SetActive(true);
        buttonBackground2.SetActive(true);
        buttonBackground3.SetActive(true);



    }

    public void ResumeGame()
    {
        resumeButton.SetActive(false);
        settingsButton.SetActive(false);
        menuButton.SetActive(false);
        title.SetActive(false);
        isGamePaused = false;
        background.SetActive(false);
        buttonBackground1.SetActive(false);
        buttonBackground2.SetActive(false);
        buttonBackground3.SetActive(false);
    }

    public void MainMenu()
    {
        //should add a Save and quit pop up?
        SceneManager.LoadScene("Menu");
    }

    public bool PauseCheck()
    {
        return isGamePaused;
    }
        
}
