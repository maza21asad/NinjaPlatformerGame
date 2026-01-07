using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement Instance;

    [Header("Movement Settings")]
    public float movementSpeed = 5f;

    [Header("Joystick Settings")]
    public bool useJoystick = false;
    public Joystick joystick;

    [Header("Jump Settings")]
    public float jumpForce = 5f;
    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;
    public Button jumpButton;

    [Header("Ground Check Settings")]
    public Vector2 groundBoxSize;
    public float castDistance;
    public LayerMask groundLayer;

    //private bool isGrounded = false;
    private Rigidbody2D rb;
    private Animator animator;
    private bool isFacingRight = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (jumpButton != null)
            jumpButton.onClick.AddListener(ButtonJump);
    }

    // Update is called once per frame
    void Update()
    {
        PlayerMove();
        Jump();
        UpdateAnimations();
    }

    public void PlayerMove()
    {
        float horizontalInput = 0f;
        if (useJoystick && joystick != null)
        {
            horizontalInput = joystick.Horizontal;
        }
        else
        {
            horizontalInput = Input.GetAxisRaw("Horizontal");
        }
        //Vector2 moveDirection = new Vector2(horizontalInput, 0f);
        //moveDirection.Normalize();
        //transform.Translate(moveDirection * movementSpeed * Time.deltaTime);

        rb.velocity = new Vector2(horizontalInput *  movementSpeed, rb.velocity.y);
        animator.SetFloat("xVelocity", Math.Abs(rb.velocity.x));

        if (horizontalInput > 0 && !isFacingRight)
            Flip();
        else if (horizontalInput < 0 && isFacingRight)
            Flip();
    }

    public float RigidbodyVelocityX()
    {
        return rb.velocity.x;
    }

    public void Jump()
    {
        if ((Input.GetButtonDown("Jump") /*|| (useJoystick && joystick.Vertical > 0.5f)*/) && /*isGrounded*/ IsGrounded())
        {
            //rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            //isGrounded = false;
            PerformJump();
        }
        else if (rb.velocity.y < 0)
        {
            rb.gravityScale = fallMultiplier;
        }
        else if (rb.velocity.y > 0 && !Input.GetButton("Jump"))
        {
            rb.gravityScale = lowJumpMultiplier;
        }
        else
        {
            rb.gravityScale = 1f;
        }
    }

    public void ButtonJump()
    {
        if (/*isGrounded*/IsGrounded())
        {
            PerformJump();
        }
    }

    public void PerformJump()
    {
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        //isGrounded = false;
        IsGrounded();
    }

    void UpdateAnimations()
    {
        animator.SetFloat("yVelocity", rb.velocity.y);

        if (/*isGrounded*/IsGrounded())
        {
            animator.SetBool("isJumping", false);
            animator.SetBool("isFalling", false);
        }
        else
        {
            if (rb.velocity.y > 0.1f)
            {
                animator.SetBool("isJumping", true);
                animator.SetBool("isFalling", false);

            }
            else if (rb.velocity.y < -0.1f)
            {
                animator.SetBool("isJumping", false);   
                animator.SetBool("isFalling", true);
            }
        }
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

    public bool IsFacingRight()
    {
        return isFacingRight;
    }

    public bool IsGrounded()
    {
        if (Physics2D.BoxCast(transform.position, groundBoxSize, 0, -transform.up, castDistance, groundLayer))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position - transform.up * castDistance, groundBoxSize);
    }

    //void OnCollisionEnter2D(Collision2D collision)
    //{
    //    if (collision.gameObject.layer == 7)
    //    {
    //        isGrounded = true;
    //    }
    //}

    //void OnCollisionExit2D(Collision2D collision)
    //{
    //    if (collision.gameObject.layer == 7)
    //    {
    //        isGrounded = false;
    //    }
    //}
}
