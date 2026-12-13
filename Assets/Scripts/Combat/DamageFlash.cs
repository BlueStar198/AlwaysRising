using UnityEngine;

public class DamageFlash : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Alvo de dano que dispara o evento de impacto.")]
    [SerializeField] private DamageDummy damageSource;

    [Tooltip("SpriteRenderer que sera piscado ao sofrer dano.")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Flash")]
    [Tooltip("Cor exibida durante o flash de dano.")]
    [SerializeField] private Color flashColor = Color.red;

    [Tooltip("Duracao do flash em segundos.")]
    [Min(0.01f)] [SerializeField] private float flashDuration = 0.08f;

    private Color _originalColor;
    private float _flashTimer;

    private void Reset()
    {
        damageSource = GetComponentInParent<DamageDummy>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Awake()
    {
        if (!damageSource) damageSource = GetComponentInParent<DamageDummy>();
        if (!spriteRenderer) spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer)
            _originalColor = spriteRenderer.color;
    }

    private void OnEnable()
    {
        if (damageSource)
            damageSource.OnDamaged += TriggerFlash;
    }

    private void Update()
    {
        if (_flashTimer <= 0f) return;

        _flashTimer -= Time.deltaTime;
        if (_flashTimer <= 0f && spriteRenderer)
            spriteRenderer.color = _originalColor;
    }

    private void OnDisable()
    {
        if (damageSource)
            damageSource.OnDamaged -= TriggerFlash;

        _flashTimer = 0f;
        if (spriteRenderer)
            spriteRenderer.color = _originalColor;
    }

    public void TriggerFlash()
    {
        if (!spriteRenderer) return;

        spriteRenderer.color = flashColor;
        _flashTimer = flashDuration;
    }
}
