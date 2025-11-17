using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float jumpSpeed = 20f;
    [SerializeField] float climbSpeed = 5f;
    [SerializeField] GameObject bullet;  // gameobject o day la toan bo cai prefabs bullet
    [SerializeField] Transform gun;

    Vector2 moveInput;
    Rigidbody2D myRigidbody;
    Animator myAnimator;
    BoxCollider2D myBoxCollider;
    CapsuleCollider2D myBodyCollider;
    SpriteRenderer mySpriteRenderer;

    bool isAlive = true;
    float gravityScaleAtStart;

    void Start() 
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        myBoxCollider = GetComponent<BoxCollider2D>(); // myfeetcollider
        myBodyCollider = GetComponent<CapsuleCollider2D>();
        gravityScaleAtStart = myRigidbody.gravityScale;
        mySpriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!isAlive){ return; }
        Run();
        FlipSprite();
        ClimbLadder();
        Die();
    }

    void OnMove(InputValue value) // ham dac biet cua move
    { 
        if (!isAlive){ return; }
        moveInput = value.Get<Vector2>();
        //print(moveInput);
    }

    void Run() // chay, animation chay
    {
        Vector2 playerVelocity = new Vector2(moveInput.x * moveSpeed, myRigidbody.linearVelocity.y);
        myRigidbody.linearVelocity = playerVelocity;

        bool hasHorizontalSpeed = Mathf.Abs(myRigidbody.linearVelocity.x) > Mathf.Epsilon;
        myAnimator.SetBool("isRunning", hasHorizontalSpeed);
    }

    void FlipSprite() // lat mat
    {
        bool hasHorizontalSpeed = Mathf.Abs(myRigidbody.linearVelocity.x) > Mathf.Epsilon;
        if (hasHorizontalSpeed)
        {
            transform.localScale = new Vector2(Mathf.Sign(myRigidbody.linearVelocity.x), 1f);
        }
    }

    void OnJump(InputValue value) // ham dac biet cua move
    {
        if (!isAlive){ return; }
        if (value.isPressed && myBoxCollider.IsTouchingLayers(LayerMask.GetMask("Ground")))
        {
            myRigidbody.linearVelocity += new Vector2(0f, jumpSpeed);
        }

    }

    void ClimbLadder() // leo cau thang, animation khi leo, khong co ani khi dung, khi leo ko bi tut
    {
        if (!myBoxCollider.IsTouchingLayers(LayerMask.GetMask("Ladder")))
        {
            myRigidbody.gravityScale = gravityScaleAtStart;
            myAnimator.SetBool("isClimbing", false);
            return;
        }
        Vector2 climbVelocity = new Vector2(myRigidbody.linearVelocity.x, moveInput.y * climbSpeed);
        myRigidbody.linearVelocity = climbVelocity;
        myRigidbody.gravityScale = 0f;
        bool hasVerticalSpeed = Mathf.Abs(myRigidbody.linearVelocity.y) > Mathf.Epsilon;
        myAnimator.SetBool("isClimbing", hasVerticalSpeed);
    }

    void DeadAnimation() // vang ra
    {
        myAnimator.SetTrigger("Dying");
        mySpriteRenderer.color = Color.red;
        myRigidbody.linearVelocity = new Vector2(10f, 20f);
    }

    void OnAttack(InputValue value)
    {
        if (!isAlive){ return; }
        Instantiate(bullet, gun.position, transform.rotation);
    }

    void Die()
    {
        if (myBodyCollider.IsTouchingLayers(LayerMask.GetMask("Enemies", "Hazards")))
        {
            isAlive = false;
            DeadAnimation();
        }
    }

    void OnCollisionEnter2D(Collision2D other) { // nam im khi cham dat
        if (!isAlive && other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        { 
            myRigidbody.bodyType = RigidbodyType2D.Kinematic;
            myRigidbody.linearVelocity = Vector2.zero;
            FindAnyObjectByType<GameSession>().ProcessPlayerDeath();
            //myRigidbody.gravityScale = 0f;
        }                
    }
}
