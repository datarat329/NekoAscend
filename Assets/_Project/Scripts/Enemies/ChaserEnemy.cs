using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// El Purgador: persigue al jugador sin parar, acelera con la altura y cambia de fase.
/// Ruta: Assets/_Project/Scripts/Enemies/ChaserEnemy.cs
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class ChaserEnemy : MonoBehaviour
{
    [Header("Objetivo (si está vacío busca el tag Player)")]
    public Transform target;

    [Header("Velocidad")]
    [Tooltip("Segundos de ventaja al empezar el nivel")]
    public float startDelay = 2f;
    public float baseSpeed = 2.5f;
    [Tooltip("Velocidad extra por cada unidad de altura que sube el jugador")]
    public float speedPerUnit = 0.08f;
    public float maxSpeed = 8f;

    [Header("Rubber banding (si te alejas mucho, acelera)")]
    public float maxDistance = 16f;
    public float catchUpSpeed = 11f;

    [Header("Cuando el jugador reaparece")]
    [Tooltip("A cuántas unidades por debajo del jugador reaparece el enemigo")]
    public float respawnDistance = 12f;
    public float respawnGrace = 1.5f;
    [Tooltip("Si el jugador se mueve más que esto en un frame, se considera que reapareció")]
    public float teleportThreshold = 6f;

    [Header("Fases (por altura ganada)")]
    public float[] phaseHeights = { 15f, 30f };
    public Color[] phaseColors =
    {
        new Color(0.55f, 0.10f, 0.90f),
        new Color(1.00f, 0.18f, 0.58f),
        new Color(1.00f, 0.10f, 0.10f)
    };
    public float[] phaseScales = { 1f, 1.3f, 1.7f };

    [Header("Al atrapar al jugador")]
    public float killCooldown = 1.5f;
    public UnityEvent onCaughtPlayer;

    Rigidbody2D rb;
    SpriteRenderer sr;
    Animator anim;
    bool hasPhaseParam;
    Vector3 baseScale;

    bool active = true;
    float startY;
    float waitUntil;
    float nextKillTime;
    Vector2 lastPlayerPos;
    bool hasLast;
    int phase = -1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        var col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;

        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        hasPhaseParam = anim != null && anim.runtimeAnimatorController != null && HasParam("Phase");
        baseScale = transform.localScale;
    }

    void Start()
    {
        if (target == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) target = p.transform;
            else Debug.LogWarning("ChaserEnemy: no encontré ningún objeto con tag Player.");
        }

        if (target != null) startY = target.position.y;
        waitUntil = Time.time + startDelay;
        SetPhase(0);
    }

    void FixedUpdate()
    {
        if (!active || target == null) return;

        Vector2 playerPos = target.position;

        // Si el jugador "salta" de golpe, reapareció en un checkpoint: colocamos al enemigo detrás
        if (hasLast && Vector2.Distance(playerPos, lastPlayerPos) > teleportThreshold)
        {
            Vector2 behind = playerPos + Vector2.down * respawnDistance;
            rb.position = behind;
            transform.position = behind;
            waitUntil = Time.time + respawnGrace;
        }
        lastPlayerPos = playerPos;
        hasLast = true;

        float heightGained = Mathf.Max(0f, playerPos.y - startY);
        UpdatePhase(heightGained);

        if (Time.time < waitUntil) return;

        float speed = Mathf.Min(baseSpeed + heightGained * speedPerUnit, maxSpeed);
        if (Vector2.Distance(rb.position, playerPos) > maxDistance)
            speed = Mathf.Max(speed, catchUpSpeed);

        rb.MovePosition(Vector2.MoveTowards(rb.position, playerPos, speed * Time.fixedDeltaTime));
    }

    void Update()
    {
        // Latido visual simple para que se vea "vivo"
        float pulse = 1f + 0.06f * Mathf.Sin(Time.time * 6f);
        transform.localScale = baseScale * CurrentScale() * pulse;
    }

    void UpdatePhase(float heightGained)
    {
        int newPhase = 0;
        for (int i = 0; i < phaseHeights.Length; i++)
            if (heightGained >= phaseHeights[i]) newPhase = i + 1;

        if (newPhase != phase) SetPhase(newPhase);
    }

    void SetPhase(int newPhase)
    {
        phase = newPhase;
        if (sr != null && phaseColors.Length > 0)
            sr.color = phaseColors[Mathf.Min(phase, phaseColors.Length - 1)];
        if (hasPhaseParam) anim.SetInteger("Phase", phase);
    }

    float CurrentScale()
    {
        if (phaseScales.Length == 0) return 1f;
        return phaseScales[Mathf.Clamp(phase, 0, phaseScales.Length - 1)];
    }

    bool HasParam(string paramName)
    {
        foreach (var p in anim.parameters)
            if (p.name == paramName) return true;
        return false;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!active || Time.time < nextKillTime) return;

        GameObject go = other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : other.gameObject;
        if (!go.CompareTag("Player")) return;

        nextKillTime = Time.time + killCooldown;
        waitUntil = Time.time + killCooldown;

        // Llama a PlayerHealth.Die() si existe (no da error si no existe)
        go.SendMessage("Die", SendMessageOptions.DontRequireReceiver);
        onCaughtPlayer?.Invoke();
    }

    public void Deactivate() { active = false; }
    public void Activate() { active = true; waitUntil = Time.time + respawnGrace; }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, maxDistance);
    }
}
