using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttonm : MonoBehaviour
{
    public float activationDistance = 5f;   // kiek arti reikia būti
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
            if (Input.GetKeyDown(KeyCode.E) && LabyrinthManager.Instance.collectedCount >= LabyrinthManager.Instance.totalCollectibles)
            {
				GM3lvl.Instance.EnableControls();
				GM3lvl.Instance.number = 2;
				if (GM3lvl.Instance.spriteObjectToChange != null && GM3lvl.Instance.newSprite != null)
				{
					var sr = GM3lvl.Instance.spriteObjectToChange.GetComponent<SpriteRenderer>();
					if (sr != null)
						sr.sprite = GM3lvl.Instance.newSprite;
				}
                SceneManager.UnloadSceneAsync("Labirint");
				SceneManager.LoadScene("Dialog 2", LoadSceneMode.Additive);
            }
        }
    }
}
