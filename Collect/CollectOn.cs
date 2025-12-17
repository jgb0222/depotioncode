using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectOn : MonoBehaviour // 채집창 키고 끔
{
    public bool on;

    void Update()
    {
        if (transform.GetChild(0).gameObject.activeSelf)
        {
            on = true;
        }
        else
        {
            on = false;
        }
            

    }
    public void Close()
    {
        transform.GetChild(0).gameObject.SetActive(false);
    }
}
