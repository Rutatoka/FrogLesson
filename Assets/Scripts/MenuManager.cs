using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuManager : MonoBehaviour
{
    public GameObject panelPause;
    public GameObject panelWin;
    public GameObject buttonPause;
    private bool isPause = false;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPause)
            {
                isPause = false;
                Continue();
                buttonPause.SetActive(true);
            }
            else
            {
                isPause = true;
                PauseButton();
                buttonPause.SetActive(false);
            }
        }
    }
    
    public void ExitMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }
    public void PauseButton()
    {      
        panelPause.SetActive(true);
        Time.timeScale = 0f;
    }
    public void Continue()
    {      
        Time.timeScale = 1f;
        panelPause.SetActive(false);      
    }
}
