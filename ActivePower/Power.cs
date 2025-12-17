using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Power : MonoBehaviour // 현재 행동력 텍스트에 나타냄
{
    Text tx;
    // Start is called before the first frame update
    void Start()
    {
        tx = GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        tx.text = "X " + GameManager.Instance.POA.ToString();
    }
}
