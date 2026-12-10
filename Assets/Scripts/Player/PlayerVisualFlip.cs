using UnityEngine;

public class PlayerVisualFlip : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Movimentacao do jogador no objeto Root.")]
    [SerializeField] private PlayerMovement movement;

    private void OnEnable()
    {
        if (!movement) return;

        movement.OnFacingChanged += HandleFacingChanged;
        HandleFacingChanged(movement.FacingDirection);
    }

    private void OnDisable()
    {
        if (!movement) return;

        movement.OnFacingChanged -= HandleFacingChanged;
    }

    private void HandleFacingChanged(int facingDirection)
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * facingDirection;
        transform.localScale = scale;
    }
}
