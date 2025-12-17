using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UiVisible : MonoBehaviour // UI 활성화 스크립트
{
    public GameObject OnOFF;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OFF()
    { 
        OnOFF.SetActive(false);
    }
    public void ON()
    {
        OnOFF.SetActive(true);
    }
}
