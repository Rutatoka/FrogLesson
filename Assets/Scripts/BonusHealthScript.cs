using UnityEngine;

public class BonusHealthScript : MonoBehaviour
{
    public GameObject EffectHealth;
    private void OnTriggerEnter2D(Collider2D collision)
    {      
        if (collision.CompareTag("ground") || collision.CompareTag("deadLand"))
        {
            Destroy(gameObject);
        }

        if (collision.CompareTag("Player"))
        {
            Instantiate(EffectHealth, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
