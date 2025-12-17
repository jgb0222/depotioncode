
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameManager;


public class CannonShoot : MonoBehaviour
{
    public Potion nextPotion;

    public Potion Potion = null;

    public Transform dot;
    float x;    // 대포 바라보는 위치 a 값
    float y;    // 대포 바라보는 위치 b 값
    float x2;   // 왼쪽 a 값
    float y2;   // 왼쪽 b 값
    float x3;   // 오른쪽 a 값
    float y3;   // 오른쪽 b 값
    public float gridmin; // 그리드 최소값
    public float gridmax; // 그리드 최대값
    Vector3 cannonLook; // 대포 바라보는 지점


    public ShootPoint point; //발사지점 스크립트 가져옴

    //public float max = 150;  

    public GameObject meshobj; // 메시 가지고 있는 게임 오브젝트 가져옴
    Mesh mesh;                 // 메시 오브젝트에서 가져올 함수 선언 
    MeshFilter meshFilter;
    MeshRenderer meshRenderer;
    LineRenderer lineRenderer;
    [SerializeField]            // 메시 랜더러 vertices 값 저장 리스트
    List<Vector3> vertices = new List<Vector3>();
    [SerializeField]            // 메시 랜더러 삼각형그리는 값 저장 리스트
    List<int> triangles = new List<int>();
   // float i; // 포물선 방향 레이어 그릴때 사용
  //  float xn = 0; // 

    Vector3 lCopy;  // 좌측 발사 범위 점
    Vector3 rCopy;  // 우측 발사 범위 점
    bool canShoot;  // 발사 가능 여부
    public float shrinkSpeed; // 줄어드는 속도 조절

    public ItemManager item; // itemManager 가져옴
    public MInventory inventory; // 인번토리 가져옴
    public GridMaker Grid; // 그리드 가져옴
    List<GridYMaker> gridsprite = new List<GridYMaker>(); // 그리드 y Maker 리스트
    [SerializeField]
    Collider2D[] CheckGrid; // 그리드 체트 값 가져옴
    [SerializeField]
    List<GameObject> shootPositions; // 발사 포지션 가져옴

    //[SerializeField]
    //int type;

    Collider2D CenterGrid; // 그리드 중앙 콜라이더 저장

    bool isshooting; // 발사중인지 체크

    GameObject potiong;  // 현재 장전되어 있는 포션 

    private void Start()    // 여러 값들 초기값 지정
    {
        mesh = new Mesh(); // 메시값 초기화
        meshFilter = meshobj.GetComponent<MeshFilter>(); // 메시값을 가진 오브젝트의 메시 필터를 가져옴
        meshRenderer = meshobj.GetComponent<MeshRenderer>(); // 메시 렌더러를 가져옴
        lineRenderer = meshobj.GetComponent<LineRenderer>(); // 라인 랜더러를 가져옴
        gridsprite = Grid.GridList; // 그리드 메이커의 그리드 리스트 값을 gridsprite에 대입함
        gridmin = GameManager.Instance.gridSize.min; // 그리드의 최소값을 가져옴
        gridmax = GameManager.Instance.gridSize.max; // 그리드의 최대 값을 가져옴

    }
    private void Update()
    {
        CannonContoller();



    }

    void CannonContoller() // 대포의 조준점 컨트롤 스크립트
    {
        if (nextPotion == null) // 다음에 나타날 포션이 없을때 메시 렌더러를 끄고 대포 조준점활성화스크립트의 재장전 값을 false로 한다.
        {
            meshRenderer.enabled = false;
            point.reloaded = false;
            return;
        }
        point.reloaded = true;
        if (Input.GetMouseButtonDown(1))    // 마우스 우클릭을 진행했을때 장전된 포션의 장전을 해제한다.
        {
            meshRenderer.enabled = false;
            point.reloaded = false;
            nextPotion = null;
            inventory.AcquireItem(item);
            Destroy(potiong);
            potiong = null;
            isshooting = false;

        }

        meshRenderer.material.color = new Color(1, 1, 0, 42 / 255f); // 조준칸의 기본 색 설정

        if (Potion != null) // 포션이 널 값이 아닐경우 포션의 기본값을 point에 넘기고 그리드 관리 오브젝트를 가져온다.
        {
            point.isTower = Potion.isTower;
            point.isbarri = Potion.isBarri;
            int mask1 = 1 << LayerMask.NameToLayer("GridMaster");
            CheckGrid = Physics2D.OverlapAreaAll(new Vector2(lCopy.x, GameManager.Instance.land), new Vector2(rCopy.x, GameManager.Instance.land + 2), mask1);

            if (CheckGrid == null) // 가져올 마스터 오브젝트가 없는 경우 리턴한다.
            {

                return;

            }
            foreach (GridYMaker spr in gridsprite) // 그리드를 나타내는 모든 그리드의 값을 초기화 시켜준다.
            {
                foreach (SpriteRenderer spr2 in spr.spriteList)
                {
                    spr2.gameObject.SetActive(false);
                    spr2.enabled = true;
                    spr2.GetComponent<GridCondition>().isCenter = false;
                }
            }
            if (Potion.isTower) // 포션의 속성이 타워일 경우 BuildingOption을 실행한다.
            {
                BuildingOption(); 

            }
            else if (Potion.isBarri) // 포션의 속성이 바리게이트일 경우 BarriOption을 실행한다.
            {
                BarriOption();
            }
            else // 둘다 아닐경우 AttackOption을 실행한다.
            {
                AttackOption(); 
            }


            MeshRender();

            if (canShoot == false) // 발사할 수 없을 경우 메시 랜더러의 색깔을 붉은색으로 한다.
            {
                meshRenderer.material.color = new Color(1, 0, 0, 42 / 255f);

            }
            else    // 아닐경우 Shoot 함수를 실행시키고 마우스의 현재 x좌표의 값에 따른 if문을 실행한다.
            {

                Shoot();
                float mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition).x;
                if (Input.GetMouseButtonDown(0) && mouse > gridmin && mouse < gridmax || Input.GetMouseButtonDown(0) && mouse < -gridmin && mouse > -gridmax) // 마우스의 현재 좌표값이 그리드의 최소값보다 크고 최대값보다 작은 위치에 있고 마우스 좌측 버튼이 눌렀을을 경우 isshooting을 true값으로 설정한다.
                {
                    isshooting = true;

                }
                if (!(mouse > gridmin && mouse < gridmax || mouse < -gridmin && mouse > -gridmax)) // 마우스의 그리드 최소값과 최대값 사이에 없을 경우 isshootingdmf false로 한다.
                {
                    isshooting = false;
                }
                if (Input.GetMouseButton(0)) // 마우스가 눌리고 있는 경우 Shrink() 함수를 실행한다.
                {
                    Shrink();
                }
            }

        }
        else
        {
            meshRenderer.enabled = false; //Potion값이 null일 경우 메시 렌터러를 끈다.
        }
        if (Input.GetMouseButton(0) && meshRenderer.enabled || isshooting)
        {

        }
        else // 마우스 버튼의 오른쪽 값이 눌리지 않았고 메시 랜더러가 활성화가 아니거나 isshooting이 false일 경우 좌우를 랜더러의 좌우 점을 나타내는 값을 초기화한다.
        {
            lCopy = point.lpos;
            rCopy = point.rpos;
        }

        LIneMake(); // 발사 포물선을 그림
        CannonAngle(transform); // 대포의 발사각을 지정



        if (meshRenderer.enabled == false) // 메시 랜더러가 꺼져 있을 경우에 그리드의 스프라이트들을 현재 발사 위치를 제외하고 전부 끔
        {
            foreach (GridYMaker spr in gridsprite) 
            {
                foreach (SpriteRenderer spr2 in spr.spriteList)
                {
                    if (spr2.enabled)
                        spr2.gameObject.SetActive(false);

                }
            }
        }
    }

    void BuildingOption() // 포탑일 경우
    {
        CenterGrid = point.GridTower;  // 포인트의 그리드 타워 값을 가져온다
        if (CenterGrid == null) // 업을 경우 반환한다.
        {
            return;
        }
        canShoot = true; // 발사 가능이라고 판단
        shootPositions.Clear(); // 발사 위치들 초기화

        foreach (BoxCollider2D gridMake in CheckGrid) // 그리드 줄관리 오브젝트의 코라이더를 가져온다
        {

            GridYMaker makeGrid = gridMake.GetComponent<GridYMaker>(); //makeGrid 설정

            if (!makeGrid.ismax && makeGrid.GridFloor < makeGrid.max) // 그리드의 값이 최대가 아니고 그리드의 바닥의 값이 그리드의 최대 값보다 작을 경우
            {
                shootPositions.Add(makeGrid.spriteList[makeGrid.GridFloor].gameObject); // 발사 위치 리스트에 해당 층에 해당하는 그리드의 값을 가져온다.
                makeGrid.spriteList[makeGrid.GridFloor].gameObject.SetActive(true); // 해당 그리드르 켠다.
            }
        }
        if (CenterGrid.GetComponent<GridYMaker>().ismax) // 꽉찬경우 발사가 불가능이라고 판단
        {
            canShoot = false;
        }

    }
    void BarriOption() // BuildingOption과 유사하나 1층인 경우만 건설 가능하도록 설정
    {
        canShoot = true;
        shootPositions.Clear();
        CenterGrid = point.GridTower;
        if (CenterGrid == null)
        {
            return;
        }


        foreach (BoxCollider2D gridMake in CheckGrid)
        {

            GridYMaker makeGrid = gridMake.GetComponent<GridYMaker>();
            if (makeGrid.GridFloor == 0)
            {
                shootPositions.Add(makeGrid.spriteList[makeGrid.GridFloor].gameObject);
                makeGrid.spriteList[makeGrid.GridFloor].gameObject.SetActive(true);
            }
        }
        if (CenterGrid.GetComponent<GridYMaker>().GridFloor > 0)
        {
            canShoot = false;
        }

    }
    void AttackOption() // 어디든 발사 가능하도록 설정
    {
        shootPositions.Clear();

        foreach (BoxCollider2D gridMake in CheckGrid)
        {

            GridYMaker makeGrid = gridMake.GetComponent<GridYMaker>();
            shootPositions.Add(makeGrid.spriteList[0].gameObject);
            makeGrid.spriteList[0].gameObject.SetActive(true);
        }
        canShoot = true;
    }
    //void TowerOption()
    //{
        //if (point.GridTower == null)
        //{
        //    return;
        //}
        //Debug.Log("on");
        //if (Input.GetKeyDown(KeyCode.W))
        //{
        //    //point.GridTower.GetComponent<GridYMaker>().GridLayer++;
        //}
        //else if (Input.GetKeyDown(KeyCode.S))
        //{
        //    //point.GridTower.GetComponent<GridYMaker>().GridLayer--;
        //}
        //shootPositions.Clear();
        //foreach (BoxCollider2D gridMake in CheckGrid)
        //{

        //    GridYMaker makeGrid = gridMake.GetComponent<GridYMaker>();
        //    shootPositions.Add(makeGrid.spriteList[point.floorNum].gameObject);
        //    makeGrid.spriteList[point.floorNum].gameObject.SetActive(true);
        //}
        //foreach (GridYMaker spr in gridsprite)
        //{
        //    bool isactive = false;
        //    foreach (SpriteRenderer spr2 in spr.spriteList)
        //    {

        //        foreach (GameObject enable in shootPositions)
        //        {
        //            if (enable.transform.parent.parent.gameObject == point.GridTower.gameObject)
        //            {
        //                enable.GetComponent<GridCondition>().isCenter = true;
        //            }
        //            if (spr2.gameObject == enable)
        //            {
        //                isactive = true;
        //            }
        //        }

        //    }
        //    if (!isactive)
        //    {

        //        spr.GridLayer = 0;
        //    }
        //}
    //}
    void LIneMake() // 발사 위치 선 그리는 함수
    {
        float dotLength = Mathf.Abs(point.pos.x - lCopy.x) / 4;
        Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        if (mouse.x > gridmin || mouse.x < -gridmin)
        {
            dot.position = new Vector3(-(point.pos.x / 8f), GameManager.Instance.land, 0);
            yeanleap(dot.position.x, dot.position.y, point.pos.x, point.pos.y, out x, out y);




        }
        else
        {
            dot.position = new Vector3(-(mouse.x / 4f), point.pos.y, 0);
            yeanleap(dot.position.x, dot.position.y, mouse.x, point.pos.y, out x, out y);
        }


    }

    void yeanleap(float x1, float y1, float x2, float y2, out float outx, out float outy) // 연립 방정식으로 포션의 발사 포물선을 그린다.
    {

        float a = Mathf.Pow(x1, 2);
        float b = x1;
        float p = y1;
        float c = Mathf.Pow(x2, 2);
        float d = x2;
        float q = y2;


        outy = ((a * q) - (p * c)) / ((a * d) - (b * c));
        outx = ((p * d) - (b * q)) / ((a * d) - (b * c));
    }

    void CannonAngle(Transform obj) // 대포의 발사 각을 구한다.
    {
        float mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition).x;
        float angle1 = 0;

        if (mouse > 0)
        {
            cannonLook = new Vector3(0.1f, x * 0.01f + y * 0.1f, 0f);

        }
        else if (mouse < 0)
        {
            cannonLook = new Vector3(-0.1f, x * 0.01f + y * -0.1f, 0f);

        }
        if (cannonLook.y > 0.1)
        {
            angle1 = Mathf.Atan2(cannonLook.y - obj.position.y, cannonLook.x - obj.position.x) * Mathf.Rad2Deg;
            obj.rotation = Quaternion.AngleAxis(angle1, Vector3.forward);

        }



    }
    void Shoot() // 포션을 발사한다.
    {

        if (Input.GetMouseButtonUp(0) && shootPositions.Count != 0 && meshRenderer.enabled && isshooting) // 마우스 외쪽 버튼을 땠고 발사 위치의 개수가 0이 나이며 메시 랜더러가 활성화이고 발사중일 경우
        {

            float shoota, shootb;
            int shootnum = Random.Range(0, shootPositions.Count); // 발사 위치리스트안에서 랜덤으로 값을 고른다.
            Vector3 shootpos = shootPositions[shootnum].transform.GetChild(0).position;
            yeanleap(dot.position.x, dot.position.y, shootpos.x, shootpos.y, out shoota, out shootb); // 포물선을 그린다.
            LineRender(shootpos, shoota, shootb); //착탄 궤적 보이는 옵션
            float mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition).x; // 마우스의 x 좌표를 가져온다
            foreach (GameObject spr in shootPositions) // 발사 예상 위치의 스프라이트를 전부 끈다
            {
                spr.SetActive(false);
            }
            shootPositions[shootnum].SetActive(true); // 현재 발사 위치의 스프라이트를 true로 하고
            shootPositions[shootnum].GetComponent<SpriteRenderer>().enabled = false;  // 스프라이트 렌터러를 끈다.
            if (Potion.isBarri) // 바리게이트 포션인 경우 
            {
                shootPositions[shootnum].transform.parent.parent.GetComponent<GridYMaker>().isbarri = true; // 현재 그리드의 위치에 바리게이트가 있음을 설정한다.
            }
            if (Potion != null) // 포션의 값이 없을 경우 
            {
                if (mouse > gridmin && mouse < gridmax || mouse < -gridmin && mouse > -gridmax) // 마우스가 현재 그리드 내부에 있는경우 
                {

                    GameObject shell = transform.GetChild(1).gameObject;
                    Debug.Log(shootPositions[shootnum].transform.parent.GetSiblingIndex()-2);
                    shell.GetComponent<Potion>().xyGraph(shoota, shootb, shootpos.x, true, shootPositions[shootnum].transform.parent.GetSiblingIndex()-2); // 포션에 ax제곱 bx 그래프의 a값과 b 값 , 도착 위치, 발사 시작, 현재 그리드의 위치 값을 전달한다.
                    Potion = null;  // 포션을 null로 만든다.
                    isshooting = false; // 발사중이 아님을 설정한다.
                    nextPotion = null; // 다음 포션을 없앤다.
                }
            }

        }
    }

    public void ReloadPotion() // 포션 재장전 함수
    {
        if (nextPotion == null)
        {
            
            return;
        }

        potiong = Instantiate(nextPotion.gameObject, transform.position, Quaternion.identity, transform);

        Potion = nextPotion;
    }


    void MeshRender() // 매시 랜더러를 그림
    {
        yeanleap(dot.position.x, dot.position.y, lCopy.x, lCopy.y, out x2, out y2);
        yeanleap(dot.position.x, dot.position.y, rCopy.x, rCopy.y, out x3, out y3);

        if (point.pos.x > gridmin || isshooting)
        {
            Mesh();
        }
        else if (point.pos.x < -gridmin)
        {
            Mesh();
        }
        else
        {
            meshRenderer.enabled = false;
            return;
        }
        CreateProceduralMesh();

        meshRenderer.enabled = true;
    }
    //void Mesh(int type)
    //{
    //    if (Mathf.Min(Mathf.Abs(lCopy.x), Mathf.Abs(rCopy.x)) < 8)
    //    {
    //        return;
    //    }
    //    int numsave = 1;
    //    SetUPMeshData(x2, y2, x3, y3, type, out i);
    //    while (true)
    //    {
    //        if (Mathf.Abs(i) >= Mathf.Max(Mathf.Abs(lCopy.x), Mathf.Abs(rCopy.x)) - 2f)
    //        {
    //            if (point.pos.x > 0)
    //            {
    //                vertices.Add(new Vector3(xn, x3 * Mathf.Pow(xn, 2) + y3 * xn));

    //            }
    //            else
    //            {
    //                vertices.Add(new Vector3(xn, x2 * Mathf.Pow(xn, 2) + y2 * xn));

    //            }
    //            vertices.Add(lCopy);
    //            vertices.Add(rCopy);


    //            triangles.Add(vertices.Count - 1);
    //            triangles.Add(vertices.Count - 2);
    //            triangles.Add(vertices.Count - 3);

    //            vertices.Add(new Vector3(lCopy.x, GameManager.Instance.land));
    //            vertices.Add(new Vector3(rCopy.x, GameManager.Instance.land));

    //            triangles.Add(vertices.Count - 4);
    //            triangles.Add(vertices.Count - 3);
    //            triangles.Add(vertices.Count - 2);
    //            triangles.Add(vertices.Count - 3);
    //            triangles.Add(vertices.Count - 1);
    //            triangles.Add(vertices.Count - 2);
    //            xn = 0;
    //            break;
    //        }
    //        if (Mathf.Abs(i) <= Mathf.Min(Mathf.Abs(lCopy.x), Mathf.Abs(rCopy.x)))
    //        {
    //            setMeshData(x2, y2, x3, y3, type, numsave, out i);
    //        }
    //        else
    //        {

    //            if (point.pos.x > 0)
    //            {
    //                setMeshDataEndPlus(x2, y2, x3, y3, type, numsave, out i);
    //            }
    //            else
    //            {
    //                setMeshDataEndMinus(x2, y2, x3, y3, type, numsave, out i);
    //            }
    //        }
    //        numsave += 2;
    //    }

    //}
    void Mesh() // 메시 랜더러를 그림
    {
        vertices.Add(new Vector3(lCopy.x, GameManager.Instance.land));
        vertices.Add(new Vector3(rCopy.x, GameManager.Instance.land));
        vertices.Add(new Vector3(lCopy.x, 35));
        vertices.Add(new Vector3(rCopy.x, 35));
        triangles.Add(2);
        triangles.Add(1);
        triangles.Add(0);
        triangles.Add(2);
        triangles.Add(3);
        triangles.Add(1);

    }

    //void setMeshData(float a1, float b1, float a2, float b2, float type, int num, out float xcount)
    //{
    //    xcount = xn;
    //    xn = xcount + Time.deltaTime * type;
    //    vertices.Add(new Vector3(xn, a1 * Mathf.Pow(xn, 2) + b1 * xn));
    //    vertices.Add(new Vector3(xn, a2 * Mathf.Pow(xn, 2) + b2 * xn));

    //    triangles.Add(num + 2);
    //    triangles.Add(num);
    //    triangles.Add(num + 1);
    //    triangles.Add(num + 3);
    //    triangles.Add(num + 2);
    //    triangles.Add(num + 1);
    //}
    //void setMeshDataEndPlus(float a1, float b1, float a2, float b2, float type, int num, out float xcount)
    //{
    //    xcount = xn;
    //    xn = xcount + 1 * type;
    //    vertices.Add(lCopy);
    //    vertices.Add(new Vector3(xn, a2 * Mathf.Pow(xn, 2) + b2 * xn));


    //    triangles.Add(num + 3);
    //    triangles.Add(num + 2);
    //    triangles.Add(num + 1);
    //}
    //void setMeshDataEndMinus(float a1, float b1, float a2, float b2, float type, int num, out float xcount)
    //{
    //    xcount = xn;
    //    xn = xcount + Time.deltaTime * type;
    //    vertices.Add(new Vector3(xn, a1 * Mathf.Pow(xn, 2) + b1 * xn));
    //    vertices.Add(rCopy);

    //    triangles.Add(num + 2);
    //    triangles.Add(num);
    //    triangles.Add(num + 1);

    //}
    //void SetUPMeshData(float a1, float b1, float a2, float b2, float type, out float xcount)
    //{
    //    xcount = xn;
    //    xn = xcount + 0.5f * type;
    //    vertices.Add(new Vector3(xcount, a2 * Mathf.Pow(xcount, 2) + b2 * xcount));
    //    vertices.Add(new Vector3(xn, a1 * Mathf.Pow(xn, 2) + b1 * xn));
    //    vertices.Add(new Vector3(xn, a2 * Mathf.Pow(xn, 2) + b2 * xn));
    //    triangles.Add(0);
    //    triangles.Add(1);
    //    triangles.Add(2);
    //}
    void CreateProceduralMesh() // 메시 랜더러 생성
    {
        mesh.Clear();
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        meshFilter.mesh = mesh;
        mesh.RecalculateBounds();
        mesh.RecalculateNormals();
        vertices.Clear();
        triangles.Clear();

    }

    void LineRender(Vector3 endPosition, float a, float b) // 궤적 그리는 함수
    {
        LineClear();
        float x = 0;
        if (point.pos.x > 0)
        {
            while (x < endPosition.x)
            {
                lineRenderer.positionCount++;
                lineRenderer.SetPosition(lineRenderer.positionCount - 1, new Vector3(x, a * Mathf.Pow(x, 2) + b * x));

                x += Time.deltaTime;
            }
        }
        else
        {
            while (x > endPosition.x)
            {
                lineRenderer.positionCount++;
                lineRenderer.SetPosition(lineRenderer.positionCount - 1, new Vector3(x, a * Mathf.Pow(x, 2) + b * x));

                x -= Time.deltaTime;
            }
        }

    }
    void LineClear() // 선 제거
    {
        lineRenderer.positionCount = 0;
    }

    void Shrink() // 예상 발사 위치 줄어들도록 설정
    {
        List<Collider2D> shootPos = new List<Collider2D>(); // 발사 위치 초기화
        if (lCopy.x > point.pos.x - point.gridSize / 2) // lCopy의 x 값이 그리드 한칸의 크기보다 작아졌을때
        {
            meshRenderer.material.color = new Color(0, 1, 0, 42 / 255f); // 메시 랜더러의 색깔을 초록색으로 설정
        }

        if ((point.pos.x - lCopy.x) < point.gridSize / 4)   // lCpoy의 값돠 중심 점의 값의 차이가 그리드 사이즈의 1/4가 돼었을때 발사 실패를 나타냄
        {
            Potion = null;
            meshRenderer.material.color = new Color(1, 0, 0, 42 / 255f);
            shootPos = new List<Collider2D>();
            meshRenderer.enabled = false;
            isshooting = false;
            point.reloaded = false;
            Destroy(potiong);
            potiong = null;
            nextPotion = null;
            return;

        }
        if (point.lpos.x == point.pos.x - point.gridSize / 2) // 좌측 끝 벽일 경우 한쪽만 줄어들다가 양쪽다 줄어들게
        {
            rCopy -= new Vector3(Time.deltaTime * shrinkSpeed, 0);
            if ((point.pos.x - lCopy.x) >= (rCopy.x - point.pos.x))
            {
                lCopy += new Vector3(Time.deltaTime * shrinkSpeed, 0);
            }

        }
        else if (point.rpos.x == point.pos.x + point.gridSize / 2) // 우측 끝일 경우 한쪽만 줄어들다가 양쪽 다 줄어들게
        {
            lCopy += new Vector3(Time.deltaTime * shrinkSpeed, 0);
            if ((point.pos.x - lCopy.x) <= (rCopy.x - point.pos.x))
            {
                rCopy -= new Vector3(Time.deltaTime * shrinkSpeed, 0);
            }
        }
        else // 끝이 아닐경우 전부다 줄어들게
        {
            rCopy -= new Vector3(Time.deltaTime * shrinkSpeed, 0);
            lCopy += new Vector3(Time.deltaTime * shrinkSpeed, 0);
        }
        //int mask = 1 << LayerMask.NameToLayer("Grid");
        //shootPositions = Physics2D.OverlapAreaAll(new Vector2(lCopy.x, lCopy.y), new Vector2(rCopy.x, rCopy.y + 2),mask);

    }


}
