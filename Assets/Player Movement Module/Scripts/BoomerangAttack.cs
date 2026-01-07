using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BoomerangAttack : MonoBehaviour
{
    //private Animator animator;
    private PlayerMovement playerMovement;

    [Header("Boomerang Settings")]
    public Transform boomerangAttackPoint;
    public GameObject boomerangPrefab;
    public float throwForce = 8f;
    public float returnDelay = 0.7f;  
    public float rotationSpeed = 360f; 
    public float cooldown = 1.5f;

    [Header("Control Settings")]
    public bool useBoomerangButton = true;
    public Button boomerangButton;
    private bool canThrow = true;

    // Start is called before the first frame update
    void Start()
    {
        //animator = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();

        if (useBoomerangButton && boomerangButton != null)
            boomerangButton.onClick.AddListener(() => StartCoroutine(ThrowBoomerang()));
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            StartCoroutine(ThrowBoomerang());
        }
    }

    private IEnumerator ThrowBoomerang()
    {
        if (!canThrow) yield break;
        canThrow = false;

        //animator.SetTrigger("Attack");

        //yield return new WaitForSeconds(0.2f); 

        GameObject boomerang = Instantiate(boomerangPrefab, boomerangAttackPoint.position, Quaternion.identity);
        Rigidbody2D rb = boomerang.GetComponent<Rigidbody2D>();

        float direction = playerMovement.IsFacingRight() ? 1f : -1f;
        boomerang.transform.localScale = new Vector3(direction, 1, 1);

        rb.velocity = new Vector2(direction * throwForce, Random.Range(-0.5f,2f));

        // Start return behavior
        Star star = boomerang.GetComponent<Star>();
        if (star != null)
        {
            star.Initialize(playerMovement.transform, direction, returnDelay, rotationSpeed);
        }

        yield return new WaitForSeconds(cooldown);
        canThrow = true;
    }
}
