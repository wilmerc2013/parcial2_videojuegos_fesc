using UnityEngine;

/// <summary>
/// Controlador de movimiento de la diana.
/// Mueve la diana horizontalmente entre dos límites de forma constante,
/// invirtiendo la dirección al alcanzar cada extremo.
/// Se adjunta al GameObject "Diana".
/// </summary>
public class TargetMovement : MonoBehaviour
{
    /// <summary>Velocidad de desplazamiento horizontal (unidades/segundo).</summary>
    public float speed = 3f;

    /// <summary>Límite izquierdo del recorrido.</summary>
    public float leftLimit = -3f;

    /// <summary>Límite derecho del recorrido.</summary>
    public float rightLimit = 3f;

    private int direction = 1;   // Dirección actual: 1 = derecha, -1 = izquierda
    private Rigidbody2D rb;      // Componente de física 2D

    /// <summary>
    /// Inicialización: obtiene el componente Rigidbody2D.
    /// </summary>
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    /// <summary>
    /// Movimiento físico en FixedUpdate para compatibilidad con triggers.
    /// Usa MovePosition para desplazar la diana suavemente.
    /// Al alcanzar un límite, invierte la dirección del movimiento.
    /// </summary>
    void FixedUpdate()
    {
        Vector2 pos = rb.position;
        pos.x += direction * speed * Time.fixedDeltaTime; // Desplazar en X

        // Invertir dirección al llegar a los límites
        if (pos.x >= rightLimit)
            direction = -1;  // Cambiar a izquierda
        else if (pos.x <= leftLimit)
            direction = 1;   // Cambiar a derecha

        rb.MovePosition(pos); // Aplicar la nueva posición
    }
}
