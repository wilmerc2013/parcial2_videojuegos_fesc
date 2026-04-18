using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

/// <summary>
/// Controlador de disparo del arquero.
/// Gestiona la entrada del jugador (mouse + teclado), el sistema de apuntado,
/// la carga de fuerza, la línea de trayectoria predictiva y la creación de flechas.
/// Se adjunta al GameObject "ShootPoint".
/// </summary>
public class ShootingController : MonoBehaviour
{
    // ──────── Referencias y configuración (asignadas desde el Editor) ────────

    /// <summary>Prefab de la flecha que se instancia al disparar.</summary>
    public GameObject arrowPrefab;

    /// <summary>Punto de origen del disparo (posición del arco).</summary>
    public Transform shootPoint;

    /// <summary>Referencia a la diana (usada para la línea de apuntado).</summary>
    public Transform target;

    /// <summary>Fuerza máxima que puede alcanzar el disparo.</summary>
    public float maxForce = 55f;

    /// <summary>Velocidad a la que se carga la fuerza (unidades/segundo).</summary>
    public float chargeSpeed = 20f;

    /// <summary>Ángulo mínimo de disparo permitido (en grados).</summary>
    public float minAngle = 5f;

    /// <summary>Ángulo máximo de disparo permitido (en grados).</summary>
    public float maxAngle = 70f;

    // ──────── Elementos de la interfaz de usuario (UI) ────────

    /// <summary>Imagen de relleno de la barra de fuerza.</summary>
    public Image powerBarFill;

    /// <summary>Texto que muestra el porcentaje de fuerza actual.</summary>
    public TextMeshProUGUI powerPercentText;

    /// <summary>Fondo de la barra de fuerza (pulsa al superar el 80%).</summary>
    public Image powerBarBG;

    /// <summary>Texto que muestra el ángulo actual de apuntado.</summary>
    public TextMeshProUGUI angleText;

    /// <summary>Línea que dibuja la trayectoria predictiva de la flecha.</summary>
    public LineRenderer aimLine;

    // ──────── Variables internas ────────

    private float currentForce = 0f;        // Fuerza acumulada mientras se mantiene ESPACIO
    private bool isCharging = false;         // ¿Se está cargando el disparo?
    private Vector3 originalBarScale;        // Escala original de la barra de fuerza
    private Color bgDefaultColor;            // Color original del fondo de la barra
    private float currentAngle = 25f;        // Ángulo actual de apuntado en grados
    private Camera mainCam;                  // Referencia a la cámara principal

    /// <summary>
    /// Inicialización: obtiene la cámara, guarda valores por defecto de la UI
    /// y configura el LineRenderer si no existe.
    /// </summary>
    void Start()
    {
        mainCam = Camera.main;
        if (powerBarBG != null)
        {
            originalBarScale = powerBarBG.rectTransform.localScale;
            bgDefaultColor = powerBarBG.color;
        }
        UpdatePowerDisplay(0f); // Inicializar la barra de fuerza en 0%

        // Si no hay LineRenderer asignado, crear uno con valores por defecto
        if (aimLine == null)
        {
            aimLine = gameObject.AddComponent<LineRenderer>();
            aimLine.startWidth = 0.05f;
            aimLine.endWidth = 0.03f;
            aimLine.material = new Material(Shader.Find("Sprites/Default"));
            aimLine.startColor = new Color(1f, 1f, 1f, 0.6f);
            aimLine.endColor = new Color(1f, 1f, 1f, 0.15f);
            aimLine.sortingOrder = 20;
        }
    }

    /// <summary>
    /// Bucle principal: actualiza el apuntado, la línea de trayectoria
    /// y gestiona la entrada de ESPACIO para cargar/disparar.
    /// </summary>
    void Update()
    {
        UpdateAimDirection();  // Calcular ángulo según posición del mouse
        DrawAimLine();         // Dibujar la parábola de trayectoria

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // Al presionar ESPACIO: comenzar a cargar fuerza
        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            isCharging = true;
            currentForce = 0f;
        }

        // Mientras se mantiene ESPACIO: incrementar fuerza gradualmente
        if (keyboard.spaceKey.isPressed && isCharging)
        {
            currentForce += chargeSpeed * Time.deltaTime;
            currentForce = Mathf.Clamp(currentForce, 0f, maxForce);
            float pct = currentForce / maxForce;
            UpdatePowerDisplay(pct); // Actualizar barra de fuerza en la UI
        }

        // Al soltar ESPACIO: disparar la flecha y reiniciar la carga
        if (keyboard.spaceKey.wasReleasedThisFrame && isCharging)
        {
            Shoot();
            isCharging = false;
            currentForce = 0f;
            UpdatePowerDisplay(0f);
        }
    }

    /// <summary>
    /// Calcula el ángulo de apuntado basándose en la posición del mouse.
    /// Convierte coordenadas de pantalla a mundo y limita el ángulo
    /// entre minAngle y maxAngle.
    /// </summary>
    void UpdateAimDirection()
    {
        if (mainCam == null || shootPoint == null) return;

        var mouse = Mouse.current;
        if (mouse == null) return;

        // Convertir posición del mouse de pantalla a coordenadas del mundo
        Vector3 mouseWorld = mainCam.ScreenToWorldPoint(mouse.position.ReadValue());
        mouseWorld.z = 0f;

        // Calcular dirección desde el punto de disparo hacia el mouse
        Vector2 dir = (Vector2)(mouseWorld - shootPoint.position);

        if (dir.sqrMagnitude > 0.01f)
        {
            // Calcular ángulo con Atan2 y limitar al rango permitido
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            currentAngle = Mathf.Clamp(angle, minAngle, maxAngle);
        }

        // Mostrar el ángulo actual en la UI
        if (angleText != null)
            angleText.text = Mathf.RoundToInt(currentAngle) + "\u00B0";
    }

    /// <summary>
    /// Dibuja una parábola predictiva con LineRenderer (20 segmentos).
    /// Usa la fórmula de tiro parabólico: y = y₀ + vy·t − ½·g·t².
    /// El color de la línea cambia según la carga de fuerza.
    /// </summary>
    void DrawAimLine()
    {
        if (aimLine == null || shootPoint == null) return;

        // Convertir ángulo a radianes y obtener vector de dirección
        float rad = currentAngle * Mathf.Deg2Rad;
        Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

        int segments = 20; // Número de puntos de la línea
        aimLine.positionCount = segments;

        // Fuerza de previsualización: la actual si está cargando, 50% si no
        float previewForce = isCharging ? currentForce : maxForce * 0.5f;
        float gravity = 9.81f * 0.15f; // Factor de gravedad para la previsualización

        float totalTime = 0.45f; // Simular ~0.45 segundos de vuelo

        // Calcular cada punto de la parábola con tiro parabólico
        for (int i = 0; i < segments; i++)
        {
            float t = (i / (float)(segments - 1)) * totalTime;
            float x = shootPoint.position.x + dir.x * previewForce * t;
            float y = shootPoint.position.y + dir.y * previewForce * t - 0.5f * gravity * t * t;
            aimLine.SetPosition(i, new Vector3(x, y, 0));
        }

        // Cambiar color de la línea según la carga: blanco → amarillo → rojo
        if (isCharging)
        {
            float pct = currentForce / maxForce;
            Color lineColor;
            if (pct < 0.5f)
                lineColor = Color.Lerp(new Color(1f, 1f, 1f, 0.5f), new Color(1f, 1f, 0.2f, 0.7f), pct / 0.5f);
            else
                lineColor = Color.Lerp(new Color(1f, 1f, 0.2f, 0.7f), new Color(1f, 0.3f, 0.1f, 0.8f), (pct - 0.5f) / 0.5f);
            aimLine.startColor = lineColor;
            aimLine.endColor = new Color(lineColor.r, lineColor.g, lineColor.b, 0.1f);
        }
        else
        {
            // Sin carga: línea blanca semitransparente
            aimLine.startColor = new Color(1f, 1f, 1f, 0.4f);
            aimLine.endColor = new Color(1f, 1f, 1f, 0.1f);
        }
    }

    /// <summary>
    /// Actualiza la barra de fuerza en la UI.
    /// Colores: verde (0-40%) → amarillo (40-70%) → rojo (70-100%).
    /// Al superar el 80%, el fondo pulsa como advertencia visual.
    /// </summary>
    /// <param name="pct">Porcentaje de carga (0.0 a 1.0).</param>
    void UpdatePowerDisplay(float pct)
    {
        // Actualizar el relleno y color de la barra de fuerza
        if (powerBarFill != null)
        {
            powerBarFill.fillAmount = pct;

            // Interpolar color según el porcentaje: verde → amarillo → naranja → rojo
            Color barColor;
            if (pct < 0.4f)
                barColor = Color.Lerp(new Color(0.1f, 0.85f, 0.2f), new Color(1f, 0.9f, 0.1f), pct / 0.4f);
            else if (pct < 0.7f)
                barColor = Color.Lerp(new Color(1f, 0.9f, 0.1f), new Color(1f, 0.5f, 0f), (pct - 0.4f) / 0.3f);
            else
                barColor = Color.Lerp(new Color(1f, 0.5f, 0f), new Color(0.9f, 0.1f, 0.1f), (pct - 0.7f) / 0.3f);

            powerBarFill.color = barColor;
        }

        // Actualizar el texto del porcentaje
        if (powerPercentText != null)
        {
            int percent = Mathf.RoundToInt(pct * 100f);
            powerPercentText.text = percent + "%";
        }

        // Efecto de pulso en el fondo de la barra al superar el 80%
        if (powerBarBG != null && originalBarScale.sqrMagnitude > 0)
        {
            if (pct > 0.8f)
            {
                float pulse = 1f + Mathf.Sin(Time.time * 12f) * 0.03f;
                powerBarBG.rectTransform.localScale = originalBarScale * pulse;
                powerBarBG.color = Color.Lerp(bgDefaultColor, new Color(0.4f, 0.15f, 0.15f, 0.9f), (pct - 0.8f) / 0.2f);
            }
            else
            {
                powerBarBG.rectTransform.localScale = originalBarScale;
                powerBarBG.color = bgDefaultColor;
            }
        }
    }

    /// <summary>
    /// Instancia una flecha en la posición del ShootPoint y le aplica
    /// velocidad en la dirección del ángulo actual con la fuerza acumulada.
    /// </summary>
    void Shoot()
    {
        if (arrowPrefab == null || shootPoint == null) return;

        // Instanciar flecha en el punto de disparo
        GameObject arrow = Instantiate(arrowPrefab, shootPoint.position, Quaternion.identity);
        Rigidbody2D rb = arrow.GetComponent<Rigidbody2D>();

        // Calcular dirección a partir del ángulo actual
        float rad = currentAngle * Mathf.Deg2Rad;
        Vector2 direction = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

        // Aplicar velocidad = dirección × fuerza acumulada
        rb.linearVelocity = direction * currentForce;
    }
}
