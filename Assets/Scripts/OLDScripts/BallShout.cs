using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BallShout : MonoBehaviour
{
    private Rigidbody2D _rb;
    private float punchStrenght = 10f;
    public TMP_Text text;
    [SerializeField] GameObject panel;
    [SerializeField] int winnerCount = 10;
    private int score;
    private int ballCount = 2;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Gate"))
        {
            score+= ballCount;
            text.text = score.ToString();
            if (score == winnerCount)
            {
                panel.SetActive(true);
                Time.timeScale = 0;
            }
        }
        
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            Debug.Log("ffff");
            _rb.velocity = new Vector2(_rb.velocity.x * punchStrenght, _rb.velocity.y);
        }
    }

}
