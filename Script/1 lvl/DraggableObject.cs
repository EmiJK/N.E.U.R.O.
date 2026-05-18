using UnityEngine;
using UnityEngine.SceneManagement;

public class DraggableObject : MonoBehaviour
{
    [Header("Tikslinė vieta")]
    public Transform correctTarget;         // vieta, kur objektas turi būti padėtas
    public float snapDistance = 0.5f;       // atstumas nuo target
    public string mainSceneName = "Main";   // scenos pavadinimas, į kurią grįšime

    private Camera cam;
    private Vector3 offset;
    private float zCoord;
    private bool isDragging = false;
    private bool isPlaced = false;
    private Vector3 startPos;

    // STATIC — bendras visiems Draggable objektams
    private static int totalDraggables = 0;
    private static int placedCount = 0;

    void Start()
    {
        cam = Camera.main;
        startPos = transform.position;

        // suskaičiuojam, kiek yra objektų
        totalDraggables++;
    }

    void OnMouseDown()
    {
        if (isPlaced) return;

        isDragging = true;
        zCoord = cam.WorldToScreenPoint(transform.position).z;

        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = zCoord;
        offset = transform.position - cam.ScreenToWorldPoint(mousePoint);
    }

    void OnMouseDrag()
    {
        if (!isDragging || isPlaced) return;

        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = zCoord;
        Vector3 newPos = cam.ScreenToWorldPoint(mousePoint) + offset;

        transform.position = newPos;
    }

    void OnMouseUp()
    {
        if (!isDragging) return;
        isDragging = false;

        // tikrinam, ar arti teisingos vietos
        float distance = Vector3.Distance(transform.position, correctTarget.position);

        if (distance <= snapDistance)
        {
            transform.position = correctTarget.position;
            transform.rotation = correctTarget.rotation;
            isPlaced = true;
            GetComponent<Collider>().enabled = false;
            placedCount++;

            Debug.Log($"{gameObject.name} padėtas. ({placedCount}/{totalDraggables})");

            // jei visi objektai vietoje — grįžtam į sceną
            if (placedCount == totalDraggables)
            {
                Debug.Log("✅ Visi objektai vietoje! Grįžtame į pagrindinę sceną...");
				GM1lvl.Instance.task2Completed = true;
                GM1lvl.Instance.CompleteTask(2);
            }
        }
        else
        {
            // jei padėtas neteisingai — grįžta į pradinę poziciją
            transform.position = startPos;
        }
    }

    void OnDestroy()
    {
        // kai scena perkraunama, išvalom static kintamuosius
        if (Application.isPlaying)
        {
            totalDraggables = 0;
            placedCount = 0;
        }
    }
}
