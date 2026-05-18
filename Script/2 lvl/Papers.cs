using UnityEngine;

public class Papers : MonoBehaviour
{
	public float activationDistance = 2f;   // kiek arti reikia būti
	public int number = 0;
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
                GameManager.Instance.Read(number);
            }
        }
    }
}

