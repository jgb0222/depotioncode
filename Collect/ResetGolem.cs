using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResetGolem : MonoBehaviour // °ñ·½ °³¼ö ÃÊ±âÈ­
{
    public Text ex;
    public Text rd;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Greset()
    { 
        rd.text = ex.text;
        ex.text = "0";
    }
}
