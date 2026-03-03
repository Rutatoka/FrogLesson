using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MainMenuManager : MonoBehaviour
{
    [SerializeField] GameObject panelCreators;
    private void Start()
    {
        Time.timeScale = 1f;
    }
    public void Exit()
    {
        Application.Quit();
        Debug.Log("quit");
    }
    public void ButtonCreators()
    {
        panelCreators.SetActive(true);
    }
    public void ExitCreators()
    {
        panelCreators.SetActive(false);
    }
    public void StarttLvl1()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }
}
