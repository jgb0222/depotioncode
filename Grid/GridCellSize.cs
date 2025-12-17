using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridCellSize : MonoBehaviour
{
    private void Awake() // 그디르 셀의 크기 설정
    {
        transform.localScale = new Vector3(GameManager.Instance.gridSize.cellSize - GameManager.Instance.gridSize.cellSpacing, 1 - GameManager.Instance.gridSize.cellSpacing, 1); // 그리드 크기 자동 조절
        transform.localPosition = new Vector3(GameManager.Instance.gridSize.cellSize / 2-transform.localPosition.x, 0.5f, 0);
    }
}
