using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

public class BatSwing : MonoBehaviour
{
    public Health healthScript;
    Animator animator;

    void Start()
    {
        // Gives the object access to the animator
        animator = GetComponent<Animator>();
        healthScript = transform.root.gameObject.GetComponent<Health>();
    }
    
    public void SwingBat()
    {
        animator.SetTrigger("Swing");
    }
}