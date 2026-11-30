using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueTalk : Interactabke
{
    public static DialogueTalk instance;

    void Awake()
    {
        instance = this;
    }
    public Dialogue dialogue;
    public string[] lines2;
    public int currentIndex = 0;

    [Header("Old Man")]
    public GameObject weakBoss;
    public GameObject player;

    public override void Talk()
    {
        base.Talk();

        TalkNow();
        isInRangeTalk = false;
    }

    void TalkNow()
    {
        dialogue.gameObject.SetActive(true);

        if (dialogue != null)
        {
            dialogue.textComponent.text = string.Empty;
            dialogue.lines = lines2;
            dialogue.StartDialogue();
        }

        if(gameObject.name == "oldman Sitting Idle")
        {
/*            int length = lines2.Length;
            if(lines2.Length == 4)
            {
                weakBoss.SetActive(true);
                //player.transform.rotation = Quaternion.Euler(0, 90, 0);
                Vector3 directionToEnemy = weakBoss.transform.position - weakBoss.transform.position;
                Quaternion rotationToEnemy = Quaternion.LookRotation(directionToEnemy);
                weakBoss.transform.rotation = rotationToEnemy;
            }*/

            //for(int i  = 0; i < lines2.Length; i++)
            //{
                //if (i < lines2.Length)
                //{


            //currentIndex++;
            //}
            //}
        }
    }
}
