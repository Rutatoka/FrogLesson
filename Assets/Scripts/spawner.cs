using UnityEngine;
public class spawner : MonoBehaviour
{
    public GameObject spawnItemEnemy;
    public GameObject spawnItemBonus;
    public GameObject spawnItemHeal; 
    private float _randPositionX;
    private Vector2 _positionSpawn; 
    public float _spawnTime;
    private float _nextSpawn = 0f;
    private int randomItem;
    void Update()
    {
        if (Time.time > _nextSpawn)
        {
            _nextSpawn = Time.time + _spawnTime;
            _randPositionX = Random.Range(-48f, 48f);
            _positionSpawn = new Vector2(_randPositionX, transform.position.y);
            randomItem = Random.Range(1, 10);
            if (randomItem < 6 && randomItem > 1) //1-6,7-9,9==10
            {
                Instantiate(spawnItemEnemy, _positionSpawn, Quaternion.identity);
            }
            if (randomItem < 9 && randomItem > 7)
            {
                Instantiate(spawnItemBonus, _positionSpawn, Quaternion.identity);
            }
            if (randomItem >= 9 )
            {
                Instantiate(spawnItemHeal, _positionSpawn, Quaternion.identity);
            }
        }
    }
}
  

