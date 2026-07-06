using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f; // سرعة اللاعب
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool hasKay = false;

    void Start()
    {
        // استدعاء مكون الفيزياء الخاص باللاعب
        rb = GetComponent<Rigidbody2D>(); 
    }

    void Update()
    {
       

    }


    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("item"))
        {
            collision.gameObject.SetActive(false);
            hasKay = true;
        }

        if (collision.CompareTag("Door"))
        {
            if(hasKay == true)
            {
                collision.gameObject.SetActive(false);
            }
        }
    }

    void FixedUpdate()
    {

        rb.linearVelocity = moveInput * speed;
    }


}