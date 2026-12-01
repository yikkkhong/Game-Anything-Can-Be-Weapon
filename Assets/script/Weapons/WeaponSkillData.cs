using System;
using UnityEngine;

/// <summary>
/// 技能效果类型。
/// 想加新技能效果时：在这里加一个名字，然后去 WeaponSkills.cs 加对应函数和 switch case。
/// </summary>
public enum SkillEffectType
{
    None = 0,
    SpawnPrefab = 1,
    DashForward = 2,
    AreaDamage = 3,
    FreezeArea = 4,
    SnowStorm = 5,
    HealSelf = 6
}

/// <summary>
/// 一个技能的完整配置，直接挂在 Item 资产里面。
/// 所有数值都在 Inspector 里调，不需要改代码。
/// </summary>
[Serializable]
public class WeaponSkillData
{
    [Header("显示")]
    public string displayName = "New Skill";
    public Sprite icon;

    [Header("效果")]
    public SkillEffectType effect = SkillEffectType.None;

    [Tooltip("冷却时间（秒）")]
    [Min(0f)] public float cooldown = 5f;

    [Header("数值")]
    [Tooltip("伤害 / 治疗量，具体含义由效果类型决定")]
    public float value = 10f;

    [Tooltip("范围半径")]
    public float radius = 3f;

    [Tooltip("持续时间（秒）")]
    public float duration = 0f;

    [Tooltip("持续伤害的间隔（秒），用于 SnowStorm")]
    public float tickInterval = 0.5f;

    [Tooltip("向前冲刺距离，用于 DashForward")]
    public float distance = 7f;

    [Header("表现")]
    [Tooltip("生成的特效预制体（可选）")]
    public GameObject prefab;

    [Tooltip("播放的 Animator Trigger（可选）")]
    public string animationTrigger = "";

    [Tooltip("播放的 Animator Bool（可选）")]
    public string animationBool = "";
}
