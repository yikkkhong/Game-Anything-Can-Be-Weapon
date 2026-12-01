using UnityEngine;

/// <summary>
/// 旧的第一人称场景交互脚本（当前主场景未使用）。
/// </summary>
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

    public Item crowbar;
    public Item flashlight;
    public Canvas winCanvas;

    private Vector3 velocity;
    private bool isGrounded;

    private void Start()
    {
        if (winCanvas != null)
        {
            winCanvas.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            StartInteract();
        }
    }

    private void StartInteract()
    {
        RaycastHit hit;
        if (!Physics.Raycast(cam.position, cam.forward, out hit, 10f, whatIsInteractable))
        {
            return;
        }

        string objectName = hit.collider.gameObject.name;

        switch (objectName)
        {
            case "CrowbarV2":
                if (Inventory.instance != null && crowbar != null)
                {
                    Inventory.instance.Add(crowbar);
                }
                Destroy(hit.collider.gameObject);
                break;

            case "flashlight":
                if (Inventory.instance != null && flashlight != null)
                {
                    Inventory.instance.Add(flashlight);
                }
                Destroy(hit.collider.gameObject);
                break;

            case "Cube left":
                if (Inventory.instance != null && Inventory.instance.Contains(crowbar))
                {
                    if (winCanvas != null)
                    {
                        winCanvas.gameObject.SetActive(true);
                    }

                    Cursor.lockState = CursorLockMode.None;
                }
                break;
        }
    }
}
