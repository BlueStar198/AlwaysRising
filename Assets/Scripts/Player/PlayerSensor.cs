using UnityEngine;

public class PlayerSensor : MonoBehaviour
{
    [Header("Ground Check")]
    [Tooltip("Camadas consideradas chao solido.")]
    [SerializeField] private LayerMask groundLayer;

    [Tooltip("Deslocamento local da caixa de deteccao de chao a partir do Root.")]
    [SerializeField] private Vector2 groundCheckOffset = new Vector2(0f, -0.52f);

    [Tooltip("Tamanho da caixa de deteccao de chao.")]
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.75f, 0.12f);

    [Header("Wall Check")]
    [Tooltip("Camadas consideradas parede. Se vazio, usa automaticamente o Ground Layer.")]
    [SerializeField] private LayerMask wallLayer;

    [Tooltip("Deslocamento local das caixas de deteccao de parede (X e espelhado para esquerda e direita).")]
    [SerializeField] private Vector2 wallCheckOffset = new Vector2(0.52f, 0f);

    [Tooltip("Tamanho das caixas de deteccao de parede.")]
    [SerializeField] private Vector2 wallCheckSize = new Vector2(0.12f, 0.75f);

    [Header("Debug")]
    [Tooltip("Exibe os Gizmos das areas de deteccao sempre na Scene view.")]
    [SerializeField] private bool showGizmos = true;

    private bool _isGrounded;
    private bool _isTouchingLeftWall;
    private bool _isTouchingRightWall;
    private int _wallDirection;

    public void Refresh()
    {
        Vector2 rootPos = transform.position;
        LayerMask activeWallLayer = ResolveWallLayer();

        _isGrounded = Physics2D.OverlapBox(rootPos + groundCheckOffset, groundCheckSize, 0f, groundLayer);

        Vector2 leftOrigin = rootPos + new Vector2(-wallCheckOffset.x, wallCheckOffset.y);
        Vector2 rightOrigin = rootPos + new Vector2(wallCheckOffset.x, wallCheckOffset.y);

        _isTouchingLeftWall = Physics2D.OverlapBox(leftOrigin, wallCheckSize, 0f, activeWallLayer);
        _isTouchingRightWall = Physics2D.OverlapBox(rightOrigin, wallCheckSize, 0f, activeWallLayer);

        _wallDirection = _isTouchingRightWall ? 1 : (_isTouchingLeftWall ? -1 : 0);
    }

    private void OnDrawGizmos()
    {
        if (!showGizmos) return;

        Vector2 rootPos = transform.position;

        Gizmos.color = _isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireCube(rootPos + groundCheckOffset, groundCheckSize);

        Vector2 leftOrigin = rootPos + new Vector2(-wallCheckOffset.x, wallCheckOffset.y);
        Gizmos.color = _isTouchingLeftWall ? Color.green : Color.cyan;
        Gizmos.DrawWireCube(leftOrigin, wallCheckSize);

        Vector2 rightOrigin = rootPos + new Vector2(wallCheckOffset.x, wallCheckOffset.y);
        Gizmos.color = _isTouchingRightWall ? Color.green : Color.cyan;
        Gizmos.DrawWireCube(rightOrigin, wallCheckSize);
    }

    private LayerMask ResolveWallLayer()
    {
        // Evita falha silenciosa caso o desenvolvedor configure apenas o Ground Layer.
        return wallLayer.value != 0 ? wallLayer : groundLayer;
    }

    public bool IsGrounded => _isGrounded;
    public bool IsTouchingWall => _wallDirection != 0;
    public bool IsTouchingLeftWall => _isTouchingLeftWall;
    public bool IsTouchingRightWall => _isTouchingRightWall;
    public int WallDirection => _wallDirection;
}
