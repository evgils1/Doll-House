using System.Collections;
using UnityEngine;

public class TriggerCutscene : MonoBehaviour
{
    public GameObject cutsceneCamera;
    public Camera cutSceneCam;
    public Camera mainCam;
    public GameObject UI;
    public GameObject challenge;
    public GameObject winWindow;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cutsceneCamera.SetActive(true);
        cutSceneCam.enabled = true;
        mainCam.enabled = false;
        winWindow.SetActive(false);
        challenge.SetActive(false);
        UI.SetActive(false);
        StartCoroutine(FinishCut());
    }

    IEnumerator FinishCut()
    {
        yield return new WaitForSeconds(6);
        cutsceneCamera.SetActive(false);
        cutSceneCam.enabled = false;
        mainCam.enabled = true;
        
        UI.SetActive(true);
        Debug.Log("Cutscene Finished");
        challenge.SetActive(true);

    }

}
