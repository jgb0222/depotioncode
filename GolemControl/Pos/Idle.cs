using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Idle : GolemState
{
    protected override void Update()
    {
        golemPos = new Vector3(0, -11, 0);
        base.Update();
    }
}
