using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trigger
{
    public bool isTriggered = false;

    public void Activate()
    {
        isTriggered = true;
    }

    public void Deactivate()
    {
        isTriggered = false;
    }

    public bool IsActive()
    {
        if (isTriggered)
        {
            // 触发一次后自动重置
            isTriggered = false;
            return true;
        }
        return false;
    }
}
