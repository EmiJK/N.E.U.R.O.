using UnityEngine;
using UnityEngine.SceneManagement;

public class PC1 : MonoBehaviour
{
    public float speed = 5f;
    public SpriteRenderer spriteRenderer;

    // Sprites pagal judėjimo kryptį
    public Sprite spriteUp;
    public Sprite spriteDown;
    public Sprite spriteLeft;
    public Sprite spriteRight;

    void Start()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");
        Vector3 move = new Vector3(moveX, 0, moveZ);

        // judėjimas
        transform.Translate(move * speed * Time.deltaTime, Space.World);

        // Sprite pasirinkimas pagal kryptį
        if (move.magnitude > 0)
        {
            if (Mathf.Abs(moveX) > Mathf.Abs(moveZ)) // horizontaliai juda daugiau
            {
                if (moveX > 0)
                    spriteRenderer.sprite = spriteRight;
                else
                    spriteRenderer.sprite = spriteLeft;
            }
            else // vertikaliai juda daugiau
            {
                if (moveZ > 0)
                    spriteRenderer.sprite = spriteUp;
                else
                    spriteRenderer.sprite = spriteDown;
            }
        }
    }

    private void OnTriggerEnter(Collider other) 
    { 
        if (other.CompareTag("Exit") && GM1lvl.Instance.task2Completed) 
        { 
			SceneManager.LoadScene("2 lvl");
        } 
    }
}
