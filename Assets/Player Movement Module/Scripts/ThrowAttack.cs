using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ThrowAttack : MonoBehaviour
{
    private Animator animator;
    private PlayerMovement playerMovement;

    [Header("Settings")]
    public Transform throwPoint;
    public string projectilePoolTag = "Projectile";
    public float throwForceX = 3f;
    public float throwForceY = 0.5f;
    public float projectileDestroyTime = 1f;
    public float throwDelay = 0.1f;

    [Header("Stone Attack Cool Down Settings")]
    public bool canThrow = true;
    public float throwCooldown = 0.5f;

    [Header("Attack Button Settings")]
    public bool useThrowButton = true;
    public Button throwButton;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();

        if (useThrowButton && throwButton != null)
            throwButton.onClick.AddListener(() => StartCoroutine(PerformThrow()));
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            StartCoroutine(PerformThrow());
        }
    }

    public IEnumerator PerformThrow()
    {
        if (!canThrow || Mathf.Abs(playerMovement.RigidbodyVelocityX()) > 0.1f)
            yield break;
        canThrow = false;   

        animator.SetTrigger("Throw");

        yield return new WaitForSeconds(throwDelay);

        GameObject projectile = ObjectPooler.Instance.SpawnFromPool(projectilePoolTag, throwPoint.position, Quaternion.identity);

        Rigidbody2D rbProjectile = projectile.GetComponent<Rigidbody2D>();
        float facingDirection = playerMovement.IsFacingRight() ? 1f : -1f;

        rbProjectile.velocity = Vector2.zero;
        rbProjectile.AddForce(new Vector2(facingDirection * throwForceX, throwForceY), ForceMode2D.Impulse);
        Vector3 stoneScale = projectile.transform.localScale;
        stoneScale.x = Mathf.Abs(stoneScale.x) * facingDirection;
        projectile.transform.localScale = stoneScale;

        StartCoroutine(DestroyStone(projectile, projectileDestroyTime));

        yield return new WaitForSeconds(throwCooldown);
        canThrow = true;
    }

    private IEnumerator DestroyStone(GameObject stone, float delay)
    {
        yield return new WaitForSeconds(delay);
        stone.SetActive(false);
    }
}
