using UnityEngine;

public class TaskActivator : MonoBehaviour
{
    public int taskNumber = 1;              // 1 arba 2 užduotis
    public float activationDistance = 2f;   // kiek arti reikia būti

    private Transform player;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(player.position, transform.position);

        // Tik jei žaidėjas pakankamai arti
        if (dist <= activationDistance)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                GM1lvl.Instance.TryStartTask(taskNumber);
            }
        }
    }
}
