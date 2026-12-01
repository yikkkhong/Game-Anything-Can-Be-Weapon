using UnityEngine;

/// <summary>
/// 挂在玩家手部的武器外观上，用来告诉玩家控制器：这个外观属于哪个 Item。
/// 加新武器外观时：在 WeaponHolder 下面复制一个模型，挂上这个脚本，把 Item 拖进去即可。
/// </summary>
public class WeaponVisual : MonoBehaviour
{
    [Tooltip("这个外观对应哪个物品")]
    public Item item;
}
