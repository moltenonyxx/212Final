using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5.5f;
    [SerializeField] float sprintSpeed = 11f;
    [SerializeField] float maxStamina = 100f;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Animator animator;

    AudioManager audioManager;
    float currentStamina;
    bool isSprinting;
    private Camera mainCamera;
    private Vector3 mousePos;
    private Camera cam;
    [SerializeField] float stamDrain = 5f;
    [SerializeField] float stamRegen = 2.5f;
    [SerializeField] float stamRegenDelay = 1.2f;
    float stamRegenTimer;
    float xPosLastFrame;

    [SerializeField] Transform gun;
    [SerializeField] GameObject bullet;
    [SerializeField] Slider staminaSlider;

    InputAction moveAction;
    InputAction sprintAction;
    InputAction rotateAction;

    Vector3 moveVector;
    float rotateInput;
    [SerializeField] float rotateSpeed = 180f;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");
        rotateAction = InputSystem.actions.FindAction("Rotate");
        currentStamina = maxStamina;
        if(staminaSlider != null)
        {
            staminaSlider.maxValue = maxStamina;
            staminaSlider.value = maxStamina;
        }

        audioManager = FindFirstObjectByType<AudioManager>(); 
    }

    void Update()
    {
        MovePlayer();
        StaminaBar();
        OnRotate();
        flipPlayer();


    }

    void StaminaBar()
    {
        staminaSlider.value = currentStamina;
    }

    void MovePlayer()
    {
        moveVector = moveAction.ReadValue<Vector2>();
        float currentSpeed;
        bool isSprinting = sprintAction.IsPressed() && moveVector.magnitude > 0;

        if (isSprinting && currentStamina > 0)
        {
            currentSpeed = sprintSpeed;
            currentStamina -= stamDrain * Time.deltaTime;
            stamRegenTimer = 0;
        }
        else
        {
            currentSpeed = moveSpeed;
            stamRegenTimer += Time.deltaTime;
            if (stamRegenTimer >= stamRegenDelay)
            {
                currentStamina += stamRegen * Time.deltaTime;
            }
        }
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        transform.position += moveVector * currentSpeed * Time.deltaTime;

        if (currentSpeed != 0)
        {
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }

    }

     void OnRotate()
     {
        rotateInput = rotateAction.ReadValue<float>();
         transform.Rotate(Vector3.forward * rotateInput * rotateSpeed * Time.deltaTime);
     }


    void OnAttack(InputValue value)
    {
        Instantiate(bullet, gun.position, gun.rotation);
        audioManager.playShootingClip();
    }

    void flipPlayer()
    {
        if(transform.position.x > xPosLastFrame)
        {
            spriteRenderer.flipX = false;
        }
        else if (transform.position.x < xPosLastFrame)
        {
            spriteRenderer.flipX = true;
        }
        xPosLastFrame = transform.position.x;
    }
}
