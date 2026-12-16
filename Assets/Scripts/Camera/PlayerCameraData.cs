using UnityEngine;

[CreateAssetMenu(fileName = "PlayerCameraData", menuName = "AlwaysRising/Camera/Player Camera Data")]
public class PlayerCameraData : ScriptableObject
{
    [Header("Lookahead Offset")]
    [Tooltip("Deslocamento base a frente baseado na direcao para onde o jogador olha.")]
    [Min(0f)] public float facingLookaheadDistance = 2.2f;

    [Tooltip("Deslocamento extra a frente conforme a velocidade horizontal aumenta.")]
    [Min(0f)] public float velocityLookaheadDistance = 1.8f;

    [Tooltip("Velocidade horizontal usada para atingir o deslocamento extra maximo.")]
    [Min(0.1f)] public float lookaheadSpeedReference = 12f;

    [Tooltip("Velocidade de interpolacao do deslocamento horizontal.")]
    [Min(0.1f)] public float lookaheadSmoothSpeed = 6f;

    [Header("Vertical Lookahead")]
    [Tooltip("Deslocamento para baixo durante quedas rapidas para ampliar a visao do pouso.")]
    [Min(0f)] public float fallLookaheadDistance = 1.5f;

    [Tooltip("Velocidade minima de queda para iniciar o deslocamento vertical.")]
    [Min(0.1f)] public float fallSpeedThreshold = 6f;

    [Tooltip("Velocidade de interpolacao do deslocamento vertical.")]
    [Min(0.1f)] public float verticalSmoothSpeed = 4.5f;

    [Header("Speed Zoom")]
    [Tooltip("Tamanho ortografico padrao da camera em repouso.")]
    [Min(1f)] public float baseOrthographicSize = 12f;

    [Tooltip("Aumento maximo do tamanho ortografico em alta velocidade ou dash.")]
    [Min(0f)] public float maxSpeedZoomBonus = 1.6f;

    [Tooltip("Velocidade a partir da qual a camera comeca a afastar.")]
    [Min(0f)] public float zoomOutMinSpeed = 10f;

    [Tooltip("Velocidade na qual a camera atinge o afastamento maximo.")]
    [Min(0.1f)] public float zoomOutMaxSpeed = 28f;

    [Tooltip("Velocidade de interpolacao ao afastar a camera.")]
    [Min(0.1f)] public float zoomOutSmoothSpeed = 6f;

    [Tooltip("Velocidade de interpolacao ao retornar ao zoom padrao.")]
    [Min(0.1f)] public float zoomInSmoothSpeed = 3.5f;
}
