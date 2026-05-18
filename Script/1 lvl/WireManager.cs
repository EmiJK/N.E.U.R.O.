using UnityEngine;
using UnityEngine.SceneManagement; // reikalinga LoadScene

public class WireManager : MonoBehaviour
{
    public LineRenderer linePrefab;
    public LayerMask portLayer;
    public float lineWidth = 0.05f;

    public int totalConnections = 6; // kiek jungčių reikia

    private LineRenderer currentLine;
    private Port startPort;
    private int connectionsMade = 0; // kiek jau prijungta

    void Update()
    {
        // --- Start dragging ---
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, portLayer))
            {
                startPort = hit.collider.GetComponent<Port>();
                if (startPort != null && !startPort.isConnected)
                {
					Scene taskScene = SceneManager.GetSceneByName("Prowada");
                    currentLine = Instantiate(linePrefab);
                    currentLine.positionCount = 2;
                    currentLine.startWidth = currentLine.endWidth = lineWidth;

                    Vector3 startPos = startPort.transform.position;
                    currentLine.SetPosition(0, startPos);
                    currentLine.SetPosition(1, startPos);

                    currentLine.startColor = Color.gray;
                    currentLine.endColor = Color.gray;
					
					SceneManager.MoveGameObjectToScene(currentLine.gameObject, taskScene);
                }
            }
        }

        // --- Dragging realiu laiku ---
        if (currentLine != null && startPort != null)
        {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = Mathf.Abs(Camera.main.transform.position.z - startPort.transform.position.z);
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
            currentLine.SetPosition(1, worldPos);
        }

        // --- Release ---
        if (Input.GetMouseButtonUp(0) && currentLine != null)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, portLayer))
            {
                Port endPort = hit.collider.GetComponent<Port>();
                if (endPort != null && endPort != startPort &&
                    endPort.portID == startPort.portID &&
                    !endPort.isConnected)
                {
                    Vector3 endPos = endPort.transform.position;
                    currentLine.SetPosition(1, endPos);

                    startPort.isConnected = true;
                    endPort.isConnected = true;
                    startPort.connectedTo = endPort;
                    endPort.connectedTo = startPort;

                    connectionsMade++; // pridėti jungtį

                    // Jei visos jungtys padarytos
                    if (connectionsMade >= totalConnections)
                    {
                        GM1lvl.Instance.CompleteTask(1);
                    }
                }
                else
                {
                    Destroy(currentLine.gameObject);
                }
            }
            else
            {
                Destroy(currentLine.gameObject);
            }

            startPort = null;
            currentLine = null;
        }
    }
}
