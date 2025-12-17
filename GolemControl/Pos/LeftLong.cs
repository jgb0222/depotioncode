using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeftLong : GolemState
{
    // Start is called before the first frame update

    protected override void Update()
    {
        golemPos = GameManager.Instance.leftPos + addPos;
        base.Update();
    }

}
