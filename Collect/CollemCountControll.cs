using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CollemCountControll : MonoBehaviour // GollemCountControll ¿ÀÅ¸
{
    public Text GolemLeft;
    public Text GolemFarming;
    public MInventory inven;

    public int FarmingCount;
    public int GollemLeftCount;

    public ItemManager FarmingGollem;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (inven.FindItem(FarmingGollem) != null) // ÀÎº¥Åä¸®¿¡ °ñ·½ÀÌ ÀÖÀ» °æ¿ì °¡Á®¿È 
        {
            GollemLeftCount = inven.FindItem(FarmingGollem).itemCount;
        }
        else // ¾øÀ» °æ¿ì 0À¸·Î ¼³Á¤
        {
            GollemLeftCount = 0;
        }
        GolemLeft.text = GollemLeftCount.ToString();
        GameManager.Instance.AllFarmingGolem =FarmingCount + GollemLeftCount;
        GolemFarming.text = FarmingCount.ToString();
    }
    public void GReset() // °ñ·½ °ª ¸®¼Â(Ã¤Áý ³ª°¬´ø °ñ·½ µ¹¾Æ¿È)
    {
        inven.AcquireItem(FarmingGollem, FarmingCount);
        GolemLeft.text = GameManager.Instance.AllFarmingGolem.ToString();
        GolemFarming.text = "0";
        FarmingCount = 0;
    }
}
