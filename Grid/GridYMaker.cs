using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GridYMaker : MonoBehaviour // 그리드 세로줄 제작 현재 타워의 높이가 얼마인지 설정
{
    public int GridFloor;
    public GameObject Grid;
    public List<SpriteRenderer> spriteList = new List<SpriteRenderer>();
    public int max;
    public bool ismax;
    public bool isbarri;
    public GameObject hpbar;
    
    // Start is called before the first frame update
    void Start()
    {
        for (float i = GameManager.Instance.land; i < GameManager.Instance.gridSize.HightMax; i += GameManager.Instance.gridSize.LayerHeight)
        {

            GameObject grid = Instantiate(Grid, transform);
            grid.transform.position = new Vector3(transform.position.x, i, 0);
            spriteList.Add(grid.transform.GetChild(0).GetComponent<SpriteRenderer>());
            grid.transform.GetChild(0).gameObject.SetActive(false);
            ++max;
        }
        hpbar = Instantiate(GameManager.Instance.hpBar, Camera.main.WorldToScreenPoint(transform.position + new Vector3(3,-4,0)),Quaternion.identity);
        hpbar.transform.SetParent(GameManager.Instance.Hpbarcanvas);
    }

    // Update is called once per frame
    void Update()
    {
        hpbar.transform.position = Camera.main.WorldToScreenPoint(transform.position + new Vector3(3, -4, 0));
        if (GridFloor > max - 1 || isbarri)
        {
            ismax = true;
        }
        else
        {
            ismax = false;
        }
        if (transform.Find("TowerParent").childCount == 0)
        {
            GridFloor = 0;
        }
    }
}
