using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 玩家武器总控：攻击、技能、冷却、技能 UI、武器外观切换。
/// 想改攻击判定、冷却表现、UI 位置，都只改这一个地方。
/// </summary>
[DisallowMultipleComponent]
public class PlayerWeaponController : MonoBehaviour
{
    [Header("引用")]
    public Animator animator;
    public CharacterController controller;
    public PlayerStats playerStats;
    public Transform weaponHolder;
    public Transform skillSpawnPoint;

    [Header("攻击")]
    public LayerMask hittableLayers = ~0;
    public float attackRadius = 2.5f;
    public float attackForwardOffset = 1.2f;
    public float attackHeight = 1f;

    [Header("输入")]
    public KeyCode attackKey = KeyCode.Mouse0;
    public KeyCode skillKey = KeyCode.E;
    public KeyCode ultimateKey = KeyCode.Q;

    [Header("技能 UI（可选）")]
    public Image skillIcon;
    public Image ultimateIcon;
    public Image skillCooldownFill;
    public TextMeshProUGUI skillCooldownText;
    public TextMeshProUGUI ultimateCooldownText;

    public Item CurrentWeapon { get; private set; }
    public CharacterController Controller { get { return controller; } }
    public PlayerStats PlayerStats { get { return playerStats; } }
    public Transform SkillOrigin { get { return skillSpawnPoint != null ? skillSpawnPoint : transform; } }
    public LayerMask HittableLayers { get { return hittableLayers; } }

    private WeaponVisual[] visuals;
    private readonly Dictionary<WeaponSkillData, float> cooldownEnds = new Dictionary<WeaponSkillData, float>();
    private float nextAttackTime;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        if (controller == null)
        {
            controller = GetComponent<CharacterController>();
        }

        if (playerStats == null)
        {
            playerStats = GetComponent<PlayerStats>();
        }

        CacheVisuals();
    }

    private void Start()
    {
        HideAllVisuals();
        UpdateSkillUI();
    }

    private void Update()
    {
        HandleInput();
        UpdateCooldownUI();
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(attackKey))
        {
            TryAttack();
        }

        if (Input.GetKeyDown(skillKey))
        {
            TryUseSkill(CurrentWeapon != null ? CurrentWeapon.skill1 : null);
        }

        if (Input.GetKeyDown(ultimateKey))
        {
            TryUseSkill(CurrentWeapon != null ? CurrentWeapon.skill2 : null);
        }
    }

    public void Equip(Item item)
    {
        CurrentWeapon = item;

        if (visuals == null)
        {
            CacheVisuals();
        }

        HideAllVisuals();

        if (item != null && item.isWeapon && visuals != null)
        {
            for (int i = 0; i < visuals.Length; i++)
            {
                if (visuals[i] != null && visuals[i].item == item)
                {
                    visuals[i].gameObject.SetActive(true);
                    break;
                }
            }
        }

        UpdateSkillUI();
    }

    private void CacheVisuals()
    {
        if (weaponHolder != null)
        {
            visuals = weaponHolder.GetComponentsInChildren<WeaponVisual>(true);
        }
        else
        {
            visuals = GetComponentsInChildren<WeaponVisual>(true);
        }
    }

    private void HideAllVisuals()
    {
        if (visuals == null)
        {
            return;
        }

        for (int i = 0; i < visuals.Length; i++)
        {
            if (visuals[i] != null)
            {
                visuals[i].gameObject.SetActive(false);
            }
        }
    }

    private void TryAttack()
    {
        if (CurrentWeapon == null || !CurrentWeapon.isWeapon)
        {
            return;
        }

        if (Time.time < nextAttackTime)
        {
            return;
        }

        nextAttackTime = Time.time + Mathf.Max(CurrentWeapon.attackCooldown, 0.05f);

        Vector3 center = transform.position + transform.forward * attackForwardOffset + Vector3.up * attackHeight;
        float radius = CurrentWeapon.attackRadius > 0f ? CurrentWeapon.attackRadius : attackRadius;
        DamageEnemies(center, radius, Mathf.RoundToInt(CurrentWeapon.damage));

        if (animator != null && !string.IsNullOrEmpty(CurrentWeapon.attackAnimationBool))
        {
            animator.SetBool(CurrentWeapon.attackAnimationBool, true);
            StartCoroutine(ResetBoolAfter(CurrentWeapon.attackAnimationBool, Mathf.Max(CurrentWeapon.attackAnimationTime, 0.05f)));
        }
    }

    public void TryUseSkill(WeaponSkillData skill)
    {
        if (skill == null || skill.effect == SkillEffectType.None)
        {
            return;
        }

        if (GetCooldownRemaining(skill) > 0f)
        {
            return;
        }

        cooldownEnds[skill] = Time.time + Mathf.Max(skill.cooldown, 0f);
        PlaySkillAnimation(skill);
        StartCoroutine(WeaponSkills.Execute(skill, this));
    }

    private void PlaySkillAnimation(WeaponSkillData skill)
    {
        if (animator == null)
        {
            return;
        }

        if (!string.IsNullOrEmpty(skill.animationTrigger))
        {
            animator.SetTrigger(skill.animationTrigger);
        }

        if (!string.IsNullOrEmpty(skill.animationBool))
        {
            animator.SetBool(skill.animationBool, true);
            float time = skill.duration > 0f ? skill.duration : 0.5f;
            StartCoroutine(ResetBoolAfter(skill.animationBool, time));
        }
    }

    private IEnumerator ResetBoolAfter(string parameter, float seconds)
    {
        yield return new WaitForSeconds(seconds);

        if (animator != null)
        {
            animator.SetBool(parameter, false);
        }
    }

    public void DamageEnemies(Vector3 center, float radius, int damage)
    {
        if (damage <= 0 || radius <= 0f)
        {
            return;
        }

        Collider[] hits = Physics.OverlapSphere(center, radius, hittableLayers, QueryTriggerInteraction.Collide);
        HashSet<CharacterStats> damaged = new HashSet<CharacterStats>();

        for (int i = 0; i < hits.Length; i++)
        {
            CharacterStats stats = hits[i].GetComponentInParent<CharacterStats>();
            if (stats == null || stats.transform.root == transform.root)
            {
                continue;
            }

            if (damaged.Add(stats))
            {
                stats.TakeDamage(damage);
            }
        }
    }

    public void FreezeEnemies(Vector3 center, float radius, float duration)
    {
        if (radius <= 0f || duration <= 0f)
        {
            return;
        }

        Collider[] hits = Physics.OverlapSphere(center, radius, hittableLayers, QueryTriggerInteraction.Collide);
        HashSet<EnemyStatus> frozen = new HashSet<EnemyStatus>();

        for (int i = 0; i < hits.Length; i++)
        {
            EnemyStatus status = hits[i].GetComponentInParent<EnemyStatus>();
            if (status != null && frozen.Add(status))
            {
                status.Freeze(duration);
            }
        }
    }

    public float GetCooldownRemaining(WeaponSkillData skill)
    {
        if (skill == null)
        {
            return 0f;
        }

        float end;
        if (cooldownEnds.TryGetValue(skill, out end))
        {
            return Mathf.Max(0f, end - Time.time);
        }

        return 0f;
    }

    private void UpdateSkillUI()
    {
        if (skillIcon != null)
        {
            skillIcon.sprite = CurrentWeapon != null && CurrentWeapon.skill1 != null ? CurrentWeapon.skill1.icon : null;
            skillIcon.enabled = skillIcon.sprite != null;
        }

        if (ultimateIcon != null)
        {
            ultimateIcon.sprite = CurrentWeapon != null && CurrentWeapon.skill2 != null ? CurrentWeapon.skill2.icon : null;
            ultimateIcon.enabled = ultimateIcon.sprite != null;
        }

        if (skillCooldownText != null)
        {
            skillCooldownText.gameObject.SetActive(false);
        }

        if (ultimateCooldownText != null)
        {
            ultimateCooldownText.gameObject.SetActive(false);
        }
    }

    private void UpdateCooldownUI()
    {
        UpdateOneCooldown(CurrentWeapon != null ? CurrentWeapon.skill1 : null, skillCooldownFill, skillCooldownText);
        UpdateOneCooldown(CurrentWeapon != null ? CurrentWeapon.skill2 : null, null, ultimateCooldownText);
    }

    private void UpdateOneCooldown(WeaponSkillData skill, Image fill, TextMeshProUGUI text)
    {
        float remaining = GetCooldownRemaining(skill);

        if (fill != null)
        {
            fill.fillAmount = skill != null && skill.cooldown > 0f ? remaining / skill.cooldown : 0f;
        }

        if (text != null)
        {
            bool show = remaining > 0.01f;
            if (text.gameObject.activeSelf != show)
            {
                text.gameObject.SetActive(show);
            }

            if (show)
            {
                text.text = Mathf.CeilToInt(remaining).ToString();
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 center = transform.position + transform.forward * attackForwardOffset + Vector3.up * attackHeight;
        Gizmos.DrawWireSphere(center, attackRadius);
    }
}
