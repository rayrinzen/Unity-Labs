using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 4.5f;

    private Rigidbody2D body;
    private Vector2 movement;
    private bool canMove = true;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (!canMove)
        {
            movement = Vector2.zero;
            return;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        movement = new Vector2(horizontal, vertical).normalized;
    }

    private void FixedUpdate()
    {
        if (!canMove)
            return;

        Vector2 nextPosition =
            body.position + movement * moveSpeed * Time.fixedDeltaTime;

        body.MovePosition(nextPosition);
    }

    public void SetMovementEnabled(bool enabled)
    {
        canMove = enabled;

        if (!enabled)
            movement = Vector2.zero;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Goal"))
        {
            MazeGameManager manager =
                    FindAnyObjectByType<MazeGameManager>();

            if (manager != null)
                manager.PlayerReachedGoal();
        }
    }
}
