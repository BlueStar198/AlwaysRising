using UnityEngine;

[CreateAssetMenu(fileName = "PlayerMovementData", menuName = "AlwaysRising/Player/Movement Data")]
public class PlayerMovementData : ScriptableObject
{
    [Header("Horizontal Movement")]
    [Tooltip("Velocidade maxima horizontal em unidades por segundo.")]
    [Min(0.1f)] public float maxMoveSpeed = 9f;

    [Tooltip("Aceleracao horizontal no chao.")]
    [Min(0.1f)] public float groundAcceleration = 75f;

    [Tooltip("Desaceleracao horizontal no chao ao soltar o direcional.")]
    [Min(0.1f)] public float groundDeceleration = 85f;

    [Tooltip("Aceleracao ao inverter a direcao no chao para resposta imediata.")]
    [Min(0.1f)] public float groundTurnAcceleration = 110f;

    [Tooltip("Aceleracao horizontal no ar.")]
    [Min(0.1f)] public float airAcceleration = 55f;

    [Tooltip("Desaceleracao horizontal no ar ao soltar o direcional.")]
    [Min(0.1f)] public float airDeceleration = 40f;

    [Tooltip("Aceleracao ao inverter a direcao no ar.")]
    [Min(0.1f)] public float airTurnAcceleration = 70f;

    [Header("Momentum & Sprint")]
    [Tooltip("Velocidade maxima atingida ao correr continuamente sem obstaculos.")]
    [Min(0.1f)] public float sprintMaxSpeed = 16.5f;

    [Tooltip("Aceleracao gradual apos ultrapassar a velocidade base ate o topo de corrida.")]
    [Min(0.1f)] public float sprintAcceleration = 8f;

    [Tooltip("Desaceleracao suave no chao quando a velocidade atual excede o limite de corrida.")]
    [Min(0f)] public float momentumGroundDecay = 12f;

    [Tooltip("Desaceleracao suave no ar quando a velocidade atual excede o limite de corrida.")]
    [Min(0f)] public float momentumAirDecay = 2.5f;

    [Header("Jump")]
    [Tooltip("Altura maxima do pulo segurando o botao.")]
    [Min(0.1f)] public float maxJumpHeight = 3.5f;

    [Tooltip("Tempo em segundos ate atingir o topo do pulo.")]
    [Min(0.05f)] public float timeToJumpApex = 0.34f;

    [Tooltip("Multiplicador de gravidade durante a queda.")]
    [Min(1f)] public float fallGravityMultiplier = 1.65f;

    [Tooltip("Multiplicador de gravidade ao soltar o botao de pulo durante a subida.")]
    [Min(1f)] public float jumpCutGravityMultiplier = 2.6f;

    [Tooltip("Velocidade maxima de queda.")]
    [Min(1f)] public float maxFallSpeed = 20f;

    [Header("Apex Hang")]
    [Tooltip("Faixa de velocidade vertical considerada topo do pulo.")]
    [Min(0f)] public float apexVelocityThreshold = 1.8f;

    [Tooltip("Multiplicador de gravidade no topo do pulo para dar controle fino.")]
    [Range(0.1f, 1f)] public float apexGravityMultiplier = 0.55f;

    [Tooltip("Bonus de velocidade horizontal no topo do pulo.")]
    [Min(0f)] public float apexHorizontalSpeedBonus = 1.2f;

    [Header("Assists")]
    [Tooltip("Janela de tempo apos sair da borda em que ainda e possivel pular (Coyote Time).")]
    [Min(0f)] public float coyoteTime = 0.1f;

    [Tooltip("Janela de tempo antes de tocar o chao em que o pulo fica em buffer (Jump Buffer).")]
    [Min(0f)] public float jumpBufferTime = 0.12f;

    [Header("Wall Movement")]
    [Tooltip("Velocidade maxima de queda ao deslizar na parede.")]
    [Min(0.1f)] public float wallSlideMaxSpeed = 2.5f;

    [Tooltip("Velocidade vertical ao escalar a parede para cima.")]
    [Min(0.1f)] public float wallClimbUpSpeed = 4.5f;

    [Tooltip("Velocidade vertical ao segurar para baixo na parede.")]
    [Min(0.1f)] public float wallClimbDownSpeed = 6.5f;

    [Tooltip("Velocidade inicial do pulo na parede (X = impulso lateral, Y = impulso vertical).")]
    public Vector2 wallJumpVelocity = new Vector2(10.5f, 13.5f);

    [Tooltip("Tempo em que o controle horizontal fica travado apos o pulo na parede.")]
    [Min(0f)] public float wallJumpInputLockTime = 0.12f;

    [Tooltip("Janela de tempo apos soltar a parede em que ainda e possivel executar o pulo na parede.")]
    [Min(0f)] public float wallCoyoteTime = 0.1f;

    [Header("Dash")]
    [Tooltip("Habilita ou desabilita a mecanica de dash.")]
    public bool enableDash = true;

    [Tooltip("Velocidade durante o dash em unidades por segundo.")]
    [Min(1f)] public float dashSpeed = 20f;

    [Tooltip("Duracao do dash em segundos.")]
    [Min(0.05f)] public float dashDuration = 0.16f;

    [Tooltip("Multiplicador de velocidade mantido ao encerrar o dash para preservar o ritmo.")]
    [Range(0f, 1f)] public float dashEndSpeedMultiplier = 0.5f;

    [Tooltip("Tempo minimo entre dois dashes no ar ou em sequencia aerea.")]
    [Min(0f)] public float dashCooldown = 0.2f;

    [Tooltip("Tempo minimo de recarga ao executar um dash estando no chao.")]
    [Min(0f)] public float groundDashCooldown = 0.6f;

    [Tooltip("Janela de buffer para o comando de dash.")]
    [Min(0f)] public float dashBufferTime = 0.1f;

    [Tooltip("Quantidade maxima de dashes no ar antes de tocar o chao novamente.")]
    [Min(0)] public int maxAirDashes = 1;

    [Header("Dash Momentum Jump")]
    [Tooltip("Velocidade horizontal aplicada ao pular durante um dash no chao.")]
    [Min(1f)] public float dashJumpHorizontalSpeed = 18f;

    [Tooltip("Multiplicador da velocidade vertical do pulo normal ao cancelar um dash no chao.")]
    [Min(0.1f)] public float dashJumpVerticalMultiplier = 1f;

    [Tooltip("Impulso ao executar wall jump durante ou logo apos um dash (X = afastamento, Y = subida forte).")]
    public Vector2 dashWallJumpVelocity = new Vector2(12f, 26f);

    [Tooltip("Janela apos o inicio do dash em que o wall jump ainda recebe o impulso vertical extra.")]
    [Min(0f)] public float dashWallJumpGraceTime = 0.24f;
}
