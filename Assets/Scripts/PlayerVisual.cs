using Unity.VisualScripting.InputSystem;
using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    private Animator animator;

    private const string HorizontalParam = "Horizontal";
    private const string VerticalParam = "Vertical";

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Player.Instance != null)
        {
            Vector2 movement = Player.Instance.MovementDirection;

            // Передача вертикали
            animator.SetFloat(VerticalParam, movement.y);
            // Передача горизонтали
            animator.SetFloat(HorizontalParam, movement.x);

            animator.SetFloat("Speed", movement.sqrMagnitude);


        }
    }
}
