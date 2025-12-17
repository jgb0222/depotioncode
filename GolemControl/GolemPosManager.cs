using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;

public class GolemPosManager : MonoBehaviour // 골렘의 배치 위치를 지정한다.
{
    [Header("UI")]
    public Text GolemLeftText;
    public Text GolemLeftShortText;
    public Text GolemLeftLongText;
    public Text GolemRightShortText;
    public Text GolemRightLongText;
    [Header("Parent")]
    public Transform GolemLeftParent;
    public Transform GolemLeftLongParent;
    public Transform GolemLeftShortParent;
    public Transform GolemRightLongParent;
    public Transform GolemRightShortParent;

    Transform temp;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        GolemLeftText.text = GolemLeftParent.childCount.ToString("00");
        GolemLeftLongText.text = GolemLeftLongParent.childCount.ToString("00");
        GolemLeftShortText.text = GolemLeftShortParent.childCount.ToString("00");
        GolemRightLongText.text = GolemRightLongParent.childCount.ToString("00");
        GolemRightShortText.text = GolemRightShortParent.childCount.ToString("00");
    }
    public void GolemRightLongAdd() // 우측 원거리 추가
    {
        if (GolemLeftParent.childCount != 0)
        {
            temp = GolemLeftParent.GetChild(0);
            temp.parent = GolemRightLongParent;
        }
    }
    public void GolemRightLongRemove() // 제거
    {
        if (GolemRightLongParent.childCount != 0)
        {
            temp = GolemRightLongParent.GetChild(0);
            temp.parent = GolemLeftParent;
        }
    }
    public void GolemRightShortAdd() // 우측 근거리 추가
    {
        if (GolemLeftParent.childCount != 0)
        {
            temp = GolemLeftParent.GetChild(0);
            temp.parent = GolemRightShortParent;
        }
    }
    public void GolemRightSortRemove() // 제거
    {
        if (GolemRightShortParent.childCount != 0)
        {
            temp = GolemRightShortParent.GetChild(0);
            temp.parent = GolemLeftParent;
        }
    }
    public void GolemLeftLongAdd() // 좌측 원거리 추가
    {
        if (GolemLeftParent.childCount != 0)
        {
            temp = GolemLeftParent.GetChild(0);
            temp.parent = GolemLeftLongParent;
        }
    }
    public void GolemLeftLongRemove() // 제거
    {
        if (GolemLeftLongParent.childCount != 0)
        {
            temp = GolemLeftLongParent.GetChild(0);
            temp.parent = GolemLeftParent;
        }
    }
    public void GolemLeftShortAdd() // 좌측 근거리 추가 
    {
        if (GolemLeftParent.childCount != 0)
        {
            temp = GolemLeftParent.GetChild(0);
            temp.parent = GolemLeftShortParent;
        }
    }
    public void GolemLeftShortRemove() // 제거
    {
        if (GolemLeftShortParent.childCount != 0)
        {
            temp = GolemLeftShortParent.GetChild(0);
            temp.parent = GolemLeftParent;
        }
    }
}
