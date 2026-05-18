using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f; // judėjimo greitis
    public float jumpForce = 5f; // šuolio jėga

    [Header("Renderer")]
    public SpriteRenderer spriteRenderer;
	private Animator animator;

    private Rigidbody rb;
    private bool isGrounded = true;
	
	public int maxHealth = 3;
    public int currentHealth;
    public SpriteRenderer[] hearts; // UI širdelės
    public Sprite fullHeart;
    public Sprite emptyHeart;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
		currentHealth = maxHealth;
		UpdateHeartsUI();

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
        // Judėjimas tik X ašimi
        float moveX = Input.GetAxisRaw("Horizontal");
        Vector3 move = new Vector3(moveX, 0, 0);
        transform.Translate(move * speed * Time.deltaTime, Space.World);
		
		bool isMoving = move.magnitude > 0;
		

        animator.SetBool("ismoving", isMoving);

        if (moveX > 0)
            spriteRenderer.flipX = false;
        else if (moveX < 0)
            spriteRenderer.flipX = true;

        // Šuolis
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Patikrinam, ar žaidėjas ant žemės
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
		
		if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }
	
	public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0;

        UpdateHeartsUI();

        if (currentHealth <= 0)
        {
            // restartinam labirintą
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
    }
	
	private void UpdateHeartsUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHealth)
                hearts[i].sprite = fullHeart;
            else
                hearts[i].sprite = emptyHeart;
        }
    }
}
//GM3lvl.Instance.EnableControls();