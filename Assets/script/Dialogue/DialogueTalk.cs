using UnityEngine;

/// <summary>
/// NPC 对话入口。
/// </summary>
public class DialogueTalk : Interactable
{
    public static DialogueTalk instance;

    public Dialogue dialogue;
    public string[] lines2;
    public int currentIndex = 0;

    [Header("Old Man")]
    public GameObject weakBoss;
    public GameObject player;

    private void Awake()
    {
        instance = this;
    }

    public override void Interact()
    {
        if (dialogue == null)
        {
            return;
        }

        dialogue.gameObject.SetActive(true);
        dialogue.textComponent.text = string.Empty;
        dialogue.lines = lines2;
        dialogue.StartDialogue();
    }
}
