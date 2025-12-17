using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetSelector : MonoBehaviour // 좌우측 끝에 있는 건물을 감지
{
    public bool right;
    public Vector3 target;
    // Start is called before the first frame update
    void Start()
    {
        if (right)
        {
            transform.position = new Vector3(GameManager.Instance.gridSize.max * 1.5f + GameManager.Instance.gridSize.min, -11);
            transform.rotation = Quaternion.Euler(0, 0, 180);
        }
        else
        {
            transform.position = new Vector3(-(GameManager.Instance.gridSize.max * 1.5f + GameManager.Instance.gridSize.min), -11);

        }
    }

    // Update is called once per frame
    void Update()
    {
        int mask = 1 << LayerMask.NameToLayer("Building");
        RaycastHit2D hitObj = Physics2D.Raycast(transform.position, transform.right, GameManager.Instance.gridSize.max * 1.5f + GameManager.Instance.gridSize.min, mask);
        target = hitObj.point;
        if (right)
        {
            GameManager.Instance.rightPos = target;
        }
        else
        {
            GameManager.Instance.leftPos = target;
        }
    }
}
