using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// 对话 UI 与逐字显示。
/// </summary>
public class Dialogue : MonoBehaviour
{
    public static Dialogue instance;

    [Header("Dialogue")]
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed;

    [Header("Key")]
    public KeyCode nextDialogueKey = KeyCode.Mouse0;

    public int index;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (lines == null || lines.Length == 0)
        {
            return;
        }

        if (Input.GetKeyDown(nextDialogueKey))
        {
            if (textComponent.text == lines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = lines[index];
            }
        }

        if (DialogueTalk.instance != null && DialogueTalk.instance.gameObject.name == "oldman Sitting Idle")
        {
            if (index == 3 && DialogueTalk.instance.weakBoss != null && !DialogueTalk.instance.weakBoss.activeSelf)
            {
                DialogueTalk.instance.weakBoss.SetActive(true);
                Vector3 directionToEnemy = DialogueTalk.instance.weakBoss.transform.position - transform.position;

                if (directionToEnemy.sqrMagnitude > 0.001f)
                {
                    DialogueTalk.instance.weakBoss.transform.rotation = Quaternion.LookRotation(directionToEnemy);
                }
            }
        }
    }

    public void StartDialogue()
    {
        if (lines == null || lines.Length == 0)
        {
            return;
        }

        index = 0;
        textComponent.text = string.Empty;
        StartCoroutine(TypeLine());
    }

    private IEnumerator TypeLine()
    {
        foreach (char c in lines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    private void NextLine()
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
