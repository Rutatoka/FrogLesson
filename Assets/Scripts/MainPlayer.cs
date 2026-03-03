using UnityEngine;
using TMPro;
public class MainPlayer : MonoBehaviour
{
    [Header("Text")]
    public TMP_Text scoreDisplay;
    public TMP_Text scoreDisplayPanel;
    public TMP_Text healthDisplay;
    [Header("Panels")]
    public GameObject panelDeath;
    public GameObject panelWin;
    public DialogueManager dialogue;
    public GameObject EffectDeathPlayer;
    [Header("Numbers")]
    public bool isAppleGiven;
    public int _score = 0;
    public int maxScore;
    public int _health;
    public int _maxHealth;
    private void Awake()
    {
        _health = _maxHealth;
        Time.timeScale = 1f; 
        panelDeath.SetActive(false);
        scoreDisplay.text = "Score:" + _score;
        healthDisplay.text = "Health:" + _health;
    }
    public void ChangeHealth(int healthValue)
    {       
         _health += healthValue;
         healthDisplay.text = "Health:" + _health;
         if (_health <= 0)
         {
           DeathPlayer();
         }       
    }
    public void PlusScore(int scoreValue)
    {
        _score += scoreValue;
        scoreDisplay.text = "Score:" + _score;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("enemy"))
        {
            ChangeHealth(-1);            
        }
        if (collision.CompareTag("bonus"))
        {
            PlusScore(+1);
        }
        if (collision.CompareTag("deadLand"))
        {
            DeathPlayer();
        }
        if (collision.CompareTag("GateWin"))
        {           
            if (isAppleGiven)
            {
                WinPlayer();
            }
        }
        if (collision.CompareTag("heal"))
        {
            if (_health<_maxHealth)
            {
                ChangeHealth(+1);
            }          
        }
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("NPC"))
        {        
            isAppleGiven = dialogue.GetComponent<DialogueManager>().isAppleGiven;
        }
    }
    public void DeathPlayer()
    {
        panelDeath.SetActive(true);
        gameObject.SetActive(false);
        Time.timeScale = 0.01f;      
    } 
    public void WinPlayer()
    {
        gameObject.SetActive(false);
        panelWin.SetActive(true);     
        Time.timeScale = 0.01f;
    }

}
