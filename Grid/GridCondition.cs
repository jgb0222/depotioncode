using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRule;

public class GridCondition : MonoBehaviour
{
    public bool isCenter;
    public LineRenderer li;
    private void Start()
    {
        li = GameObject.FindGameObjectWithTag("Renderer").GetComponent<LineRenderer>();
    }

    private void OnCollisionEnter2D(Collision2D collision) // 충돌이 감지되면 
    {
        float floor = GameManager.Instance.land + transform.parent.parent.GetComponent<GridYMaker>().GridFloor * GameManager.Instance.gridSize.LayerHeight;
        //float Layer = GameManager.Instance.land +transform.parent.parent.GetComponent<GridYMaker>().GridLayer*GameManager.Instance.gridSize.LayerHeight;
        if (collision.transform.tag == "Potion") // 포션인 경우 
        {
            if (collision.transform.GetComponent<Potion>().isTower) // 타워 포션인경우
            {
                GameObject inPotion = Instantiate(collision.gameObject.GetComponent<Potion>().effectAndBuilding, new Vector3(transform.parent.position.x, floor), Quaternion.identity, transform.parent.parent.Find("TowerParent"));
                transform.parent.parent.GetComponent<GridYMaker>().GridFloor++;
            }
            //else if (collision.transform.GetComponent<Potion>().Type == 2 && transform.tag != "Full"&& ISBuilding&& isCenter)
            //{
            //    GameObject inPotion = Instantiate(collision.gameObject.GetComponent<Potion>().effectAndBuilding, new Vector3(transform.parent.position.x, Layer), Quaternion.identity);
            //    transform.tag = "Full";
            //    isCenter = false;
            //}
            else if (collision.transform.GetComponent<Potion>().isBarri) // 바리게이트 포션인 경우
            {
                GameObject inPotion = Instantiate(collision.gameObject.GetComponent<Potion>().effectAndBuilding, new Vector3(transform.parent.position.x, floor), Quaternion.identity, transform.parent.parent.Find("TowerParent"));
                transform.parent.parent.GetComponent<GridYMaker>().GridFloor++;
            }
            else // 공격 포션의 경우
            {
                GameObject inPotion = Instantiate(collision.gameObject.GetComponent<Potion>().effectAndBuilding, new Vector3(transform.parent.position.x, GameManager.Instance.land), Quaternion.identity);
            }
            li.positionCount = 0; // 라인 초기화
            GameObject ex = Instantiate(GameManager.Instance.explosion.potionEx, transform.position + new Vector3(0, 2), Quaternion.identity, transform.parent.parent); // 이펙트 생성
            ex.transform.localScale = new Vector3(6, 6, 6);
            Destroy(ex, 3); // 이펙트 제거
            Destroy(collision.gameObject); // 포션 제거 
            gameObject.SetActive(false); // 비활성화
        }
    }
}