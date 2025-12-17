using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GolemState : MonoBehaviour
{
    public int distance;
    protected Vector3 golemPos;
    [SerializeField]
    public bool isShortDistance;
    int state = 0;
    protected Vector3 addPos;
    protected Vector3 targetPos;
    protected virtual void Start()
    {
        targetPos = new Vector3(0,0,0);
        addPos = new Vector3 (distance, 0, 0);
        golemPos = new Vector3(0, -11, 0);
    }
    protected virtual void Update()
    {
        if (state != transform.childCount || golemPos != targetPos) // °ñ·½ÀÇ »óÅÂ°¡ ´Ù¸£°Å³ª °ñ·½ÀÇ À§Ä¡°¡ Å¸°ÙÀÇ À§Ä¡°¡ ¾Æ´Ò¶§ °ñ·½ÀÇ À§Ä¡·Î ÀÌµ¿ Áö½Ã
        {
            GolemPos();
            state = transform.childCount;
            targetPos = golemPos;
            
        }
    }

    public virtual void GolemPos()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).GetComponent<GolemController>().movePos = golemPos;
        }
    }
}
