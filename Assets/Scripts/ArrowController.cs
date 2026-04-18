using UnityEngine;

/// <summary>
/// Controlador de la flecha.
/// Gestiona el comportamiento en vuelo, la rotación hacia la dirección de movimiento,
/// la detección de colisiones con la diana y el cálculo de puntuación por zonas.
/// Se adjunta al prefab "Arrow".
/// </summary>
public class ArrowController : MonoBehaviour
{
    // ──────── Radios de las zonas de puntuación de la diana ────────

    /// <summary>Radio del centro amarillo: 10 puntos.</summary>
    public float centerRadius = 0.5f;

    /// <summary>Radio de los anillos internos: 5 puntos.</summary>
    public float middleRadius = 1.05f;

    /// <summary>Radio de los anillos externos: 2 puntos.</summary>
    public float outerRadius = 1.75f;

    /// <summary>Velocidad máxima permitida al impactar; si se excede, la flecha pasa de largo.</summary>
    public float overshootSpeed = 65f;

    // ──────── Variables internas de estado ────────

    private Rigidbody2D rb;                                  // Componente de física 2D
    private bool hasHit = false;                             // ¿Ya impactó la diana?
    private bool insideDiana = false;                        // ¿Está dentro del trigger de la diana?
    private bool isOvershooting = false;                     // ¿Pasó de largo por exceso de velocidad?
    private Transform dianaTransform;                        // Referencia al transform de la diana
    private float minDistToCenter = float.MaxValue;          // Distancia mínima registrada al centro
    private float timeInsideDiana = 0f;                      // Tiempo acumulado dentro de la diana

    /// <summary>
    /// Inicialización: obtiene el Rigidbody2D y programa la autodestrucción a los 6 segundos.
    /// </summary>
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, 6f); // Destruir la flecha tras 6 segundos para limpiar la escena
    }

    /// <summary>
    /// Cada frame:
    /// 1) Rota la flecha para que apunte en la dirección de su velocidad.
    /// 2) Si está dentro de la diana, rastrea la distancia mínima al centro
    ///    y resuelve el impacto después de 0.05 segundos.
    /// </summary>
    void Update()
    {
        // Rotar la flecha en la dirección de su velocidad mientras vuela
        if (!hasHit && rb.linearVelocity.sqrMagnitude > 0.1f)
        {
            float angle = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        // Rastrear distancia mínima al centro mientras está dentro de la diana
        if (insideDiana && !hasHit && !isOvershooting && dianaTransform != null)
        {
            float dist = Vector2.Distance(transform.position, dianaTransform.position);
            if (dist < minDistToCenter)
                minDistToCenter = dist;

            timeInsideDiana += Time.deltaTime;

            // Resolver el impacto tras un breve retardo para capturar la mejor posición
            if (timeInsideDiana > 0.05f)
            {
                ResolveHit();
            }
        }
    }

    /// <summary>
    /// Se ejecuta cuando la flecha entra al trigger de la diana.
    /// Verifica la velocidad: si es excesiva, muestra "DEMASIADA FUERZA";
    /// si es aceptable, comienza a rastrear la posición de impacto.
    /// </summary>
    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return;

        if (other.CompareTag("Target"))
        {
            float enterSpeed = rb.linearVelocity.magnitude;
            dianaTransform = other.transform;

            // Si la velocidad supera el límite, la flecha pasa de largo
            if (enterSpeed > overshootSpeed)
            {
                isOvershooting = true;
                if (GameManager.Instance != null)
                    GameManager.Instance.ShowOvershootMessage();
                return;
            }

            // Velocidad aceptable: iniciar rastreo de la posición dentro de la diana
            insideDiana = true;
            timeInsideDiana = 0f;
            minDistToCenter = Vector2.Distance(transform.position, other.transform.position);
        }
    }

    /// <summary>
    /// Se ejecuta cuando la flecha sale del trigger de la diana.
    /// Si estaba rastreando posición, resuelve el impacto antes de salir.
    /// </summary>
    void OnTriggerExit2D(Collider2D other)
    {
        if (hasHit) return;

        if (other.CompareTag("Target"))
        {
            // Si estaba en modo overshoot, simplemente reiniciar estado
            if (isOvershooting)
            {
                isOvershooting = false;
                insideDiana = false;
                return;
            }

            // Si estaba dentro de la diana, resolver el impacto ahora
            if (insideDiana)
            {
                ResolveHit();
            }
        }
    }

    /// <summary>
    /// Resuelve el impacto de la flecha en la diana.
    /// Compara la distancia mínima al centro con los radios de cada zona
    /// para determinar la puntuación obtenida:
    ///   - Centro (≤ 0.5):  10 puntos ("DIANA")
    ///   - Medio  (≤ 1.05):  5 puntos ("BUEN TIRO")
    ///   - Exterior(≤ 1.75): 2 puntos ("ROZANDO")
    ///   - Fuera:            0 puntos ("FUERA DE LA DIANA")
    /// </summary>
    void ResolveHit()
    {
        if (hasHit || dianaTransform == null) return;
        hasHit = true;

        // Tomar la última distancia y compararla con la mínima registrada
        float finalDist = Vector2.Distance(transform.position, dianaTransform.position);
        if (finalDist < minDistToCenter)
            minDistToCenter = finalDist;

        // Determinar zona y otorgar puntos al GameManager
        if (GameManager.Instance != null)
        {
            if (minDistToCenter <= centerRadius)
                GameManager.Instance.AddScore(10);       // Centro: 10 puntos
            else if (minDistToCenter <= middleRadius)
                GameManager.Instance.AddScore(5);        // Anillos internos: 5 puntos
            else if (minDistToCenter <= outerRadius)
                GameManager.Instance.AddScore(2);        // Anillos externos: 2 puntos
            else
                GameManager.Instance.ShowMissMessage();   // Fuera de la diana
        }

        // Fijar la flecha a la diana
        StickArrow(dianaTransform);
    }

    /// <summary>
    /// Fija la flecha a la diana: detiene su movimiento, desactiva la gravedad,
    /// la convierte en hijo del objeto diana y la destruye tras 2 segundos.
    /// </summary>
    /// <param name="parent">Transform de la diana al que se fija la flecha.</param>
    private void StickArrow(Transform parent)
    {
        rb.linearVelocity = Vector2.zero;          // Detener movimiento
        rb.gravityScale = 0f;                       // Desactivar gravedad
        rb.bodyType = RigidbodyType2D.Kinematic;    // Cambiar a cinemático
        transform.SetParent(parent);                // Hacer hijo de la diana
        Destroy(gameObject, 2f);                    // Autodestruir tras 2 segundos
    }
}
