using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 所有可交互物的基类。
/// 玩家进入触发器范围后显示提示，按 F 调用 Interact()。
/// </summary>
public class Interactable : MonoBehaviour
{
    [Header("交互范围")]
    public float radius = 3f;
    public KeyCode interactKey = KeyCode.F;

    [Header("提示 UI")]
    public GameObject interact;
    public Image F_key;

    [Header("状态")]
    public bool isInRange = false;

    protected virtual void Start()
    {
        if (interact != null)
        {
            interact.SetActive(false);
        }
    }

    protected virtual void Update()
    {
        if (isInRange && Input.GetKeyDown(interactKey))
        {
            Interact();
        }
    }

    public virtual void Interact()
    {
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (IsPlayer(other))
        {
            SetInRange(true);
        }
    }

    protected virtual void OnTriggerExit(Collider other)
    {
        if (IsPlayer(other))
        {
            SetInRange(false);
        }
    }

    protected void SetInRange(bool value)
    {
        isInRange = value;

        if (interact != null)
        {
            interact.SetActive(value);
        }
    }

    protected static bool IsPlayer(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            return true;
        }

        Transform root = other.transform.root;
        return root.CompareTag("Player") || root.name == "Player";
    }

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
