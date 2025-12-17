using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NIghtCheck : MonoBehaviour // 밤인지 낮인지 체크하는 함수
{
    public GameObject nightOn;
    public GameObject dayOn;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.isDay)
        {
            dayOn.SetActive(true);
            nightOn.SetActive(false);
        }
        else
        {
            dayOn.SetActive(false);
            nightOn.SetActive(true);
        }
    }
}
