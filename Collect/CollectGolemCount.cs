using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CollectGolemCount : MonoBehaviour // 골렘 채집 스크립트(UI 변경으로 수정사항이 많아 추가 주적 작성은 안함)
{
    int collecterCount = 0;
    InputField input;
    public CollemCountControll golem;

    [Header("Persentage")]
    public Text Ahurb;
    public Text Bhurb;
    public Text Churb;
    public Text Dhurb;

    public Reward rw;

    float AhurbP;

    float BhurbP;

    float ChurbP;

    float DhurbP;

    [Header("HurbCount")]
    public Text totalHurb;
    [SerializeField]
    int GolemCollectCount;

    [Header("Visible")]
    public GameObject cover;



    [Header("Power Of Action")]
    public float POAConsume;
    bool isExplore;

    [Header("Inventory")]
    public MInventory inventory;

    public ItemManager FarmingGollem;
    // Start is called before the first frame update
    void Awake()
    {
        input = GetComponent<InputField>();
        input.text = "0";
        // 확률 가져옴
        AhurbP = float.Parse(Ahurb.text.Substring(0, Ahurb.text.Length - 1));
        BhurbP = float.Parse(Bhurb.text.Substring(0, Bhurb.text.Length - 1));
        ChurbP = float.Parse(Churb.text.Substring(0, Churb.text.Length - 1));
        DhurbP = float.Parse(Dhurb.text.Substring(0, Dhurb.text.Length - 1));
        TotalHurbCount(); // 
        cover.SetActive(false); // 눌림 방지 커버 비활성화
    }
    private void OnEnable()
    {
        golem.GollemLeftCount += collecterCount;
        input.text = "0";
        collecterCount = 0;
        if (!cover.activeSelf)
            TotalHurbCount();
    }
    // Update is called once per frame
    void Update()
    {
        POAConsume = collecterCount / 2 + 5;
        if (isExplore)
        {
            totalHurb.text = "채집 중";
        }
        else if (GameManager.Instance.POA < POAConsume && !cover.activeSelf)
        {

            totalHurb.text = "행동력 부족";
            cover.SetActive(true);

        }
        else if (GameManager.Instance.POA > POAConsume)
        {

            cover.SetActive(false);
            TotalHurbCount();


        }
    }
    public void InputDetect()
    {
        if (int.Parse(input.text) > 0)
        {
            inventory.AcquireItem(FarmingGollem, collecterCount);
            CheckOver();
            collecterCount = int.Parse(input.text);
        }
        else
        {
            inventory.AcquireItem(FarmingGollem, collecterCount);
            input.text = "0";
            collecterCount = 0;
        }

        TotalHurbCount();


    }
    void CheckOver()
    {
        if (int.Parse(input.text) > golem.GollemLeftCount&& int.Parse(input.text) >= collecterCount)
        {
            input.text = golem.GollemLeftCount.ToString();
            inventory.MinItem(FarmingGollem, golem.GollemLeftCount);
        }
        inventory.MinItem(FarmingGollem, int.Parse(input.text));
    }
    public void OneUp()
    {
        if (golem.GollemLeftCount > 0)
        {
            collecterCount++;
            input.text = collecterCount.ToString();
            golem.GollemLeftCount--;
            inventory.MinItem(FarmingGollem, 1);
        }
        TotalHurbCount();
    }
    public void OneDown()
    {
        if (collecterCount > 0)
        {
            collecterCount--;
            input.text = collecterCount.ToString();

            golem.GollemLeftCount++;
            inventory.AcquireItem(FarmingGollem, 1);
        }

        TotalHurbCount();
    }
    public void GoExplore()
    {


        if (collecterCount == 0)
        {
            return;
        }
        GameManager.Instance.POA -= collecterCount / 2 + 5;
        float temp = Time.time * 100f;
        inventory.MinItem(FarmingGollem, collecterCount);
        Random.InitState((int)temp);
        golem.FarmingCount += collecterCount;
        for (int i = 0; i < collecterCount * GolemCollectCount; i++)
        {
            int randomNum = Random.Range(1, 1001);

            if (randomNum <= AhurbP * 10)
            {
                rw.hberry++;
            }
            else if (randomNum <= AhurbP * 10 + BhurbP * 10)
            {
                rw.pmint++;
            }
            else if (randomNum <= AhurbP * 10 + BhurbP * 10 + ChurbP * 10)
            {

                rw.hbam++;
            }
            else if (randomNum <= AhurbP * 10 + BhurbP * 10 + ChurbP * 10 + DhurbP * 10)
            {

                rw.dgrass++;
            }

        }
        collecterCount = 0;
        input.text = "0";

        isExplore = true;
        cover.SetActive(true);

    }
    void TotalHurbCount()
    {
        if (collecterCount > 0)
        {
            totalHurb.text = (collecterCount * GolemCollectCount).ToString() + "개 채집";
        }
        else
        {
            totalHurb.text = "준비 완료";
        }

    }
    public void ResetCollect()
    {
        isExplore = false;
        cover.SetActive(false);
    }
}
