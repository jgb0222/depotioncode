using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GolemCount : MonoBehaviour // 
{
    public int CollecGolemLeft;
    int or;
    Text tx;
    // Start is called before the first frame update
    void Start()
    {
        tx = GetComponent<Text>();
        or = CollecGolemLeft;
    }

    // Update is called once per frame
    void Update()
    {
        tx.text = CollecGolemLeft.ToString();
    }
    public void Greset()
    {
        CollecGolemLeft = or;
    }
}
