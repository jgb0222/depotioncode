using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class ShootPoint : MonoBehaviour // 발사 지점의 점 나타냄
{
    public Collider2D[] CheckEmpty = null; 
    public float land;

    public Vector3 pos;
    public Vector3 lpos;
    public Vector3 rpos;

    float gridSizeMinValue; 

    float gridSizeMaxValue;
    float buildinggridSizeMinValue;
    float buildinggridSizeMaxValue;
    public float gridSize;

    public float effectRange;

    float targetPosition;

    public Collider2D[] GridBuilding;
    public Collider2D GridTower;

    public bool isTower;
    public bool isbarri;
    float halfRange;

    public int floorNum;
    public bool reloaded;
    // Start is called before the first frame update
    void Start()
    {
        gridSize = GameManager.Instance.gridSize.cellSize;
        gridSizeMinValue = GameManager.Instance.gridSize.min;
        gridSizeMaxValue = GameManager.Instance.gridSize.max;
        buildinggridSizeMinValue = GameManager.Instance.gridSize.buildingMin;
        buildinggridSizeMaxValue = GameManager.Instance.gridSize.buildingMax;
        halfRange = gridSize * 1.5f;
        EffectRangeDefault();
    }

    public void EffectRangeDefault(int a = 3)
    {
        effectRange = a;
    }

    // Update is called once per frame
    void Update()
    {
        if (reloaded) // 재장전이 됐을 경우 점 위치 나타냄
            SetPoints();
    }
    void SetPoints()
    {
        GetPointPosition();
    }

    void GetPointPosition()
    {


        if (isTower) // 타워인 경우
        {
            BuildingPoint();
            BuildingOption();
        }
        else if (isbarri) // 바리게이트인경우 
        {
            BuildingPoint();
            BarriOption();
        }
        else    //공격 포션인 경우
        {
            AttackPoint();
            GetOtherPosition();

        }
    }
    void BuildingPoint() // 건물 포션의 경우 
    {
        if (!Input.GetMouseButton(0)) // 왼쪽 버튼이 눌리지 않을 경우 
        {
            float mouseX = Camera.main.ScreenToWorldPoint(Input.mousePosition).x; // 마우스의 x 값 가져옴
            if (Mathf.FloorToInt(mouseX) > -buildinggridSizeMinValue && Mathf.FloorToInt(mouseX) < buildinggridSizeMinValue)    // 성의 위치일 경우
            {
                targetPosition = Mathf.FloorToInt(mouseX); // 한칸씩 움직임
            }
            else if (mouseX >= buildinggridSizeMinValue && mouseX < buildinggridSizeMaxValue || mouseX < -buildinggridSizeMinValue && mouseX >= -buildinggridSizeMaxValue) // 건물의 그리드 최소값 최대값 사이일 경우
            {
                targetPosition = Mathf.FloorToInt(mouseX / gridSize) * gridSize;// 나머지 제거한 X 값

            }
        }
        if (targetPosition >= buildinggridSizeMinValue || targetPosition < -buildinggridSizeMinValue) // 안쪽 경계를 정함
        {
            if (targetPosition >= -buildinggridSizeMaxValue && targetPosition < buildinggridSizeMaxValue) // 바깥쪽 경계를 정함
            {

                transform.position = new Vector3(targetPosition, land, 0);
            }

        }



        transform.GetChild(0).position = new Vector3(transform.position.x + gridSize / 2f, transform.position.y, transform.position.z); // 중앙 값의 검을 정함
        pos = transform.GetChild(0).position;

    }
    void AttackPoint() // 공격 포션일 경우 위의 코드와 유사하지만 최대그리드의 값이 다르다.
    {
        if (!Input.GetMouseButton(0))
        {
            float mouseX = Camera.main.ScreenToWorldPoint(Input.mousePosition).x;
            if (Mathf.FloorToInt(mouseX) > -gridSizeMinValue && Mathf.FloorToInt(mouseX) < gridSizeMinValue)
            {
                targetPosition = Mathf.FloorToInt(mouseX);
            }
            else if (mouseX >= gridSizeMinValue && mouseX < gridSizeMaxValue || mouseX < -gridSizeMinValue && mouseX >= -gridSizeMaxValue)
            {
                targetPosition = Mathf.FloorToInt(mouseX / gridSize) * gridSize;// 나머지 제거한 X 값

            }
        }

        if (targetPosition >= gridSizeMinValue || targetPosition < -gridSizeMinValue) // 안쪽 경계를 정함
        {
            if (targetPosition >= -gridSizeMaxValue && targetPosition < gridSizeMaxValue) // 바깥쪽 경계를 정함
            {

                transform.position = new Vector3(targetPosition, land, 0);
            }

        }



        transform.GetChild(0).position = new Vector3(transform.position.x + gridSize / 2f, transform.position.y, transform.position.z);
        pos = transform.GetChild(0).position;

    }
    void GetOtherPosition() // 좌 우측 두점의 위치 값을 지정한다.
    {

        if (pos.x - halfRange >= -gridSizeMaxValue && pos.x - halfRange <= -gridSizeMinValue || pos.x - halfRange >= gridSizeMinValue && pos.x - gridSize * halfRange <= gridSizeMaxValue) // 좌측 끝이 아닐 경우 좌측 그리드의 중앙과 좌측 끝 점을 지정한다.
        {
            lpos = pos + new Vector3(-halfRange, 0, 0); 
            transform.GetChild(1).position = pos + new Vector3(-gridSize, 0, 0);
        }

        else // 좌측 끝일 경우 좌측 끝의 값을 가운데 그리드의 끝으로 지정
        {
            lpos = pos + new Vector3(-gridSize / 2, 0, 0); ;
            transform.GetChild(1).position = transform.GetChild(0).position;
        }
        if (pos.x + halfRange >= -gridSizeMaxValue && pos.x + halfRange <= -gridSizeMinValue || pos.x + halfRange >= gridSizeMinValue && pos.x + halfRange <= gridSizeMaxValue) // 우측 끝이 아닐 경우 위의 규칙으로 지정
        {
            rpos = pos + new Vector3(halfRange, 0, 0);
            transform.GetChild(2).position = pos + new Vector3(gridSize, 0, 0);
        }
        else
        {
            transform.GetChild(2).position = transform.GetChild(0).position;
            rpos = pos + new Vector3(gridSize / 2, 0, 0);
        }
    }
    void BuildingGetOtherPosition() // 건물일 경우 좌우측 끝의 값을 구한다.
    {

        if (pos.x - halfRange >= -buildinggridSizeMaxValue && pos.x - halfRange <= -buildinggridSizeMinValue || pos.x - halfRange >= buildinggridSizeMinValue && pos.x - gridSize * halfRange <= buildinggridSizeMaxValue)
        {
            lpos = pos + new Vector3(-halfRange, 0, 0);
            transform.GetChild(1).position = pos + new Vector3(-gridSize, 0, 0);
        }

        else
        {
            lpos = pos + new Vector3(-gridSize / 2, 0, 0); ;
            transform.GetChild(1).position = transform.GetChild(0).position;
        }
        if (pos.x + halfRange >= -buildinggridSizeMaxValue && pos.x + halfRange <= -buildinggridSizeMinValue || pos.x + halfRange >= buildinggridSizeMinValue && pos.x + halfRange <= buildinggridSizeMaxValue)
        {
            rpos = pos + new Vector3(halfRange, 0, 0);
            transform.GetChild(2).position = pos + new Vector3(gridSize, 0, 0);
        }
        else
        {
            transform.GetChild(2).position = transform.GetChild(0).position;
            rpos = pos + new Vector3(gridSize / 2, 0, 0);
        }
    }
    void BuildingOption() // 건물 옵션의 경우 
    {
        int mask1 = 1 << LayerMask.NameToLayer("GridMaster");
        GridBuilding = Physics2D.OverlapAreaAll(new Vector2(lpos.x, GameManager.Instance.land), new Vector2(rpos.x, GameManager.Instance.land + 2), mask1); // 그리드를 관리하는 빌딩의 콜라이더를 가져온다



        if (GridBuilding == null)
        {
            return;

        }
        float highest = -99;
        foreach (Collider2D col in GridBuilding)
        {
            if (highest < col.GetComponent<GridYMaker>().GridFloor)// 가장 높은 그리드의 값을 가져온다.
            {
                highest = col.GetComponent<GridYMaker>().GridFloor;
            }
        }
        GridTower = Physics2D.OverlapCircle(new Vector2(pos.x, GameManager.Instance.land), 2f, mask1);// 중앙점을 가져옴
        if (GridTower == null) // 중앙 점이 없는 경우반환
        {
            return;
        }

        transform.position = new Vector3(targetPosition, transform.position.y + highest * GameManager.Instance.gridSize.LayerHeight, 0);// 높이 있는 점을 포지션의 중앙 값으로 놔둠
        transform.GetChild(0).position = new Vector3(transform.position.x + gridSize / 2f, transform.position.y);
        pos = transform.GetChild(0).position; // 그리드의 중앙을 가리키도록 설정
        BuildingGetOtherPosition();
    }
    void BarriOption() // 버라게이트일 경우 포인트의 위치를 지정한다.
    {
        int mask1 = 1 << LayerMask.NameToLayer("GridMaster");
        GridBuilding = Physics2D.OverlapAreaAll(new Vector2(lpos.x, GameManager.Instance.land), new Vector2(rpos.x, GameManager.Instance.land + 2), mask1);



        if (GridBuilding == null)
        {
            return;

        }
        float highest = 0;
        GridTower = Physics2D.OverlapCircle(new Vector2(pos.x, GameManager.Instance.land), 2f, mask1);
        if (GridTower == null)
        {
            return;
        }

        transform.position = new Vector3(targetPosition, transform.position.y + highest * GameManager.Instance.gridSize.LayerHeight, 0);
        transform.GetChild(0).position = new Vector3(transform.position.x + gridSize / 2f, transform.position.y);
        pos = transform.GetChild(0).position;
        BuildingGetOtherPosition();
    }
    void TowerOption()
    {
        //int mask1 = 1 << LayerMask.NameToLayer("GridMaster");


        ////float high = GridTower.gameObject.GetComponent<GridYMaker>().GridLayer;
        ////floorNum = (int)high;
        //if (GridTower == null)
        //{
        //    return;

        //}

        //transform.position = new Vector3(targetPosition, transform.position.y + high * GameManager.Instance.gridSize.LayerHeight, 0);
        //transform.GetChild(0).position = new Vector3(transform.position.x + gridSize / 2f, transform.position.y);
        //pos = transform.GetChild(0).position;
        //GetOtherPosition();
    }
}
