using UnityEngine;
//using TMPro;

public class ScoreCounter : MonoBehaviour
{
    //public TMP_Text text;
   // public GameObject panel;
   // [SerializeField] float b = 4f;
    private int score;
    [SerializeField] int maxValue = 5;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("ground"))
        {
            score++;
            Debug.Log(score);
         //   text.text = score.ToString();           
            if (score == maxValue)
            {
                // panel.SetActive(true);
                Debug.Log("you win");
                Time.timeScale = 0;
            }
        }
    }
   
}
