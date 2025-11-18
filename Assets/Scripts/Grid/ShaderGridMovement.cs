using UnityEngine;


public class ShaderGridMovement : MonoBehaviour
{
    public static ShaderGridMovement instance;
    public Camera mainCamera;
    public float cellSize = 1f;
    public int gridWidth = 10;
    public int gridHeight = 10;
    private Plane groundPlane;
    private bool isDragging = false;
    private TetrisObject activeTetris;
    public bool[,] occupied;
    public Material planeMaterial;


    void Awake()
    {
        instance = this;
        occupied = new bool[gridWidth, gridHeight];
    }
    void Start()
    {

        if (mainCamera == null)
            mainCamera = Camera.main;
        groundPlane = new Plane(Vector3.up, Vector3.zero);
    }


    void Update()
    {
        if (activeTetris == null)
            return;
        HandleDrag();
    }


    public void SetActiveTetris(TetrisObject tetris)
    {
        activeTetris = tetris;
    }


    void HandleDrag()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);


        if (Input.GetMouseButtonDown(0))
        {

            if (Physics.Raycast(ray, out RaycastHit hit, 100f, 1 << 6))
            {
                if (hit.collider.transform.root.gameObject == activeTetris.gameObject)
                {
                    isDragging = true;
                }
            }
        }


        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            if (Input.GetMouseButtonUp(0))
            {
                isDragging = false;

                TetrisObject t = activeTetris;
                if (t != null && !t.locked)
                {
                    PathManager.instance.RecalculateTemporaryPaths(activeTetris);

                }
            }

        }


        if (!isDragging)
        {
            planeMaterial.SetFloat("_SphereMaskRadius", -5f);

            return;
        }


        if (!groundPlane.Raycast(ray, out float enter))
            return;


        Vector3 hitPoint = ray.GetPoint(enter);


        int x = Mathf.RoundToInt(hitPoint.x / cellSize);
        int y = Mathf.RoundToInt(hitPoint.z / cellSize);


        GridMath.ClampToGrid(activeTetris, ref x, ref y, gridWidth, gridHeight, cellSize);


        Vector3 target = new Vector3(x * cellSize, activeTetris.heightOffset, y * cellSize);


        activeTetris.transform.position = Vector3.Lerp(
        activeTetris.transform.position,
        target,
        Time.deltaTime * 20f
        );

        PathManager.instance.RecalculateTemporaryPaths(activeTetris);

        planeMaterial.SetFloat("_SphereMaskRadius", 0f);
        Vector3 center = GetBlockCenter(activeTetris);
        planeMaterial.SetVector("_SphereMaskPosition", center);


    }
    private Vector3 GetBlockCenter(TetrisObject t)
    {
        Transform cubes = t.transform.GetChild(0);

        Vector3 sum = Vector3.zero;
        int count = 0;

        foreach (Transform cube in cubes)
        {
            sum += cube.position;   // world space cube pozisyonları
            count++;
        }

        if (count == 0) return t.transform.position;

        Vector3 center = sum / count;

        // Y düzlemi için sabitle
        center.y = 0f;

        return center;
    }


    public bool[,] GetTemporaryGridWith(TetrisObject t)
    {
        int w = gridWidth;
        int h = gridHeight;

        // 🔹 orijinal occupied dizisini kopyala
        bool[,] temp = new bool[w, h];
        System.Array.Copy(occupied, temp, occupied.Length);

        // 🔹 aktif tetris blok hücrelerini geçici doldur
        Transform cubes = t.transform.GetChild(0);
        foreach (Transform cube in cubes)
        {
            Vector3 wp = cube.position;
            int x = Mathf.RoundToInt(wp.x / cellSize);
            int y = Mathf.RoundToInt(wp.z / cellSize);

            if (x >= 0 && y >= 0 && x < w && y < h)
                temp[x, y] = true;
        }

        return temp;
    }

}