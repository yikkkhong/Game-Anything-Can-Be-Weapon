using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractingItem : MonoBehaviour
{
    public static InteractingItem instance;
    public Canvas winCanvas;

    void Awake()
    {
        instance = this;
    }

    [Header("BaseCamp")]
    public Canvas baseCampCanvas;

    // Start is called before the first frame update
    void Start()
    {
        baseCampCanvas.gameObject.SetActive(false);
        winCanvas.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void BaseCamp()
    {
        baseCampCanvas.gameObject.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
    }

    public void FinalDoor()
    {
        Debug.Log("You won!!!");
        winCanvas.gameObject.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
    }

    public void CloseButtonbasecamp()
    {
        baseCampCanvas.gameObject.SetActive(false );
        Cursor.lockState = CursorLockMode.Locked;
    }
}
