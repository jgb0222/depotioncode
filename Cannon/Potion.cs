
using UnityEngine;


public class Potion : MonoBehaviour
{
    // 포션 움직임 관련 변수
    float fxA;
    float fxB;
    float pos;
    bool isfire = false;
    float x = 0;
    public float totalTime;
    float speed;
    public GameObject effectAndBuilding;
    public bool isTower;
    public bool isCenter;
    public bool isBarri;
    
    public float rotateSpeed;
    public int high;
    public void xyGraph(float a, float b, float pos, bool fire, int high)
    {
        this.fxA = a; this.fxB = b; this.pos = pos;
        this.isfire = fire; this.high = high;
    }


    // Start is called before the first frame update
    void Start()
    {

    }

    private void Update()
    {
        if (isfire)
            BulletMove();

    }
    void BulletMove() // 포션 이동 함수
    {
        speed = pos / totalTime;

        x += Time.deltaTime * speed;
        Debug.Log(high);
        Debug.Log(GameManager.Instance.land + high * 6);
        if (Mathf.Abs(x) > 6)
        {
            transform.position = new Vector3(x, Mathf.Max(fxA * Mathf.Pow(x, 2) + fxB * x, GameManager.Instance.land+high*6), 0);
        }
        else
        {
            transform.position = new Vector3(x, Mathf.Max(fxA * Mathf.Pow(x, 2) + fxB * x, GameManager.Instance.land), 0);
        }
        
        transform.rotation = Quaternion.Euler(0, 0, transform.rotation.eulerAngles.z + rotateSpeed * Time.deltaTime);
    }
}
