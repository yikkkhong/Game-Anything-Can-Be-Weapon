using System.Collections;
using UnityEngine;

/// <summary>
/// 所有技能效果的实现都集中在这里。
///
/// 加一个新技能效果只需要 4 步：
/// 1. 在 SkillEffectType 里加一个枚举名
/// 2. 在下面写一个 IEnumerator 函数
/// 3. 在 Execute 的 switch 里加一行 case
/// 4. 在武器的 Item 资产里选择这个效果，填好数值
/// </summary>
public static class WeaponSkills
{
    public static IEnumerator Execute(WeaponSkillData skill, PlayerWeaponController player)
    {
        if (skill == null)
        {
            yield break;
        }

        switch (skill.effect)
        {
            case SkillEffectType.None:
                break;

            case SkillEffectType.SpawnPrefab:
                yield return SpawnPrefab(skill, player);
                break;

            case SkillEffectType.DashForward:
                yield return DashForward(skill, player);
                break;

            case SkillEffectType.AreaDamage:
                yield return AreaDamage(skill, player);
                break;

            case SkillEffectType.FreezeArea:
                yield return FreezeArea(skill, player);
                break;

            case SkillEffectType.SnowStorm:
                yield return SnowStorm(skill, player);
                break;

            case SkillEffectType.HealSelf:
                yield return HealSelf(skill, player);
                break;

            default:
                Debug.LogWarning("未实现的技能效果: " + skill.effect);
                break;
        }
    }

    private static GameObject SpawnVisual(WeaponSkillData skill, PlayerWeaponController player, bool parentToPlayer)
    {
        if (skill.prefab == null)
        {
            return null;
        }

        Transform origin = player.SkillOrigin;
        GameObject visual = Object.Instantiate(skill.prefab, origin.position, origin.rotation);

        if (parentToPlayer)
        {
            visual.transform.SetParent(origin, true);
        }

        return visual;
    }

    private static IEnumerator SpawnPrefab(WeaponSkillData skill, PlayerWeaponController player)
    {
        GameObject visual = SpawnVisual(skill, player, false);

        if (visual != null)
        {
            Object.Destroy(visual, skill.duration > 0f ? skill.duration : 10f);
        }

        yield return null;
    }

    private static IEnumerator DashForward(WeaponSkillData skill, PlayerWeaponController player)
    {
        CharacterController controller = player.Controller;
        if (controller == null)
        {
            yield break;
        }

        float duration = Mathf.Max(skill.duration, 0.05f);
        Vector3 direction = player.transform.forward;
        float elapsed = 0f;
        float moved = 0f;

        while (elapsed < duration && moved < skill.distance)
        {
            float step = skill.distance * (Time.deltaTime / duration);
            step = Mathf.Min(step, skill.distance - moved);
            controller.Move(direction * step);
            moved += step;
            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    private static IEnumerator AreaDamage(WeaponSkillData skill, PlayerWeaponController player)
    {
        SpawnVisual(skill, player, false);
        player.DamageEnemies(player.transform.position, skill.radius, Mathf.RoundToInt(skill.value));
        yield return null;
    }

    private static IEnumerator FreezeArea(WeaponSkillData skill, PlayerWeaponController player)
    {
        GameObject visual = SpawnVisual(skill, player, false);
        player.FreezeEnemies(player.transform.position, skill.radius, skill.duration);

        if (visual != null)
        {
            Object.Destroy(visual, skill.duration + 1f);
        }

        yield return null;
    }

    private static IEnumerator SnowStorm(WeaponSkillData skill, PlayerWeaponController player)
    {
        GameObject visual = SpawnVisual(skill, player, true);
        float duration = Mathf.Max(skill.duration, 0.5f);
        float interval = Mathf.Max(skill.tickInterval, 0.1f);
        float endTime = Time.time + duration;

        while (Time.time < endTime)
        {
            player.DamageEnemies(player.transform.position, skill.radius, Mathf.RoundToInt(skill.value));
            yield return new WaitForSeconds(interval);
        }

        if (visual != null)
        {
            Object.Destroy(visual);
        }
    }

    private static IEnumerator HealSelf(WeaponSkillData skill, PlayerWeaponController player)
    {
        if (player.PlayerStats != null)
        {
            player.PlayerStats.Heal(Mathf.RoundToInt(skill.value));
        }

        yield return null;
    }
}
