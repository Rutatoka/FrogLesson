using UnityEngine;

public class enemy : MonoBehaviour
{
    public GameObject EffectEnemyDestroy;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("ground") || collision.CompareTag("deadLand"))
        {
            Destroy(gameObject);
        }
        if (collision.CompareTag("Player"))
        {                       
            Destroy(gameObject);         
            Instantiate(EffectEnemyDestroy, transform.position, Quaternion.identity);
           // Destroy(EffectEnemyDestroy);
        }
    }  
}
