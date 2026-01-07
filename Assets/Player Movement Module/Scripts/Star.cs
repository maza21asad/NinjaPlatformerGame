using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Star : MonoBehaviour
{
    private Transform player;
    private Rigidbody2D rb;
    private float direction;
    private float returnDelay;
    private float rotationSpeed;
    private bool returning = false;

    public void Initialize(Transform playerTransform, float throwDirection, float delay, float rotation)
    {
        player = playerTransform;
        direction = throwDirection;
        returnDelay = delay;
        rotationSpeed = rotation;

        rb = GetComponent<Rigidbody2D>();
        Invoke(nameof(StartReturning), returnDelay);
    }

    // Update is called once per frame
    void Update()
    {
        // Spin effect
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);

        if (returning && player != null)
        {
            Vector2 directionToPlayer = (player.position - transform.position).normalized;
            rb.velocity = directionToPlayer * Mathf.Abs(rb.velocity.x);
        }
    }

    private void StartReturning()
    {
        returning = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (returning && collision.CompareTag("Player"))
        {
            Destroy(gameObject); // Return to player
        }
    }
}
