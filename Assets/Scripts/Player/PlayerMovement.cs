using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public enum MovementState
    {
        Grounded,
        Rising,
        Falling,
        WallSliding,
        WallClimbing,
        Dashing
    }

    [Header("References")]
    [Tooltip("Parametros de movimentacao e pulo.")]
    [SerializeField] private PlayerMovementData data;

    [Tooltip("Leitor de entrada do jogador.")]
    [SerializeField] private PlayerInputReader inputReader;

    [Tooltip("Sensor de chao e paredes do jogador.")]
    [SerializeField] private PlayerSensor sensor;

    [Tooltip("Rigidbody2D do objeto Root.")]
    [SerializeField] private Rigidbody2D rb;

    public event Action<int> OnFacingChanged;
    public event Action<Vector2> OnDashStarted;

    private MovementState _state;
    private Vector2 _velocity;
    private Vector2 _dashDirection;
    private float _coyoteTimer;
    private float _jumpBufferTimer;
    private float _wallCoyoteTimer;
    private float _wallJumpLockTimer;
    private float _dashTimer;
    private float _dashCooldownTimer;
    private float _dashBufferTimer;
    private float _dashWallJumpGraceTimer;
    private float _jumpGravity;
    private int _airDashesRemaining;
    private int _lastWallDirection;
    private int _facingDirection = 1;
    private bool _isJumpRising;
    private bool _jumpedThisStep;
    private bool _isWallClinging;
    private bool _isWallClimbing;
    private bool _isDashing;

    private const float InputDeadzone = 0.05f;
    private const float GroundStickVelocity = -0.5f;
    private const float GroundedVelocityTolerance = 0.5f;
    private const float CeilingVelocityEpsilon = 0.01f;
    private const float OctantAngleStep = 45f;

    private void Reset()
    {
        rb = GetComponent<Rigidbody2D>();
        inputReader = GetComponent<PlayerInputReader>();
        sensor = GetComponent<PlayerSensor>();
    }

    private void Awake()
    {
        if (!rb) rb = GetComponent<Rigidbody2D>();
        if (!inputReader) inputReader = GetComponent<PlayerInputReader>();
        if (!sensor) sensor = GetComponent<PlayerSensor>();

        // A gravidade e controlada manualmente para garantir arco preciso e pulo variavel.
        if (rb)
        {
            rb.gravityScale = 0f;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        if (data) _airDashesRemaining = data.maxAirDashes;
        RecalculateJumpGravity();
    }

    private void FixedUpdate()
    {
        if (!data || !rb || !inputReader || !sensor) return;

        float dt = Time.fixedDeltaTime;
        _jumpedThisStep = false;

        sensor.Refresh();
        SyncBlockedVelocities();
        UpdateTimers(dt);
        TryConsumeBufferedDash();

        if (_isDashing)
        {
            TickDash(dt);
            return;
        }

        UpdateWallState();
        TryConsumeBufferedJump();

        float stepVerticalVelocity = CalculateVerticalStepVelocity(dt);
        UpdateHorizontalVelocity(dt);
        UpdateFacing();
        UpdateMovementState();

        rb.linearVelocity = new Vector2(_velocity.x, stepVerticalVelocity);
    }

    public void ApplyPogo(float upwardVelocity, bool refreshAirDash)
    {
        _isDashing = false;
        _isWallClinging = false;
        _isWallClimbing = false;
        _isJumpRising = false;
        _jumpedThisStep = true;
        _wallJumpLockTimer = 0f;

        _velocity.y = Mathf.Max(_velocity.y, upwardVelocity);
        if (refreshAirDash && data)
            _airDashesRemaining = data.maxAirDashes;

        // Sincroniza o Rigidbody imediatamente para que SyncBlockedVelocities nao zere o impulso no proximo passo.
        if (rb)
            rb.linearVelocity = new Vector2(_velocity.x, _velocity.y);

        SetState(MovementState.Rising);
    }

    private void SyncBlockedVelocities()
    {
        if (_isDashing) return;

        // Zera a velocidade vertical interna ao bater no teto para nao ficar grudado no topo.
        if (_velocity.y > 0f && rb.linearVelocity.y <= CeilingVelocityEpsilon && !sensor.IsGrounded && !_isWallClimbing)
        {
            _velocity.y = 0f;
            _isJumpRising = false;
        }

        // Zera o embalo horizontal ao colidir contra uma parede na direcao do movimento.
        if (sensor.IsTouchingWall && Mathf.Abs(_velocity.x) > InputDeadzone &&
            Mathf.Sign(_velocity.x) == sensor.WallDirection)
        {
            _velocity.x = 0f;
        }
    }

    private void UpdateTimers(float dt)
    {
        _coyoteTimer = sensor.IsGrounded ? data.coyoteTime : Mathf.Max(0f, _coyoteTimer - dt);
        _wallJumpLockTimer = Mathf.Max(0f, _wallJumpLockTimer - dt);
        _dashCooldownTimer = Mathf.Max(0f, _dashCooldownTimer - dt);
        _dashWallJumpGraceTimer = Mathf.Max(0f, _dashWallJumpGraceTimer - dt);

        if (sensor.IsGrounded && !_isDashing)
            _airDashesRemaining = data.maxAirDashes;

        UpdateWallCoyoteTimer(dt);
        UpdateInputBufferTimers(dt);
    }

    private void UpdateWallCoyoteTimer(float dt)
    {
        if (sensor.IsTouchingWall && !sensor.IsGrounded)
        {
            _wallCoyoteTimer = data.wallCoyoteTime;
            _lastWallDirection = sensor.WallDirection;
            return;
        }

        _wallCoyoteTimer = Mathf.Max(0f, _wallCoyoteTimer - dt);
    }

    private void UpdateInputBufferTimers(float dt)
    {
        if (inputReader.ConsumeJumpRequested())
            _jumpBufferTimer = data.jumpBufferTime;
        else
            _jumpBufferTimer = Mathf.Max(0f, _jumpBufferTimer - dt);

        if (inputReader.ConsumeDashRequested())
            _dashBufferTimer = data.dashBufferTime;
        else
            _dashBufferTimer = Mathf.Max(0f, _dashBufferTimer - dt);
    }

    private void TryConsumeBufferedDash()
    {
        if (!data.enableDash || _dashBufferTimer <= 0f || _isDashing || _dashCooldownTimer > 0f) return;
        if (!sensor.IsGrounded && _airDashesRemaining <= 0) return;

        ExecuteDash();
    }

    private void ExecuteDash()
    {
        _dashDirection = ResolveDashDirection();
        _isDashing = true;
        _isJumpRising = false;
        _isWallClinging = false;
        _isWallClimbing = false;
        _dashTimer = data.dashDuration;
        _dashCooldownTimer = sensor.IsGrounded ? data.groundDashCooldown : data.dashCooldown;
        _dashWallJumpGraceTimer = data.dashWallJumpGraceTime;
        _dashBufferTimer = 0f;
        _wallJumpLockTimer = 0f;

        if (!sensor.IsGrounded)
            _airDashesRemaining = Mathf.Max(0, _airDashesRemaining - 1);

        if (Mathf.Abs(_dashDirection.x) > InputDeadzone)
            SetFacing(_dashDirection.x > 0f ? 1 : -1);

        _velocity = _dashDirection * data.dashSpeed;
        SetState(MovementState.Dashing);
        OnDashStarted?.Invoke(_dashDirection);
    }

    private Vector2 ResolveDashDirection()
    {
        Vector2 input = inputReader.MoveInput;
        if (input.sqrMagnitude <= InputDeadzone * InputDeadzone)
            return new Vector2(_facingDirection, 0f);

        // Trava em 8 direcoes (passos de 45 graus) para consistencia em controles arcade.
        float angle = Mathf.Atan2(input.y, input.x) * Mathf.Rad2Deg;
        float snappedAngle = Mathf.Round(angle / OctantAngleStep) * OctantAngleStep * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(snappedAngle), Mathf.Sin(snappedAngle)).normalized;
    }

    private void TickDash(float dt)
    {
        // Permite cancelar o dash com pulo no chao ou parede preservando e amplificando a inercia.
        if (_jumpBufferTimer > 0f)
        {
            if (_coyoteTimer > 0f)
            {
                ExecuteDashGroundJump();
                rb.linearVelocity = _velocity;
                UpdateMovementState();
                return;
            }

            if (_wallCoyoteTimer > 0f && _lastWallDirection != 0)
            {
                ExecuteDashWallJump();
                rb.linearVelocity = _velocity;
                UpdateMovementState();
                return;
            }
        }

        _dashTimer -= dt;
        if (_dashTimer <= 0f)
        {
            EndDash();
            rb.linearVelocity = _velocity;
            UpdateMovementState();
            return;
        }

        _velocity = _dashDirection * data.dashSpeed;
        rb.linearVelocity = _velocity;
        SetState(MovementState.Dashing);
    }

    private void EndDash()
    {
        _isDashing = false;
        _velocity = _dashDirection * (data.dashSpeed * data.dashEndSpeedMultiplier);
    }

    private void UpdateWallState()
    {
        _isWallClinging = false;
        _isWallClimbing = false;

        if (sensor.IsGrounded || !sensor.IsTouchingWall || _wallJumpLockTimer > 0f) return;

        Vector2 input = inputReader.MoveInput;
        bool pushingTowardWall = Mathf.Abs(input.x) > InputDeadzone &&
                                 Mathf.Sign(input.x) == sensor.WallDirection;
        if (!pushingTowardWall) return;

        if (input.y > InputDeadzone)
        {
            _isWallClinging = true;
            _isWallClimbing = true;
            _isJumpRising = false;
            return;
        }

        // So inicia o deslize quando nao estiver subindo para nao cortar a altura de um pulo raspando na parede.
        if (_velocity.y <= 0f)
        {
            _isWallClinging = true;
            _isJumpRising = false;
        }
    }

    private void TryConsumeBufferedJump()
    {
        if (_jumpBufferTimer <= 0f) return;

        if (_coyoteTimer > 0f)
        {
            ExecuteJump();
            return;
        }

        if (_wallCoyoteTimer > 0f && _lastWallDirection != 0)
        {
            if (_dashWallJumpGraceTimer > 0f)
                ExecuteDashWallJump();
            else
                ExecuteWallJump();
        }
    }

    private void ExecuteJump()
    {
        RecalculateJumpGravity();

        float initialVelocity = (2f * data.maxJumpHeight) / data.timeToJumpApex;
        _velocity.y = initialVelocity;
        _isJumpRising = true;
        _jumpedThisStep = true;
        _coyoteTimer = 0f;
        _jumpBufferTimer = 0f;
    }

    private void ExecuteDashGroundJump()
    {
        _isDashing = false;
        _dashWallJumpGraceTimer = 0f;
        RecalculateJumpGravity();

        float direction = Mathf.Abs(_dashDirection.x) > InputDeadzone
            ? Mathf.Sign(_dashDirection.x)
            : _facingDirection;
        float baseJumpVelocity = (2f * data.maxJumpHeight) / data.timeToJumpApex;

        _velocity.x = direction * data.dashJumpHorizontalSpeed;
        _velocity.y = baseJumpVelocity * data.dashJumpVerticalMultiplier;
        _airDashesRemaining = data.maxAirDashes;

        _isJumpRising = true;
        _jumpedThisStep = true;
        _coyoteTimer = 0f;
        _jumpBufferTimer = 0f;
        SetFacing((int)direction);
    }

    private void ExecuteWallJump()
    {
        ApplyWallJumpImpulse(data.wallJumpVelocity);
    }

    private void ExecuteDashWallJump()
    {
        _isDashing = false;
        _dashWallJumpGraceTimer = 0f;
        ApplyWallJumpImpulse(data.dashWallJumpVelocity);
    }

    private void ApplyWallJumpImpulse(Vector2 impulse)
    {
        RecalculateJumpGravity();

        int kickDirection = -_lastWallDirection;
        _velocity.x = kickDirection * impulse.x;
        _velocity.y = impulse.y;

        _isJumpRising = true;
        _jumpedThisStep = true;
        _isWallClinging = false;
        _isWallClimbing = false;
        _wallCoyoteTimer = 0f;
        _jumpBufferTimer = 0f;
        _wallJumpLockTimer = data.wallJumpInputLockTime;

        SetFacing(kickDirection);
    }

    private float CalculateVerticalStepVelocity(float dt)
    {
        bool isPhysicallyGrounded = sensor.IsGrounded &&
                                    rb.linearVelocity.y >= GroundStickVelocity - GroundedVelocityTolerance;

        if (isPhysicallyGrounded && !_jumpedThisStep && _velocity.y <= 0f)
        {
            _isJumpRising = false;
            _velocity.y = GroundStickVelocity;
            return _velocity.y;
        }

        if (_isWallClimbing)
        {
            _velocity.y = data.wallClimbUpSpeed;
            return _velocity.y;
        }

        if (_isWallClinging)
        {
            float targetSlideSpeed = inputReader.MoveInput.y < -InputDeadzone
                ? -data.wallClimbDownSpeed
                : -data.wallSlideMaxSpeed;
            _velocity.y = Mathf.Max(_velocity.y - _jumpGravity * dt, targetSlideSpeed);
            return _velocity.y;
        }

        if (_isJumpRising && _velocity.y <= 0f)
            _isJumpRising = false;

        float gravity = ResolveCurrentGravity();
        float previousY = _velocity.y;
        float nextY = previousY - gravity * dt;

        if (!_isJumpRising)
            nextY = Mathf.Max(nextY, -data.maxFallSpeed);

        _velocity.y = nextY;

        // Integracao Verlet: aplicar a media entre velocidade anterior e atual mantem a altura exata.
        return (previousY + nextY) * 0.5f;
    }

    private float ResolveCurrentGravity()
    {
        bool isAtApex = !sensor.IsGrounded && Mathf.Abs(_velocity.y) <= data.apexVelocityThreshold;
        if (isAtApex && (_isJumpRising || inputReader.IsJumpHeld))
            return _jumpGravity * data.apexGravityMultiplier;

        if (_isJumpRising)
            return inputReader.IsJumpHeld ? _jumpGravity : _jumpGravity * data.jumpCutGravityMultiplier;

        return _jumpGravity * data.fallGravityMultiplier;
    }

    private void UpdateHorizontalVelocity(float dt)
    {
        if (_wallJumpLockTimer > 0f) return;

        if (_isWallClinging)
        {
            _velocity.x = 0f;
            return;
        }

        float moveX = inputReader.MoveInput.x;
        bool hasInput = Mathf.Abs(moveX) > InputDeadzone;
        float inputDirection = hasInput ? Mathf.Sign(moveX) : 0f;

        bool isAtApex = !sensor.IsGrounded && Mathf.Abs(_velocity.y) <= data.apexVelocityThreshold;
        float apexBonus = isAtApex ? data.apexHorizontalSpeedBonus : 0f;

        ResolveHorizontalMotion(hasInput, inputDirection, apexBonus, out float targetSpeed, out float rate);
        _velocity.x = Mathf.MoveTowards(_velocity.x, targetSpeed, rate * dt);
    }

    private void ResolveHorizontalMotion(
        bool hasInput,
        float inputDirection,
        float apexBonus,
        out float targetSpeed,
        out float rate)
    {
        if (!hasInput)
        {
            targetSpeed = 0f;
            bool preserveAirMomentum = !sensor.IsGrounded && Mathf.Abs(_velocity.x) > data.maxMoveSpeed;
            rate = preserveAirMomentum
                ? data.momentumAirDecay
                : (sensor.IsGrounded ? data.groundDeceleration : data.airDeceleration);
            return;
        }

        float baseMax = data.maxMoveSpeed + apexBonus;
        float sprintMax = Mathf.Max(data.sprintMaxSpeed, data.maxMoveSpeed) + apexBonus;
        float currentSpeed = Mathf.Abs(_velocity.x);
        bool sameDirection = currentSpeed > InputDeadzone && Mathf.Sign(_velocity.x) == inputDirection;

        if (sameDirection && currentSpeed > sprintMax)
        {
            targetSpeed = inputDirection * sprintMax;
            rate = sensor.IsGrounded ? data.momentumGroundDecay : data.momentumAirDecay;
            return;
        }

        if (sameDirection && currentSpeed >= baseMax - InputDeadzone)
        {
            targetSpeed = inputDirection * sprintMax;
            rate = data.sprintAcceleration;
            return;
        }

        targetSpeed = inputDirection * baseMax;
        rate = ResolveHorizontalRate(hasInput, inputDirection);
    }

    private float ResolveHorizontalRate(bool hasInput, float inputDirection)
    {
        bool isTurning = hasInput && Mathf.Abs(_velocity.x) > InputDeadzone &&
                         Mathf.Sign(_velocity.x) != inputDirection;

        if (sensor.IsGrounded)
        {
            if (isTurning) return data.groundTurnAcceleration;
            return hasInput ? data.groundAcceleration : data.groundDeceleration;
        }

        if (isTurning) return data.airTurnAcceleration;
        return hasInput ? data.airAcceleration : data.airDeceleration;
    }

    private void UpdateFacing()
    {
        if (_wallJumpLockTimer > 0f) return;

        float moveX = inputReader.MoveInput.x;
        if (Mathf.Abs(moveX) <= InputDeadzone) return;

        SetFacing(moveX > 0f ? 1 : -1);
    }

    private void SetFacing(int nextFacing)
    {
        if (nextFacing == _facingDirection) return;

        _facingDirection = nextFacing;
        OnFacingChanged?.Invoke(_facingDirection);
    }

    private void UpdateMovementState()
    {
        if (_isDashing)
            SetState(MovementState.Dashing);
        else if (sensor.IsGrounded && !_jumpedThisStep)
            SetState(MovementState.Grounded);
        else if (_isWallClimbing)
            SetState(MovementState.WallClimbing);
        else if (_isWallClinging)
            SetState(MovementState.WallSliding);
        else if (_velocity.y > 0f)
            SetState(MovementState.Rising);
        else
            SetState(MovementState.Falling);
    }

    private void SetState(MovementState next)
    {
        if (_state == next) return;
        _state = next;
    }

    private void RecalculateJumpGravity()
    {
        if (!data) return;
        _jumpGravity = (2f * data.maxJumpHeight) / (data.timeToJumpApex * data.timeToJumpApex);
    }

    public MovementState State => _state;
    public Vector2 Velocity => _velocity;
    public int FacingDirection => _facingDirection;
    public bool IsGrounded => sensor && sensor.IsGrounded;
    public bool IsDashing => _isDashing;
}
