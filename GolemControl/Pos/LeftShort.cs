using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeftShort : GolemState
{
    // Start is called before the first frame update
    protected override void Update()
    {
        golemPos = GameManager.Instance.leftPos - addPos;
        base.Update();
    }


}
