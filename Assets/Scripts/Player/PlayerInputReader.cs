using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour
{
    [Header("Input Actions")]
    [Tooltip("Acao de movimento 2D (stick ou teclado).")]
    [SerializeField] private InputActionReference moveAction;

    [Tooltip("Acao de pulo.")]
    [SerializeField] private InputActionReference jumpAction;

    [Tooltip("Acao de dash.")]
    [SerializeField] private InputActionReference dashAction;

    [Tooltip("Acao de ataque.")]
    [SerializeField] private InputActionReference attackAction;

    private Vector2 _moveInput;
    private bool _jumpRequested;
    private bool _isJumpHeld;
    private bool _dashRequested;
    private bool _attackRequested;
    private bool _inputEnabled = true;

    private void OnDisable()
    {
        ClearBuffers();
    }

    private void Update()
    {
        if (!_inputEnabled) return;

        ReadMoveInput();
        ReadJumpInput();
        ReadDashInput();
        ReadAttackInput();
    }

    public bool ConsumeJumpRequested()
    {
        if (!_jumpRequested) return false;

        _jumpRequested = false;
        return true;
    }

    public bool ConsumeDashRequested()
    {
        if (!_dashRequested) return false;

        _dashRequested = false;
        return true;
    }

    public bool ConsumeAttackRequested()
    {
        if (!_attackRequested) return false;

        _attackRequested = false;
        return true;
    }

    public void SetInputEnabled(bool enabled)
    {
        _inputEnabled = enabled;
        if (!enabled) ClearBuffers();
    }

    public void ClearBuffers()
    {
        _moveInput = Vector2.zero;
        _jumpRequested = false;
        _isJumpHeld = false;
        _dashRequested = false;
        _attackRequested = false;
    }

    private void ReadMoveInput()
    {
        if (!moveAction || moveAction.action == null) return;

        _moveInput = moveAction.action.ReadValue<Vector2>();
    }

    private void ReadJumpInput()
    {
        if (!jumpAction || jumpAction.action == null) return;

        // Registra o pedido no Update para nao perder cliques curtos entre passos do FixedUpdate.
        if (jumpAction.action.WasPressedThisFrame())
            _jumpRequested = true;

        _isJumpHeld = jumpAction.action.IsPressed();
    }

    private void ReadDashInput()
    {
        if (!dashAction || dashAction.action == null) return;

        if (dashAction.action.WasPressedThisFrame())
            _dashRequested = true;
    }

    private void ReadAttackInput()
    {
        if (!attackAction || attackAction.action == null) return;

        if (attackAction.action.WasPressedThisFrame())
            _attackRequested = true;
    }

    public Vector2 MoveInput => _moveInput;
    public bool IsJumpHeld => _isJumpHeld;
}
