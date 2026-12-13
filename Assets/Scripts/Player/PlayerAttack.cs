using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public enum AttackDirection
    {
        Right,
        Left,
        Up,
        Down
    }

    [Header("References")]
    [Tooltip("Parametros de ataque e pogo.")]
    [SerializeField] private PlayerAttackData data;

    [Tooltip("Leitor de entrada do jogador.")]
    [SerializeField] private PlayerInputReader inputReader;

    [Tooltip("Movimentacao do jogador para ler direcao e aplicar pogo.")]
    [SerializeField] private PlayerMovement movement;

    [Header("Debug")]
    [Tooltip("Exibe o Gizmo da ultima caixa de ataque na Scene view.")]
    [SerializeField] private bool showGizmos = true;

    public event Action<AttackDirection> OnAttackStarted;
    public event Action<AttackDirection, Vector2> OnAttackHit;

    private readonly List<Collider2D> _overlapResults = new List<Collider2D>(16);
    private readonly HashSet<IDamageable> _hitTargets = new HashSet<IDamageable>();

    private ContactFilter2D _contactFilter;
    private float _cooldownTimer;
    private float _bufferTimer;
    private Vector2 _lastBoxCenter;
    private Vector2 _lastBoxSize;
    private float _gizmoTimer;
    private bool _lastAttackHit;

    private const float VerticalInputThreshold = 0.5f;
    private const float GizmoDisplayDuration = 0.15f;

    private void Reset()
    {
        inputReader = GetComponent<PlayerInputReader>();
        movement = GetComponent<PlayerMovement>();
    }

    private void Awake()
    {
        if (!inputReader) inputReader = GetComponent<PlayerInputReader>();
        if (!movement) movement = GetComponent<PlayerMovement>();

        RefreshContactFilter();
    }

    private void OnValidate()
    {
        if (Application.isPlaying) return;
        RefreshContactFilter();
    }

    private void FixedUpdate()
    {
        if (!data || !inputReader || !movement) return;

        float dt = Time.fixedDeltaTime;
        _cooldownTimer = Mathf.Max(0f, _cooldownTimer - dt);
        _gizmoTimer = Mathf.Max(0f, _gizmoTimer - dt);

        if (inputReader.ConsumeAttackRequested())
            _bufferTimer = data.attackBufferTime;
        else
            _bufferTimer = Mathf.Max(0f, _bufferTimer - dt);

        if (_bufferTimer > 0f && _cooldownTimer <= 0f)
            ExecuteAttack();
    }

    private void OnDrawGizmos()
    {
        if (!showGizmos || _gizmoTimer <= 0f) return;

        Gizmos.color = _lastAttackHit ? Color.yellow : Color.magenta;
        Gizmos.DrawWireCube(_lastBoxCenter, _lastBoxSize);
    }

    private void ExecuteAttack()
    {
        _bufferTimer = 0f;
        _cooldownTimer = data.attackCooldown;

        AttackDirection direction = ResolveAttackDirection();
        Vector2 directionVector = ToVector(direction);
        ResolveHitbox(direction, out Vector2 center, out Vector2 size);

        _lastBoxCenter = center;
        _lastBoxSize = size;
        _gizmoTimer = GizmoDisplayDuration;
        _lastAttackHit = false;

        OnAttackStarted?.Invoke(direction);

        bool hitAny = TryHitTargets(center, size, directionVector);
        if (!hitAny) return;

        _lastAttackHit = true;
        OnAttackHit?.Invoke(direction, center);

        if (direction == AttackDirection.Down && !movement.IsGrounded)
            movement.ApplyPogo(data.pogoUpwardVelocity, data.refreshAirDashOnPogo);
    }

    private bool TryHitTargets(Vector2 center, Vector2 size, Vector2 directionVector)
    {
        RefreshContactFilter();
        _overlapResults.Clear();
        _hitTargets.Clear();

        int count = Physics2D.OverlapBox(center, size, 0f, _contactFilter, _overlapResults);
        bool hitAny = false;

        for (int i = 0; i < count; i++)
        {
            Collider2D col = _overlapResults[i];
            if (!col || col.transform.IsChildOf(transform)) continue;

            IDamageable target = col.GetComponentInParent<IDamageable>();
            if (target == null || target.IsDead || !_hitTargets.Add(target)) continue;

            DamageInfo info = new DamageInfo(
                data.damage,
                transform.position,
                directionVector,
                data.knockbackForce,
                gameObject);

            if (target.TakeDamage(info))
                hitAny = true;
        }

        return hitAny;
    }

    private AttackDirection ResolveAttackDirection()
    {
        Vector2 input = inputReader.MoveInput;

        if (input.y > VerticalInputThreshold)
            return AttackDirection.Up;

        // No chao nao ataca para baixo para evitar golpes acidentais ao andar na diagonal inferior.
        if (input.y < -VerticalInputThreshold && !movement.IsGrounded)
            return AttackDirection.Down;

        return movement.FacingDirection >= 0 ? AttackDirection.Right : AttackDirection.Left;
    }

    private void ResolveHitbox(AttackDirection direction, out Vector2 center, out Vector2 size)
    {
        Vector2 rootPos = transform.position;
        Vector2 dirVector = ToVector(direction);

        if (direction == AttackDirection.Up || direction == AttackDirection.Down)
        {
            center = rootPos + dirVector * data.verticalOffset;
            size = data.verticalSize;
            return;
        }

        center = rootPos + dirVector * data.horizontalOffset;
        size = data.horizontalSize;
    }

    private void RefreshContactFilter()
    {
        _contactFilter = new ContactFilter2D
        {
            useLayerMask = true,
            useTriggers = true
        };

        if (data)
            _contactFilter.layerMask = data.targetLayer;
    }

    private static Vector2 ToVector(AttackDirection direction)
    {
        switch (direction)
        {
            case AttackDirection.Up: return Vector2.up;
            case AttackDirection.Down: return Vector2.down;
            case AttackDirection.Left: return Vector2.left;
            default: return Vector2.right;
        }
    }
}
