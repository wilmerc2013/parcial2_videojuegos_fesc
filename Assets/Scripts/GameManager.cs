using UnityEngine;
using TMPro;

/// <summary>
/// Gestor principal del juego (Singleton).
/// Administra el puntaje global, muestra mensajes en pantalla
/// y sirve como punto central de comunicación entre los demás scripts.
/// Solo existe una instancia en toda la escena.
/// </summary>
public class GameManager : MonoBehaviour
{
    /// <summary>Instancia única del GameManager (patrón Singleton).</summary>
    public static GameManager Instance;

    /// <summary>Texto UI que muestra el puntaje acumulado.</summary>
    public TextMeshProUGUI scoreText;

    /// <summary>Texto UI para mensajes temporales ("DIANA +10", "FUERA", etc.).</summary>
    public TextMeshProUGUI messageText;

    private int score = 0; // Puntaje acumulado del jugador

    /// <summary>
    /// Implementación del patrón Singleton:
    /// Si no existe instancia, esta se convierte en la única;
    /// si ya existe otra, este objeto se destruye.
    /// </summary>
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    /// <summary>
    /// Inicialización: actualiza la UI de puntaje y limpia los mensajes.
    /// </summary>
    void Start()
    {
        UpdateScoreUI();
        if (messageText != null)
            messageText.text = "";
    }

    /// <summary>
    /// Suma puntos al puntaje global y muestra un mensaje según la cantidad:
    ///   - 10+ puntos: "DIANA +10"
    ///   - 5+ puntos:  "BUEN TIRO +5"
    ///   - Menos:      "ROZANDO +2"
    /// </summary>
    /// <param name="points">Puntos a sumar.</param>
    public void AddScore(int points)
    {
        score += points;
        UpdateScoreUI();

        // Seleccionar mensaje según los puntos obtenidos
        string msg;
        if (points >= 10)
            msg = "DIANA  +" + points;
        else if (points >= 5)
            msg = "BUEN TIRO  +" + points;
        else
            msg = "ROZANDO  +" + points;

        ShowMessage(msg);
    }

    /// <summary>Muestra el mensaje "FUERA DE LA DIANA" cuando la flecha falla.</summary>
    public void ShowMissMessage()
    {
        ShowMessage("FUERA DE LA DIANA");
    }

    /// <summary>Muestra el mensaje "DEMASIADA FUERZA" cuando la flecha pasa de largo.</summary>
    public void ShowOvershootMessage()
    {
        ShowMessage("DEMASIADA FUERZA");
    }

    /// <summary>Actualiza el texto de puntaje en la UI.</summary>
    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = score.ToString();
    }

    /// <summary>
    /// Muestra un mensaje temporal en pantalla durante 1.5 segundos.
    /// Cancela cualquier mensaje anterior pendiente.
    /// </summary>
    /// <param name="msg">Texto del mensaje a mostrar.</param>
    private void ShowMessage(string msg)
    {
        if (messageText != null)
        {
            messageText.text = msg;
            CancelInvoke(nameof(ClearMessage));    // Cancelar temporizador anterior
            Invoke(nameof(ClearMessage), 1.5f);    // Ocultar tras 1.5 segundos
        }
    }

    /// <summary>Limpia el texto del mensaje en pantalla.</summary>
    private void ClearMessage()
    {
        if (messageText != null)
            messageText.text = "";
    }
}
