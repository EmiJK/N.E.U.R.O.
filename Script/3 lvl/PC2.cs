using UnityEngine;
using UnityEngine.SceneManagement;

public class PC2 : MonoBehaviour
{
    public float speed = 5f;
    public SpriteRenderer spriteRenderer;
    private Animator animator;

    void Start()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        animator = GetComponent<Animator>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator == null)
            Debug.LogError("Animator not found!");
    }

    void Update()
    {	
		if (!GM3lvl.Instance.controlsEnabled)
		{
			animator.SetBool("ismoving", false);
			return;
		}
		
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");
        Vector3 move = new Vector3(moveX, 0, moveZ);

        transform.Translate(move * speed * Time.deltaTime, Space.World);

        bool isMoving = move.magnitude > 0;

        animator.SetBool("ismoving", isMoving);

        if (moveX > 0)
            spriteRenderer.flipX = false;
        else if (moveX < 0)
            spriteRenderer.flipX = true;
    }
	
	private void OnTriggerEnter(Collider other) 
	{ 
		if (other.CompareTag("Exit") && !GM3lvl.Instance.yep) 
		{ 
			GM3lvl.Instance.yep = true;
			SceneManager.LoadScene("Labirint", LoadSceneMode.Additive);			
			GM3lvl.Instance.DisableControls();
		}
		
		if (other.CompareTag("END") && GM3lvl.Instance.yep) 
		{ 
			SceneManager.LoadScene("WIN"); 
		}
		
	}
}
