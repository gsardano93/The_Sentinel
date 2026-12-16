using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement Instance;
    [SerializeField] Animator bodyAnimator;
    [SerializeField] Animator headAnimator;

    Rigidbody2D rb;
    [SerializeField] Transform feetTransform;
    [SerializeField] float groundCheck;
    [SerializeField] float wallLineCheck;
    bool isGrounded;
    bool isCrouched;
    bool isInAnEncounter;
    Vector2 minBoundary;
    Vector2 maxBoundary;
    private bool hasDetectedWall;

    [SerializeField] float speed = 10f;
    [SerializeField] float jumpSpeed = 10f;
    [SerializeField] LayerMask whatIsGround;
    PlayerController inputActions;
    bool canMove = true;
    public enum HeadPosition
    {
        lookUp,
        lookDown,
        lookStraight
    }
    HeadPosition headPosition;
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        rb = GetComponent<Rigidbody2D>();
        inputActions = new PlayerController();
        inputActions.Player.Jump.performed += _ => Jump();
        headPosition = HeadPosition.lookStraight;
    }
    private void OnEnable()
    {
        inputActions.Enable();
    }
    private void OnDestroy()
    {
        inputActions.Dispose();
    }

    void Update()
    {
        HorizontalMovement();
        HeadMovement();
        CollisionDetection();
        AnimatorController();
        Crouch();
    }

    void AnimatorController()
    {
        // Run animations
        if (rb.velocity.x != 0)
            if (rb.velocity.y == 0)
                bodyAnimator.SetBool("IsRunning", true);
            else
                bodyAnimator.SetBool("IsRunning", false);
        else
            bodyAnimator.SetBool("IsRunning", false);

        //Head animations
        headAnimator.SetBool("IsLookingUp", headPosition == HeadPosition.lookUp);
        headAnimator.SetBool("IsLookingDown", headPosition == HeadPosition.lookDown);

        //Fall animations
        bodyAnimator.SetFloat("VerticalVelocity", rb.velocity.y);

        //Crouch animations
        bodyAnimator.SetBool("IsCrouched", isCrouched);
    }
    private void HorizontalMovement()
    {
        if (!canMove) return;
        if (isCrouched) return;
        Vector2 movement = inputActions.Player.Movement.ReadValue<Vector2>();
        float horSpeed;
        if (!hasDetectedWall)
            horSpeed = movement.x * speed;
        else
            horSpeed = 0;
        rb.velocity = new Vector2(horSpeed, rb.velocity.y);
        //Flip the character
        if (movement.x > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (movement.x < 0)
            transform.localScale = new Vector3(-1, 1, 1);

        if (isInAnEncounter)
        {
            Vector2 newPos = new Vector2();
            newPos.x = Mathf.Clamp(transform.position.x, minBoundary.x, maxBoundary.x);
            // newPos.y = Mathf.Clamp(transform.position.y, minBoundary.y, maxBoundary.y);
            newPos.y = transform.position.y;
            transform.position = newPos;
        }
    }

    public void SetIsInAnEncounter(bool isInAnEncounter, Vector2 minBoundary, Vector2 maxBoundary)
    {
        this.isInAnEncounter = isInAnEncounter;
        this.minBoundary = minBoundary;
        this.maxBoundary = maxBoundary;
    }

    void HeadMovement()
    {
        if (!canMove) return;
        if (!canMove) headPosition = HeadPosition.lookStraight;
        Vector2 movement = inputActions.Player.Movement.ReadValue<Vector2>();
        if (movement.y > 0)
            headPosition = HeadPosition.lookUp;
        else if (movement.y < 0)
        {
            if (!isGrounded)
                headPosition = HeadPosition.lookDown;
            else
                headPosition = HeadPosition.lookStraight;
        }
        else if (movement.y == 0)
            headPosition = HeadPosition.lookStraight;
    }
    void Crouch()
    {
        if (!canMove) return;
        Animator armsAnimator = GetComponentInChildren<PlayerAttack>().GetAnimator();
        if (armsAnimator == null) return;
        BoxCollider2D collider2D = GetComponent<BoxCollider2D>();

        Vector2 movement = inputActions.Player.Movement.ReadValue<Vector2>();
        if (movement.y < 0)
        {
            if (isGrounded)
            {
                collider2D.offset = new Vector2(collider2D.offset.x, -0.45f);
                collider2D.size = new Vector2(collider2D.size.x, 1.6f);
                headAnimator.transform.localPosition = new Vector2(0, -0.7f);
                armsAnimator.transform.localPosition = new Vector2(0, -0.35f);
                isCrouched = true;
                rb.velocity = Vector2.zero;
            }
        }
        else
        {
            collider2D.offset = new Vector2(collider2D.offset.x, -0.1f);
            collider2D.size = new Vector2(collider2D.size.x, 2.3f);
            headAnimator.transform.localPosition = new Vector2(0, 0);
            armsAnimator.transform.localPosition = new Vector2(0, 0);
            isCrouched = false;
        }

    }

    void Jump()
    {
        if (!canMove) return;
        if (isCrouched) return;
        if (isGrounded)
        {
            AudioManager.Instance.PlayJump();
            rb.velocity = new Vector2(rb.velocity.x, jumpSpeed);
        }
    }
    void CollisionDetection()
    {
        isGrounded = Physics2D.Raycast(feetTransform.position, Vector2.down, groundCheck, whatIsGround);
        hasDetectedWall = Physics2D.Raycast(transform.position, Vector2.right * transform.localScale.x, wallLineCheck, whatIsGround);
    }

    public void SetCanMove(bool enable)
    {
        if (enable == false)
            if (rb != null)
                rb.velocity = Vector2.zero;
        canMove = enable;
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, new Vector2(transform.position.x + wallLineCheck, transform.position.y));
        Gizmos.DrawLine(feetTransform.position, new Vector2(feetTransform.position.x, feetTransform.position.y - groundCheck));
    }
    public HeadPosition GetHeadPosition()
    {
        return headPosition;
    }
}
