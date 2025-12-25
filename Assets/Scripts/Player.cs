using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }
    [SerializeField] private float movingSpeed = 4f;
    [SerializeField] private int maxHealth;
    private int currentHealth;

    private Rigidbody2D rb;

    public Vector2 MovementDirection { get; private set; }

    public float CurrentSpeed => rb.linearVelocity.magnitude;

    private void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        GameInput.Instance.OnPlayerAttack += Player_OnPlayerAttack;
    }

    private void Player_OnPlayerAttack(object sender, System.EventArgs e)
    {
       ActiveWeapon.Instance.GetActiveWeapon().Attack();
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {

        Vector2 inputVector = GameInput.Instance.GetMovementVector();

        inputVector = inputVector.normalized;

        MovementDirection = inputVector;

        rb.MovePosition(rb.position + inputVector * (movingSpeed * Time.fixedDeltaTime));
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        DetectDeath();
    }
    public void DetectDeath()
    {
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }

    }
}
