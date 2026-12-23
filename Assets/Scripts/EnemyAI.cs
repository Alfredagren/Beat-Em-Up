using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float moveSpeed;
    private Transform player;
    public bool flip = false;
    public Rigidbody2D rbody;
    public EnemyBatSwing enemyBatSwing;
    public Health healthScript;

    void Start()
    {
        // References the player position
        player = GameObject.FindWithTag("Player").transform;
        healthScript = GetComponent<Health>();
    }

    void Update()
    {

    }

    void FixedUpdate()
    {
        if (healthScript.hitStun > 0)
        {
            return;
        }
        else if (enemyBatSwing.isAttacking)
        {
            rbody.linearVelocity = Vector2.zero;
            rbody.mass = 3;
            return;
        }

        // Moves the rigidbody towards the player
        Vector2 newPos = Vector2.MoveTowards(rbody.position, player.position, moveSpeed * Time.fixedDeltaTime);
        Vector2 direction = (new Vector2(player.position.x, player.position.y)- rbody.position);
        rbody.linearVelocity = direction.normalized * moveSpeed;
        rbody.mass = 1;

        // Flips the enemy if the player passes its X-value
        if (transform.position.x > player.position.x)
        {
            if (flip == false)
            {
                flip = true;
                transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);
            }
        }
        // Flips the enemy back if the player has less in X-value
        else
        {
            if (flip == true)
            {
                flip = false;
                transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);
            }
        }
    }
}