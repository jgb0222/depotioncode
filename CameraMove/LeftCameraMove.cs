using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class LeftCameraMove : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler// 카메라 좌측 이동
{
    bool isMove = false;
    public float speed;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (isMove && transform.parent.position.x > -40 && !GameManager.Instance.isDay)
        {
            transform.parent.position -= new Vector3(speed * Time.deltaTime, 0, 0);
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        isMove = true;
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        isMove = false;
    }
}
