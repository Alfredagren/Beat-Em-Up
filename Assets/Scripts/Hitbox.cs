using UnityEngine;
using UnityEngine.SceneManagement;

public class Hitbox : MonoBehaviour
{
    private Menus menuScript;
    private void Start()
    {
        // Reference the Menus script
        menuScript = FindFirstObjectByType<Menus>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // Destroys the enemy parent
            Health healthScript = other.GetComponent<Health>();
            EnemyBatSwing enemyBatSwingScript = other.GetComponentInChildren<EnemyBatSwing>();
            Debug.Log($"HealthScript = {healthScript}, BatScript = {enemyBatSwingScript}");
            if (enemyBatSwingScript.isVulnerable == true)
            {
                healthScript.LoseHealth(2);
            }
            else
            {
                healthScript.LoseHealth(1);
                healthScript.ApplyHitStun(0.08f);
            }
            
            

            Vector2 enemyPos = other.gameObject.transform.position;
            Vector2 playerPos = transform.root.position;
            int dir = (int)Mathf.Sign(playerPos.x - enemyPos.x);

            Rigidbody2D rBody = other.attachedRigidbody;
            Vector2 force = new Vector2(-dir * 1000, 0);
            rBody.AddForce(force);
            
        }
        else if (other.CompareTag("Final Boss"))
        {
            // Starts the win screen when "Final Boss" is defeated
            Debug.Log("You beat the boss");
            menuScript.WinGame();
        }

    }
}
