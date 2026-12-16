using UnityEngine;

[CreateAssetMenu(fileName = "CrumblingFloorData", menuName = "AlwaysRising/Level/Crumbling Floor Data")]
public class CrumblingFloorData : ScriptableObject
{
    [Header("Timing")]
    [Tooltip("Tempo em segundos apos o jogador pisar antes do chao desmoronar.")]
    [Min(0.05f)] public float crumbleDelay = 0.5f;

    [Tooltip("Tempo em segundos ate o chao falso reaparecer.")]
    [Min(0.1f)] public float respawnDelay = 3f;

    [Header("Visual Feedback")]
    [Tooltip("Cor aplicada as celulas para diferenciar do chao solido normal.")]
    public Color baseTint = new Color(0.55f, 0.75f, 1f, 0.65f);

    [Tooltip("Cor aplicada as celulas prestes a desmoronar.")]
    public Color warningTint = new Color(1f, 0.25f, 0.25f, 0.95f);

    [Tooltip("Amplitude do tremor em unidades de mundo antes de quebrar.")]
    [Min(0f)] public float shakeAmplitude = 0.12f;

    [Tooltip("Frequencia do tremor antes de quebrar.")]
    [Min(1f)] public float shakeFrequency = 40f;
}
