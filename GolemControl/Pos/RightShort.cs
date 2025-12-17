using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RightShort : GolemState
{
    protected override void Update()
    {
        golemPos = GameManager.Instance.rightPos + addPos;
        base.Update();
    }
}
