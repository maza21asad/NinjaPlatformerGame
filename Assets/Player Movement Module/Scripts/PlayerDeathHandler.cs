using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDeathHandler : MonoBehaviour
{
    [Header("Fall Death Settings")]
    public float fallThresholdY = -10f;
    public Transform respawnPoint;

    [Header("General Settings")]
    public float respawnDelay = 1f;

    [Header("Death Animation")]
    public Animator animator; 
    public string deathAnimationTrigger = "Dead"; 

    private Rigidbody2D rb;
    private PlayerMovement movementScript;
    private bool isDead = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movementScript = GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        FallDeath();
        CheckXRange();
    }

    void FallDeath()
    {
        if(transform.position.y < fallThresholdY && !isDead)
        {
            StartCoroutine(RespawnAfterDelay(respawnDelay));
        }
    }

    void CheckXRange()
    {
        if (transform.position.x < -30f || transform.position.x > 110f)
        {
            StartCoroutine(RespawnAfterDelay(respawnDelay));
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Spike") && !isDead)
        {
            StartCoroutine(HandleDeath());
        }
    }

    IEnumerator HandleDeath()
    {
        isDead = true;

        if (movementScript != null) movementScript.enabled = false;

        rb.velocity = Vector2.zero;
        rb.isKinematic = true;

        if (animator != null)
        {
            animator.SetTrigger(deathAnimationTrigger);
        }

        yield return new WaitForSeconds(1f);

        transform.position = respawnPoint.position;
        rb.isKinematic = false;
        //transform.position = respawnPoint.position;
        if (movementScript != null) movementScript.enabled = true;

        isDead = false;
    }

    IEnumerator RespawnAfterDelay (float delay)
    {
        isDead = true;
        rb.velocity = Vector3.zero;

        yield return new WaitForSeconds(delay);
        transform.position = respawnPoint.position;
        isDead = false;
    }
}
