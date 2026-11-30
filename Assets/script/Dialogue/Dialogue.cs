using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Dialogue : MonoBehaviour
{
    public static Dialogue instance;

    void Awake()
    {
        instance = this;
    }

    [Header("Dialogue")]
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed;

    [Header("Key")]
    public KeyCode nextDialogueKey = KeyCode.Mouse0;

    public int index;

    // Start is called before the first frame update
    void Start()
    {
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(nextDialogueKey))
        {
            if(textComponent.text == lines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = lines[index];
            }
        }

        if(DialogueTalk.instance.gameObject.name == "oldman Sitting Idle")
        {
            if (index == 3)
            {

                Debug.Log("index is 3");
                DialogueTalk.instance.weakBoss.SetActive(true);
                //player.transform.rotation = Quaternion.Euler(0, 90, 0);
                Vector3 directionToEnemy = DialogueTalk.instance.weakBoss.transform.position - DialogueTalk.instance.weakBoss.transform.position;
                Quaternion rotationToEnemy = Quaternion.LookRotation(directionToEnemy);
                DialogueTalk.instance.weakBoss.transform.rotation = rotationToEnemy;
            }
            else
            {
                Debug.Log("index is not 3");
            }
        }
    }

    public void StartDialogue()
    {
        //textComponent.text = string.Empty;
        index = 0;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        //type each character one by one
        foreach (char c in lines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
