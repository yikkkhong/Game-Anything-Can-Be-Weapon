using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float walkSpeed = 2f;
    public float runSpeed = 6f;
    public float turnSmoothTime = 0.1f;
    public float speedSmoothTime = 0.1f;
    public float jumpFore = 5f;
    public float gravity = -9.81f;
    public KeyCode sprintKey = KeyCode.LeftShift;
    public KeyCode jumpKey = KeyCode.Space;

    public CharacterController controller;
    private Transform cameraTransform;
    private float turnSmoothVelocity;
    private float speedSmoothVelocity;
    private float currentSpeed;
    public Vector3 velocity;
    private bool isGrounded;

    // Animation
    private Animator animator;
    private bool isJumping = false;
    private bool isAttacking = false;

    public Transform target;
    public Vector3 offset;

    public Camera playerCamera;
    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
        cameraTransform = Camera.main.transform;
        
        animator = GetComponent<Animator>();
        Cursor.lockState = CursorLockMode.Locked;
        playerCamera = GetComponentInChildren<Camera>();
        //cameraTransform = playerCamera.transform;
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = controller.isGrounded;

        if(isGrounded && velocity.y < 0 )
        {
            velocity.y = -2f;
            isJumping = false;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;

        //movement
        if(direction.magnitude >= 0.1f )
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cameraTransform.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

            float targetSpeed = Input.GetKey(sprintKey) ? runSpeed : walkSpeed;
            currentSpeed = Mathf.SmoothDamp(currentSpeed, targetSpeed, ref speedSmoothVelocity, speedSmoothTime);

            controller.Move(moveDir * currentSpeed * Time.deltaTime);
        }
        else
        {
            currentSpeed = 0f;
        }

        //jump
        if(Input.GetKeyDown(jumpKey) && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpFore * -2f * gravity);
            isJumping = true;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        if(Input.GetMouseButtonDown(0))
        {
            isAttacking = true;
            //Debug.Log("Attacking enemy animation");

            StartCoroutine(ChangeAttackAnimation());
        }


        UpdateAnimator();
    }

    private void LateUpdate()
    {
        Vector3 offset = new Vector3(0, 3, 0); //Vector3 offset = new Vector3(0, 10, -10);
        playerCamera.transform.position = target.position + offset;
        playerCamera.transform.LookAt(target);
    }

    public void UpdateAnimator()
    {
        animator.SetFloat("Speed", currentSpeed);
        animator.SetBool("IsJumping", isJumping);
        animator.SetBool("isAttacking", isAttacking);
    }

    IEnumerator ChangeAttackAnimation()
    {
        yield return new WaitForSeconds(1);

        isAttacking = false;
    }
}
