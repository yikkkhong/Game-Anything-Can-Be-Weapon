using UnityEngine;

/// <summary>
/// 敌人标记组件。
/// 敌人不再靠 Interactable 每帧触发攻击，攻击统一由 PlayerWeaponController 处理。
/// </summary>
[RequireComponent(typeof(CharacterStats))]
public class Enemy : Interactable
{
    public override void Interact()
    {
    }

    protected override void OnTriggerEnter(Collider other)
    {
    }

    protected override void OnTriggerExit(Collider other)
    {
    }
}
