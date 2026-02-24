using UnityEngine;
using UnityEditor;
using UnityEngine.EventSystems;

public class ShaderGridMovement : MonoBehaviour
{
    public static ShaderGridMovement instance;
    public Camera mainCamera;
    public float cellSize = 1f;
    public int gridWidth = 10;
    public int gridHeight = 10;
    private Plane groundPlane;
    private bool isDragging = false;
    [HideInInspector]
    public TetrisObject activeTetris;
    
    private TurretObject activeTurret;
    public bool[,] occupied;
    public bool[,] hasTurret; // 🆕 Taret grid'i
    public Material planeMaterial;
    public bool hideNumbersInEditor = false;

    void Awake()
    {
        instance = this;
        occupied = new bool[gridWidth, gridHeight];
        hasTurret = new bool[gridWidth, gridHeight]; // 🆕 Taret grid'ini de başlat
    }

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
        groundPlane = new Plane(Vector3.up, Vector3.zero);
    }

    void Update()
    {
        if (activeTetris != null || activeTurret != null)
        {
            HandleDrag();
        }
    }

    public void SetActiveTetris(TetrisObject tetris)
    {
        activeTetris = tetris;
        activeTurret = null;
    }

    public void SetActiveTurret(TurretObject turret)
    {
        activeTurret = turret;
        activeTetris = null;
    }

    void HandleDrag()
    {

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            
            CamController.instance.lastMousePos = Input.mousePosition;

            bool hitObject = Physics.Raycast(ray, out RaycastHit hit, 100f, 1 << 6);
            
            // ✅ Eğer doğrudan tetris/turret'e tıkladıysak
            if (hitObject)
            {
                if (activeTetris != null && !activeTetris.locked && hit.collider.transform.root.gameObject == activeTetris.gameObject)
                {
                    isDragging = true;
                    CamController.instance.canMove = false;
                }
                else if (activeTurret != null && !activeTurret.locked && hit.collider.transform.root.gameObject == activeTurret.gameObject)
                {
                    isDragging = true;
                    CamController.instance.canMove = false;
                }
                else
                {
                    CamController.instance.canMove = true;
                }
            }
            // 🆕 Eğer tıklama yere oldu ama tetris/turret'e çok yakınsa yine tut
            else if (groundPlane.Raycast(ray, out float enterDistance))
            {
                Vector3 clickPoint = ray.GetPoint(enterDistance);
                
                // Tetris için yakınlık kontrolü (sadece lock edilmemişse)
                if (activeTetris != null && !activeTetris.locked)
                {
                    Vector3 tetrisCenter = GetBlockCenter(activeTetris);
                    float distance = Vector3.Distance(new Vector3(clickPoint.x, 0, clickPoint.z), 
                                                    new Vector3(tetrisCenter.x, 0, tetrisCenter.z));
                    
                    // Eğer tetris merkezine 2 birim yakınsa tut (offset değeri)
                    if (distance < 2f)
                    {
                        isDragging = true;
                        CamController.instance.canMove = false;
                    }
                    else
                    {
                        CamController.instance.canMove = true;
                    }
                }
                // Turret için yakınlık kontrolü (sadece lock edilmemişse)
                else if (activeTurret != null && !activeTurret.locked)
                {
                    float distance = Vector3.Distance(new Vector3(clickPoint.x, 0, clickPoint.z), 
                      new Vector3(activeTurret.transform.position.x, 0, activeTurret.transform.position.z));
                    
                    // Eğer turret'e 1.5 birim yakınsa tut
                    if (distance < 1.5f)
                    {
                        isDragging = true;
                        CamController.instance.canMove = false;
                    }
                    else
                    {
                        CamController.instance.canMove = true;
                    }
                }
                else
                {
                    CamController.instance.canMove = true;
                }
            }
            else
            {
                CamController.instance.canMove = true;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            // CamController.instance.canMove = false;


            if (activeTetris != null && !activeTetris.locked)
            {
                PathManager.instance.RecalculateTemporaryPaths(activeTetris);
            }

            // 🔴 Turret için shader'ı kapat
            if (activeTurret != null)
            {
                planeMaterial.SetFloat("_SphereMaskRadius", -5f);
            }
        }

        if (!isDragging)
        {
            planeMaterial.SetFloat("_SphereMaskRadius", -5f);
            return;
        }

        if (!groundPlane.Raycast(ray, out float enter))
            return;

        
            CamController.instance.delta = Input.mousePosition -  CamController.instance.lastMousePos;

        Vector3 hitPoint = ray.GetPoint(enter);
        int x = Mathf.RoundToInt(hitPoint.x / cellSize);
        int y = Mathf.RoundToInt(hitPoint.z / cellSize);

        if (activeTetris != null)
        {
            GridMath.ClampToGrid(activeTetris, ref x, ref y, gridWidth, gridHeight, cellSize);
            Vector3 target = new Vector3(x * cellSize, activeTetris.heightOffset, y * cellSize);
            activeTetris.transform.position = Vector3.Lerp(activeTetris.transform.position, target, Time.deltaTime * 20f);

            PathManager.instance.RecalculateTemporaryPaths(activeTetris);

            // 🆕 Drag sırasında sürekli validation kontrol et
            activeTetris.IsCurrentPositionValid();

            planeMaterial.SetFloat("_SphereMaskRadius", 0f);
            Vector3 center = GetBlockCenter(activeTetris);
            planeMaterial.SetVector("_SphereMaskPosition", center);
        }
        else if (activeTurret != null)
        {
            x = Mathf.Clamp(x, 0, gridWidth - 1);
            y = Mathf.Clamp(y, 0, gridHeight - 1);

            Vector3 target = new Vector3(x * cellSize, activeTurret.heightOffset, y * cellSize);
            activeTurret.transform.position = Vector3.Lerp(activeTurret.transform.position, target, Time.deltaTime * 20f);

            planeMaterial.SetFloat("_SphereMaskRadius", 0f);
            planeMaterial.SetVector("_SphereMaskPosition", new Vector3(x * cellSize, 0f, y * cellSize));
        }
    }

    private Vector3 GetBlockCenter(TetrisObject t)
    {
        Transform cubes = t.transform.GetChild(0);
        Vector3 sum = Vector3.zero;
        int count = 0;

        foreach (Transform cube in cubes)
        {
            sum += cube.position;
            count++;
        }

        if (count == 0) return t.transform.position;

        Vector3 center = sum / count;
        center.y = 0f;

        return center;
    }

    public bool[,] GetTemporaryGridWith(TetrisObject t)
    {
        int w = gridWidth;
        int h = gridHeight;

        bool[,] temp = new bool[w, h];
        System.Array.Copy(occupied, temp, occupied.Length);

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


    private void OnDrawGizmos()
    {
        if (gridWidth <= 0 || gridHeight <= 0)
            return;

        Gizmos.color = Color.yellow;

        Vector3 originOffset = new Vector3(-0.5f, 0f, -0.5f);

        // 🔹 Çizgiler
        for (int x = 0; x <= gridWidth; x++)
        {
            Vector3 start = originOffset + new Vector3(x * cellSize, 0f, 0f);
            Vector3 end = originOffset + new Vector3(x * cellSize, 0f, gridHeight * cellSize);
            Gizmos.DrawLine(start, end);
        }

        for (int y = 0; y <= gridHeight; y++)
        {
            Vector3 start = originOffset + new Vector3(0f, 0f, y * cellSize);
            Vector3 end = originOffset + new Vector3(gridWidth * cellSize, 0f, y * cellSize);
            Gizmos.DrawLine(start, end);
        }

        // 🔥 Hücrelerin içine X,Y yazmak
        // Handles.color = Color.white;
        GUIStyle style = new GUIStyle();
        style.normal.textColor = Color.white;
        style.fontSize = 12;

        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                Vector3 cellCenter = originOffset + new Vector3(
                    x * cellSize + cellSize * 0.5f,
                    0.01f,
                    y * cellSize + cellSize * 0.5f
                );
                if (!hideNumbersInEditor) return;
                //  Handles.Label(cellCenter, $"{x},{y}", style);
            }
        }
    }
public void ForceStartDrag()
{
    isDragging = true;
    CamController.instance.canMove = false;
}

}