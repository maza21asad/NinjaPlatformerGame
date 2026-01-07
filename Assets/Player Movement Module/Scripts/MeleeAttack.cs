using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MeleeAttack : MonoBehaviour
{
    private Animator animator;
    private PlayerMovement playerMovement;

    [Header("Melee Attack Settings")]
    public Collider2D swordCollider;
    public float attackCoolDown = 0.5f;
    private bool canAttack = true;

    [Header("Attack Button Settings")]
    public bool useAttackButton = true;
    public Button attackButton;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();

        swordCollider.enabled = false;

        if (useAttackButton && attackButton != null)
            attackButton.onClick.AddListener(PerformAttack);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            PerformAttack();
        }
    }

    public void PerformAttack()
    {
        if (!canAttack)
            canAttack = false;

        animator.SetTrigger("SwordAttack");
        StartCoroutine(AttackCooldown());
    }

    private IEnumerator AttackCooldown()
    {
        yield return new WaitForSeconds(attackCoolDown);
        canAttack = true;  
    }

    public void EnableSwordCollider()
    {
        swordCollider.enabled = true;
    }
    public void DisableSwordCollider()
    {
        swordCollider.enabled = false;
    }
}
