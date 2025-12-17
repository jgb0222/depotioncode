using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rewardcontroll : MonoBehaviour // 창 꺼지고 켜짐 관리
{

    public GameObject sm;
    public bool on;
    bool ons;
    void Update()
    {
        //if (transform.GetChild(0).gameObject.activeSelf)
        //{
        //    on = true;
        //}
        //else
        //{
        //    on = false;
        //}
        //if (Input.GetKeyDown(KeyCode.Z))
        //{
        //    ons = !ons;
        //    transform.GetChild(0).gameObject.SetActive(ons);
        //}
        RewardOpen();
    }

    void RewardOpen() // 추후 웨이브가 끝날 때 리워드창이 열리게끔 변경할 때 사용
    {
        if (GameManager.Instance.Waveon && sm.transform.childCount == 0)
        {
            transform.GetChild(0).gameObject.SetActive(true);
            GameManager.Instance.Waveon = false;
            GameManager.Instance.start.SetActive(false);


        }
    }
}
