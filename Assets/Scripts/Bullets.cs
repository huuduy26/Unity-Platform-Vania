using UnityEngine;

public class Bullets : MonoBehaviour
{
    [SerializeField] float bulletSpeed = 20f;

    Rigidbody2D myRidgibody;
    PlayerMovement player;

    float xSpeed = 0;

    void Start()
    {
        myRidgibody = GetComponent<Rigidbody2D>();
        player = FindFirstObjectByType<PlayerMovement>();
        xSpeed = player.transform.localScale.x; // xac dinh huong cua dan theo player
    }

    void Update()
    {
        myRidgibody.linearVelocity = new Vector2(xSpeed * bulletSpeed, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Destroy(other.gameObject);
        }
        Destroy(gameObject); // gameobject o day la toan bo cai prefabs bullet
    }
    
    void OnCollisionEnter2D(Collision2D coll)
    {
        Destroy(gameObject, 1f);
    }
}
