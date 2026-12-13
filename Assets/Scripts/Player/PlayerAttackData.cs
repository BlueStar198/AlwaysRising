using UnityEngine;

[CreateAssetMenu(fileName = "PlayerAttackData", menuName = "AlwaysRising/Player/Attack Data")]
public class PlayerAttackData : ScriptableObject
{
    [Header("Damage")]
    [Tooltip("Dano base causado por cada golpe.")]
    [Min(0.1f)] public float damage = 1f;

    [Tooltip("Forca de recuo aplicada ao alvo atingido.")]
    [Min(0f)] public float knockbackForce = 6f;

    [Header("Timing")]
    [Tooltip("Tempo minimo em segundos entre dois ataques consecutivos.")]
    [Min(0.05f)] public float attackCooldown = 0.25f;

    [Tooltip("Janela de buffer para aceitar o comando de ataque antes do cooldown terminar.")]
    [Min(0f)] public float attackBufferTime = 0.1f;

    [Header("Hitbox")]
    [Tooltip("Camadas que podem receber dano do ataque.")]
    public LayerMask targetLayer;

    [Tooltip("Distancia do centro da caixa de ataque em relacao ao Root para golpes horizontais.")]
    [Min(0.1f)] public float horizontalOffset = 1f;

    [Tooltip("Tamanho da caixa de ataque horizontal (largura x altura).")]
    public Vector2 horizontalSize = new Vector2(1.4f, 1f);

    [Tooltip("Distancia do centro da caixa de ataque em relacao ao Root para golpes verticais (cima/baixo).")]
    [Min(0.1f)] public float verticalOffset = 1f;

    [Tooltip("Tamanho da caixa de ataque vertical (largura x altura).")]
    public Vector2 verticalSize = new Vector2(1.1f, 1.4f);

    [Header("Pogo")]
    [Tooltip("Velocidade vertical aplicada ao jogador ao acertar um golpe para baixo no ar.")]
    [Min(0f)] public float pogoUpwardVelocity = 14f;

    [Tooltip("Se ativo, acertar um pogo no ar recarrega o dash aereo.")]
    public bool refreshAirDashOnPogo = true;
}
