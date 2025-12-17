using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class Reward : MonoBehaviour // 보상창에 수령할 아이템과 채집한 아이템 수령
{
    public int cberry, lvender, dgrass, hberry, hbam, pmint;
    public List<Text> txlist = new List<Text>();
    public MInventory inven;
    public MSlot[] msot;

    public Rewardcontroll rc;

    void Start()
    {
        GetText();
    }

    void Update()
    {
        UpdateLIst();
    }
    void GetText()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            txlist.Add(transform.GetChild(i).GetChild(1).GetComponent<Text>());
        }
    }
    public void UpdateLIst()
    {
        txlist[0].text = cberry.ToString();
        txlist[1].text = lvender.ToString();
        txlist[2].text = dgrass.ToString();
        txlist[3].text = hberry.ToString();
        txlist[4].text = hbam.ToString();
        txlist[5].text = pmint.ToString();
    }
    public void AddReward()
    {
        inven.AcquireItem(msot[0].item, cberry);
        inven.AcquireItem(msot[1].item, lvender);
        inven.AcquireItem(msot[2].item, dgrass);
        inven.AcquireItem(msot[3].item, hberry);
        inven.AcquireItem(msot[4].item, hbam);
        inven.AcquireItem(msot[5].item, pmint);
        rc.on = false;
        transform.parent.gameObject.SetActive(false);
        dgrass = 0;
        hberry = 0;
        hbam = 0;
        pmint = 0;
    }
}
