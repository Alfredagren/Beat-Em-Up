using System.ComponentModel.Design.Serialization;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyBatSwing : MonoBehaviour
{
    Animator animator;
    Transform player;
    public float attackRange = 1.5f;
    public bool isAttacking = false;
    public bool isVulnerable = false;
    private float freezeTimer = 1f;
    public float freezeTime = 1f;

    void Start()
    {
        // Locates the animator and player position
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (isAttacking)
        {
            animator.ResetTrigger("Swing");
            freezeTimer -= Time.deltaTime;

            if (freezeTimer <= 0f)
            {
                isAttacking = false;
                Debug.Log("Recovered");
            }
            return;
        }

        // Attacks when close to the player
        if (Vector2.Distance(transform.position, player.position) <= attackRange)
        {
            Debug.Log("Watch out!");
            animator.SetTrigger("Swing");
            isAttacking = true;
            freezeTimer = freezeTime;
        }
    }


    void SetVulnerable()
    {
        isVulnerable = !isVulnerable;
        Debug.Log("Switched Vulnerability!");
    }
}