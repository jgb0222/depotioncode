using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridMaker : MonoBehaviour
{
    public GameObject GridCell; // 그리드 만들 오프젝트 추후 게임 메니저에 편입
    public List<GridYMaker> GridList = new List<GridYMaker>(); //그리드 담아놓을 리스트
    public ShootPoint point; // 땅 깊이 가져오기용 추후 게임 매니저로 변경
 
    private void Start()
    {
        MakeGrid();
    }

    void MakeGrid()
    {
        GameObject Grid; // 임시로 그리드 담는 함수
        
        for (float i = GameManager.Instance.gridSize.min; i <= GameManager.Instance.gridSize.max; i += GameManager.Instance.gridSize.cellSize) // 그리드 셀 위치 최소값, 최대값, 간격 설정
        {
            if (i < GameManager.Instance.gridSize.max) // 좌측끝 기준점으로 인해 좌우 간격을 맞추기 위해 사용
            {
                Grid = Instantiate(GridCell, new Vector3(i, GameManager.Instance.land, 0f), Quaternion.identity, transform);// 오브젝트 생성
                GridList.Add(Grid.transform.GetComponent<GridYMaker>());// 그리드 리스트에 추가
            }

            if (i > GameManager.Instance.gridSize.min)// 좌측끝 기준점으로 인해 좌우 간격을 맞추기 위해 사용
            {
                Grid = Instantiate(GridCell, new Vector3(-i, GameManager.Instance.land, 0f), Quaternion.identity, transform); // 오브젝트 생성
                GridList.Add(Grid.transform.GetComponent<GridYMaker>());//그리드 리스트에 추가
            }
        }
    }
}
