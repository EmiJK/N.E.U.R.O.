using UnityEngine;

public class Task2Detail : MonoBehaviour
{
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
            if (Input.GetKeyDown(KeyCode.E) && GM1lvl.Instance.task2Unlocked && GameObject.FindWithTag("Pick") && GM1lvl.Instance.first)
            {
                GM1lvl.Instance.CollectTask2Part();
				gameObject.SetActive(false);
				
            }
        }
    }
}

