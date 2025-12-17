using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetDarker : MonoBehaviour // 밤이 되는 효과 나타냄
{
    private void OnEnable()
    {
        StartCoroutine("Darker");
    }
    IEnumerator Darker()
    {
        SpriteRenderer spr = GetComponent<SpriteRenderer>();
        float alpha = 0;
        spr.color = new Color(spr.color.r, spr.color.g, spr.color.b, 0);
        while (spr.color.a <= 70 / 255f)
        {
            spr.color = new Color(spr.color.r, spr.color.g, spr.color.b,alpha/255);
            alpha ++;
            yield return new WaitForSeconds(0.01f);

        }
        //여기에 웨이브 함수 추가
        GameManager.Instance.RoundStart();
    }
}
