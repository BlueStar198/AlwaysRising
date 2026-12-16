using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(CinemachineCamera))]
[RequireComponent(typeof(CinemachinePositionComposer))]
public class PlayerCameraController : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Parametros de antecipacao e zoom dinamico da camera.")]
    [SerializeField] private PlayerCameraData data;

    [Tooltip("Movimentacao do jogador usada para ler direcao e velocidade.")]
    [SerializeField] private PlayerMovement playerMovement;

    [Tooltip("Camera virtual do Cinemachine.")]
    [SerializeField] private CinemachineCamera virtualCamera;

    [Tooltip("Position Composer do Cinemachine para ajustar o TargetOffset.")]
    [SerializeField] private CinemachinePositionComposer positionComposer;

    private Vector3 _baseTargetOffset;
    private Vector2 _currentLookahead;
    private float _currentOrthoSize;

    private void Reset()
    {
        virtualCamera = GetComponent<CinemachineCamera>();
        positionComposer = GetComponent<CinemachinePositionComposer>();
    }

    private void Awake()
    {
        if (!virtualCamera) virtualCamera = GetComponent<CinemachineCamera>();
        if (!positionComposer) positionComposer = GetComponent<CinemachinePositionComposer>();

        if (positionComposer)
            _baseTargetOffset = positionComposer.TargetOffset;

        _currentOrthoSize = ResolveInitialOrthoSize();
        ApplyOrthoSize(_currentOrthoSize);
    }

    private void OnValidate()
    {
        if (Application.isPlaying) return;

        if (!virtualCamera) virtualCamera = GetComponent<CinemachineCamera>();
        if (!positionComposer) positionComposer = GetComponent<CinemachinePositionComposer>();

        if (data && virtualCamera)
            ApplyOrthoSize(data.baseOrthographicSize);
    }

    private void LateUpdate()
    {
        if (!data || !playerMovement || !virtualCamera || !positionComposer) return;

        float dt = Time.deltaTime;
        UpdateLookaheadOffset(dt);
        UpdateSpeedZoom(dt);
    }

    private float ResolveInitialOrthoSize()
    {
        if (data) return data.baseOrthographicSize;
        if (virtualCamera) return virtualCamera.Lens.OrthographicSize;
        return 12f;
    }

    private void UpdateLookaheadOffset(float dt)
    {
        Vector2 velocity = playerMovement.Velocity;
        float speedRatio = Mathf.Clamp01(Mathf.Abs(velocity.x) / data.lookaheadSpeedReference);
        float targetX = playerMovement.FacingDirection * (data.facingLookaheadDistance + data.velocityLookaheadDistance * speedRatio);

        float fallExcess = Mathf.Max(0f, -velocity.y - data.fallSpeedThreshold);
        float fallRatio = Mathf.Clamp01(fallExcess / data.fallSpeedThreshold);
        float targetY = -data.fallLookaheadDistance * fallRatio;

        _currentLookahead.x = Mathf.Lerp(_currentLookahead.x, targetX, 1f - Mathf.Exp(-data.lookaheadSmoothSpeed * dt));
        _currentLookahead.y = Mathf.Lerp(_currentLookahead.y, targetY, 1f - Mathf.Exp(-data.verticalSmoothSpeed * dt));

        positionComposer.TargetOffset = _baseTargetOffset + new Vector3(_currentLookahead.x, _currentLookahead.y, 0f);
    }

    private void UpdateSpeedZoom(float dt)
    {
        float speed = playerMovement.Velocity.magnitude;
        float speedT = Mathf.InverseLerp(data.zoomOutMinSpeed, data.zoomOutMaxSpeed, speed);
        float targetSize = data.baseOrthographicSize + data.maxSpeedZoomBonus * speedT;

        float smoothSpeed = targetSize > _currentOrthoSize ? data.zoomOutSmoothSpeed : data.zoomInSmoothSpeed;
        _currentOrthoSize = Mathf.Lerp(_currentOrthoSize, targetSize, 1f - Mathf.Exp(-smoothSpeed * dt));

        ApplyOrthoSize(_currentOrthoSize);
    }

    private void ApplyOrthoSize(float orthoSize)
    {
        LensSettings lens = virtualCamera.Lens;
        lens.OrthographicSize = orthoSize;
        virtualCamera.Lens = lens;
    }
}
