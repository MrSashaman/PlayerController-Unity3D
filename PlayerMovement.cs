using UnityEngine;
using System.Collections;
using Unity.Mathematics;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5.5f;
    public float runspeed = 8.5f;
    public float crouchSpeed = 2.5f;

    public bool isSprinting = false;

    public float gravity = -9.8f;
    public Transform groundCheck;
    public LayerMask groundMask;
    Vector3 velocity;
    bool isGrounded;

    public string keyprised = "z";
    public float jumpHeight = 3f;
    public CharacterController controller;
    public float groundDistance = 0.5f;
    public float stamina = 50f;
    public float maxStamina = 50f;
    private bool isRegenerating = false;
    private Coroutine staminaCoroutine;

    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        bool isMoving = Mathf.Abs(x) > 0.1f || Mathf.Abs(z) > 0.1f;

        if (Input.GetKey(keyprised))
        {
            controller.height = 1f;
            speed = crouchSpeed;
            isSprinting = false;
        } 
        else if (Input.GetKey("left shift") && stamina > 0 && isMoving)
        {
            controller.height = 2f;
            speed = runspeed;
            isSprinting = true;
        }
        else
        {
            controller.height = 2f;
            speed = 5.5f;
            isSprinting = false;
        }

        if (isSprinting)
        {
            stamina -= 1f * Time.deltaTime;
            if (stamina <= 0)
            {
                stamina = 0;
                isSprinting = false;
                if (staminaCoroutine == null)
                {
                    staminaCoroutine = StartCoroutine(RegenerateStamina(30f));
                }
            }
        }

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);



        
    }

    IEnumerator RegenerateStamina(float delay)
    {
        yield return new WaitForSeconds(delay);

        while (stamina < maxStamina && !isSprinting)
        {
            yield return new WaitForSeconds(2f);
            
            if (!isSprinting)
            {
                stamina += 1f;
                if (stamina > maxStamina) stamina = maxStamina;
            }
        }

        staminaCoroutine = null;
    }
}

    

