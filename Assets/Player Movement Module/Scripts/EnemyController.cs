using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Patrol Settings")]
    public float patrolRange = 3f;
    public float patrolSpeed = 2f;

    [Header("Follow Settings")]
    public float detectionRange = 5f;
    public float followSpeed = 3f;

    [Header("References")]
    public Transform player;

    //[Header("Ground Check")]
    //public Transform groundCheck;
    //public float checkRadius = 0.2f;
    //public LayerMask groundLayer;

    //private bool isGrounded;

    private Vector3 startPosition;
    private bool movingRight = true;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        startPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(transform.position, player.position) <= detectionRange)
        {
            FollowPlayer();
        }
        else
        {
            Patrol();
        }

        //isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);

        //if (isGrounded)
        //{
        //    if (Vector3.Distance(transform.position, player.position) <= detectionRange)
        //        FollowPlayer();
        //    else
        //        Patrol();
        //}
    }

    void Patrol()
    {
        //float xOffset = movingRight ? patrolSpeed : -patrolSpeed;
        //transform.Translate(Vector2.right * xOffset * Time.deltaTime);

        //if (Vector3.Distance(startPosition, transform.position) >= patrolRange)
        //{
        //    movingRight = !movingRight;
        //    Flip();
        //}

        float moveDirection = movingRight ? 1f : -1f;
        rb.velocity = new Vector2(moveDirection * patrolSpeed, rb.velocity.y);

        if (Vector3.Distance(startPosition, transform.position) >= patrolRange)
        {
            movingRight = !movingRight;
            Flip();
        }
    }

    void FollowPlayer()
    {
        //transform.position = Vector3.MoveTowards(
        //    transform.position,
        //    player.position,
        //    followSpeed * Time.deltaTime
        //);

        //if ((player.position.x > transform.position.x && !movingRight) ||
        //    (player.position.x < transform.position.x && movingRight))
        //{
        //    movingRight = !movingRight;
        //    Flip();
        //}


        float moveDir = movingRight ? 1 : -1;
        rb.velocity = new Vector2(moveDir * patrolSpeed, rb.velocity.y);

        if (Vector3.Distance(startPosition, transform.position) >= patrolRange)
        {
            movingRight = !movingRight;
            Flip();
        }
    }

    void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Instead of destroying, disable and return to pool
            //gameObject.SetActive(false);
            //ObjectPooler.Instance.ReturnToPool("Enemy", gameObject);
            Destroy(gameObject);
        }
    }
}
