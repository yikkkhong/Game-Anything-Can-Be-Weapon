using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// 所有可拾取物的数据资产。
/// 新武器 = 右键 Create > Anything Can Be Weapon > Item，填数值，挂到场景里的 ItemPickUp 上。
/// </summary>
[CreateAssetMenu(fileName = "New Item", menuName = "Anything Can Be Weapon/Item", order = 0)]
public class Item : ScriptableObject
{
    [Header("显示")]
    [FormerlySerializedAs("name")]
    public string displayName = "New Item";
    public Sprite icon;

    [Header("拾取")]
    public bool isDefaultItem = false;

    [Header("武器数值")]
    public bool isWeapon = true;
    [Min(0)] public int damage = 10;
    [Min(0.05f)] public float attackCooldown = 0.6f;
    [Tooltip("近战攻击范围半径，0 = 使用 PlayerWeaponController 的默认值")]
    public float attackRadius = 2.5f;
    [Tooltip("攻击时播放的 Animator Bool（留空不播放）")]
    public string attackAnimationBool = "isAttacking";
    [Min(0.05f)] public float attackAnimationTime = 0.5f;

    [Header("技能：E")]
    public WeaponSkillData skill1 = new WeaponSkillData();

    [Header("技能：Q")]
    public WeaponSkillData skill2 = new WeaponSkillData();

    public virtual void Use()
    {
    }

    public void RemoveFromInventory()
    {
        if (Inventory.instance != null)
        {
            Inventory.instance.Remove(this);
        }
    }
}
