using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Health : MonoBehaviour
{
    private Menus menuScript;
    public float currentHealth = 1f;
    public float hitStun;

    private void Start()
    {
        menuScript = FindFirstObjectByType<Menus>();
    }

    private void Update()
    {
        hitStun -= 1 * Time.deltaTime;
        if (currentHealth <= 0)
        {
            // Runs the LoseGame function from the Menus script
            if (CompareTag("Enemy"))
            {
                Destroy(gameObject);
            }

            else if (CompareTag("Player"))
            {
                Debug.Log("YOU ARE DEAD!");
                menuScript.LoseGame();
            }

        }

    }

    public void LoseHealth(int value)
    {
        currentHealth -= value;
        Debug.Log($"Lost {value} health");
    }

    public void ApplyHitStun(float value)
    {
        hitStun = value;
    }
}
