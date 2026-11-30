using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFirstPerson : MonoBehaviour
{
    public Transform cam;
    public LayerMask whatIsInteractable;

    public CharacterController controller;
    public float speed = 12f;
    public float gravity = -3f;
    public float jumpHeight = 2f;

    public Transform groundCheck;
    public float groundDistance;
    public LayerMask groundMask;
    bool isGrounded;

    Vector3 velocity;

    [Header("Item")]
    public Item crowbar;
    public Item flashlight;
    public Canvas winCanvas;
    // Start is called before the first frame update
    void Start()
    {
        winCanvas.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            StartInteract();
        }

/*        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        controller.Move(move * speed * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }*/
    }

    void StartInteract()
    {
        RaycastHit hit;
        if (Physics.Raycast(cam.position, cam.forward, out hit, whatIsInteractable))
        {
            string objectName = hit.collider.gameObject.name;

            switch (objectName)
            {
                case "CrowbarV2":
                    //paperTablet.enabled = true;
                    //exitButton.enabled = true;
                    Debug.Log("Picking up crowbar");
                    Inventory.instance.Add(crowbar);
                    Destroy(hit.collider.gameObject);
                    //Cursor.lockState = CursorLockMode.None;
                    break;

                case "flashlight":
                    Inventory.instance.Add(flashlight);
                    Destroy(hit.collider.gameObject);
                    break;

                case "Cube left":
                    //if player holding crowbar then can proceed next step. use bool?
                    if (ItemManager.Instance.isCrowBar == true)
                    {
                        if (Timer.Instance.isNumber[0])
                        {
                            Debug.Log("You died cause the car is moving");
                        }
                        else if (Timer.Instance.isNumber[1])
                        {
                            Debug.Log("you have been saught again");
                        }


                        winCanvas.gameObject.SetActive (true);
                        Cursor.lockState = CursorLockMode.None;
                    }
                    break;

                    //case "recipe-cake":

            }
        }
    }
}
