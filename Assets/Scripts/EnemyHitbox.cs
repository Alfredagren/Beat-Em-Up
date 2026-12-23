using UnityEngine;

public class EnemyHitbox : MonoBehaviour
{
    private void Start()
    {

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Runs the LoseGame function from the Menus script
            Health healthScript = other.GetComponent<Health>();
            Debug.Log("Player was hit!");
            healthScript.LoseHealth(1);
            healthScript.ApplyHitStun(0.12f);

            Vector2 enemyPos = other.gameObject.transform.position;
            Vector2 playerPos = transform.root.position;
            int dir = (int)Mathf.Sign(playerPos.x - enemyPos.x);

            Rigidbody2D rBody = other.attachedRigidbody;
            Vector2 force = new Vector2(-dir * 40, 0);
            rBody.AddForce(force);

        }
    }
}