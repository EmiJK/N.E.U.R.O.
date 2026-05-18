using UnityEngine;

public class FallingEnemy : MonoBehaviour
{
    public Transform[] waypoints; // platformų pozicijos
    public float moveSpeed = 3f;
    public float waitTime = 0.5f;
    public float yOffset = 0.5f; // enemy sustos šiek tiek virš platformos

    [Header("Sprites")]
    public SpriteRenderer spriteRenderer;
    public Sprite leftSprite;
    public Sprite rightSprite;

    private int currentWaypoint = 0;
    private float waitCounter = 0f;
    private Vector3 lastPosition;

    private void Start()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        lastPosition = transform.position;
    }

    private void Update()
    {
        if (waypoints.Length == 0) return;

        // taikinys su Y offset
        Vector3 targetPos = waypoints[currentWaypoint].position + new Vector3(0, yOffset, 0);

        // judame link taikinio
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        // keičiam sprite pagal judėjimo kryptį X ašyje
        float deltaX = transform.position.x - lastPosition.x;
        if (deltaX > 0.01f) spriteRenderer.sprite = rightSprite;
        else if (deltaX < -0.01f) spriteRenderer.sprite = leftSprite;

        lastPosition = transform.position;

        // pasiekta waypoint?
        if (Vector3.Distance(transform.position, targetPos) < 0.1f)
        {
            waitCounter += Time.deltaTime;
            if (waitCounter >= waitTime)
            {
                waitCounter = 0f;
                currentWaypoint++;
                if (currentWaypoint >= waypoints.Length)
                {
                    currentWaypoint = 0;
                    transform.position = waypoints[0].position + new Vector3(0, yOffset, 0);
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.GetComponent<PlayerController>().TakeDamage(1);
		}
	}
}
