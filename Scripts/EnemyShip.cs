using UnityEngine;

public class EnemyShip : MonoBehaviour
{
    public float shipspeed = 1f;

    void Update()
    {
        transform.Translate(Vector3.down * shipspeed * Time.deltaTime);

        
        if (transform.position.y < -10f)
        {
            Destroy(gameObject);
        }
    }

   
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Destroy(gameObject); 
        }
    }
}

