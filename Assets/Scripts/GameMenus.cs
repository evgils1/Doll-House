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

    [Header("Quest Log")]
    [SerializeField] 
    private GameObject questTitle;
    [SerializeField] 
    private GameObject questBackground;
    [SerializeField]
    private GameObject closeButton;

    [Header("Game UI")]
    [SerializeField]
    private GameObject crosshair;
    [SerializeField]
    private GameObject hotbar;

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

        //quest log elements
        questTitle.SetActive(false);
        questBackground.SetActive(false);
        closeButton.SetActive(false);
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
        
        if(Input.GetKeyDown(KeyCode.Q))
        {
            QuestLogLoad();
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

        //disable game UI
        crosshair.SetActive(false);


    }

    public void ResumeGame()
    {
        resumeButton.SetActive(false);
        settingsButton.SetActive(false);
        menuButton.SetActive(false);
        title.SetActive(false);
        isGamePaused = false;
        background.SetActive(false);

        crosshair.SetActive(true);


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
        
    
    public void QuestLogLoad()
    {
        Debug.Log("Open Quest");
        questTitle.SetActive(true);
        questBackground.SetActive(true);
        closeButton.SetActive(true);

        crosshair.SetActive(false);
        hotbar.SetActive(false);
        isGamePaused = true;

    }

    public void CloseQuest()
    {
        Debug.Log("Close Quest");
        questTitle.SetActive(false);
        questBackground.SetActive(false);
        closeButton.SetActive(false);

        crosshair.SetActive(true);
        hotbar.SetActive(true);
        isGamePaused = false;
    }
}
