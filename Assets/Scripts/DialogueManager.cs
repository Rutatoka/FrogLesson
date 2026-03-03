using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    [Header("GameObject")]
    public MainPlayer Player;
    public GameObject panelDialogue;
    public GameObject buttonSpeak;
    public GameObject portalWin;
    public GameObject appleApear;
    public TMP_Text dialog;
    [Header("Numbers")]
    public string[] message;
    public bool dialogStart = false;
    public bool isAppleGiven = false;
    private int score;
    private int maxScore;
    void Start()
    {
        panelDialogue.SetActive(false);
    }
    private void Update()
    {
        maxScore = Player.GetComponent<MainPlayer>().maxScore;
        score = Player.GetComponent<MainPlayer>()._score;
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            buttonSpeak.SetActive(true);
            if (Input.GetKey(KeyCode.E))
            {
                buttonSpeak.SetActive(false);
                if (score >= maxScore)
                {
                    AppearSentence(1);
                }
                if (score < maxScore)
                {
                    AppearSentence(0);
                }             
            }
            if (Input.GetKey(KeyCode.F)&& score >= maxScore)
            {
                portalWin.SetActive(true);
                AppearSentence(2);
                isAppleGiven = true;
                appleApear.SetActive(true);
                Player.PlusScore(-score);
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        buttonSpeak.SetActive(false);
        panelDialogue.SetActive(false);
        dialog.text = "";
        dialogStart = false;
    }
    public void AppearSentence(int idSentence)
    {
        dialogStart = true;
        panelDialogue.SetActive(true);
        dialog.text = message[idSentence];
    }
}
