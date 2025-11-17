using UnityEngine;

public class EnemyMovemant : MonoBehaviour
{
    [SerializeField] float moveSpeed = 1f;
    Rigidbody2D myRigidbody;
    BoxCollider2D myBoxCollider;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        myBoxCollider = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        Run();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            moveSpeed = -moveSpeed;
            transform.localScale = new Vector2(-Mathf.Sign(myRigidbody.linearVelocity.x), 1f); // flip sprite
        }
    }
    
    void Run()
    {
        myRigidbody.linearVelocity = new Vector2(moveSpeed, 0f);
    }
}
