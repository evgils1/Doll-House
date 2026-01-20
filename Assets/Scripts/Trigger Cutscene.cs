using System.Collections;
using UnityEngine;

public class TriggerCutscene : MonoBehaviour
{
    public GameObject cutsceneCamera;
    public Camera cutSceneCam;
    public Camera mainCam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cutsceneCamera.SetActive(true);
        cutSceneCam.enabled = true;
        mainCam.enabled = false;
        StartCoroutine(FinishCut());
    }

    IEnumerator FinishCut()
    {
        yield return new WaitForSeconds(6);
        cutsceneCamera.SetActive(false);
        cutSceneCam.enabled = false;
        mainCam.enabled = true;
    }

}
