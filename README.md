# Diana Marina en Movimiento

**Autor:** Wilmer Contreras  
**Motor:** Unity 6.0.3.9f1  
**Plataforma:** 2D — Universal Render Pipeline (URP)  
**Lenguaje:** C# 9.0  

---

## Descripción

Juego 2D de tiro con arco ambientado en el mar. El jugador controla un arquero ubicado en un bote que debe disparar flechas hacia una diana flotante que se mueve horizontalmente sobre una boya. El objetivo es acumular la mayor cantidad de puntos posibles acertando en las diferentes zonas de la diana.

---

## Controles

| Acción | Control |
|--------|---------|
| Apuntar | Mover el mouse (define el ángulo de disparo) |
| Cargar fuerza | Mantener presionada la tecla **ESPACIO** |
| Disparar | Soltar la tecla **ESPACIO** |

---

## Sistema de Puntuación

La diana tiene 3 zonas de puntuación basadas en la distancia al centro:

| Zona | Puntos | Mensaje |
|------|--------|---------|
| Centro (amarillo) | **10** | "DIANA +10" |
| Anillos internos | **5** | "BUEN TIRO +5" |
| Anillos externos | **2** | "ROZANDO +2" |
| Fuera de la diana | **0** | "FUERA DE LA DIANA" |

Si la flecha lleva demasiada velocidad, pasa de largo y se muestra **"DEMASIADA FUERZA"**.

---

## Capturas del Juego

Imágenes incluidas en `Docs/Images/`.

### Vista General

![Vista general del juego](Docs/Images/1.png)

### Impacto de Flecha en la Diana

![Impacto de flecha en la diana](Docs/Images/2.png)

### Puntaje en Partida

![Puntaje en partida](Docs/Images/3.png)

---

## Estructura del Proyecto

```
Assets/
├── Scripts/
│   ├── ShootingController.cs    → Control de disparo, apuntado y UI de fuerza
│   ├── ArrowController.cs       → Física de la flecha y sistema de puntuación
│   ├── TargetMovement.cs        → Movimiento horizontal de la diana
│   ├── GameManager.cs           → Gestión de puntaje y mensajes en pantalla
│   └── Editor/
│       ├── BuildFullGame.cs     → Script de editor que construye toda la escena
│       └── CleanScene.cs        → Script de editor que limpia la escena
├── Prefabs/
│   └── Arrow.prefab             → Prefab de la flecha
├── Sprites/
│   ├── WhiteSquare.png          → Sprite base cuadrado
│   └── Circle256.png            → Sprite base circular
└── Scenes/
    └── SampleScene.unity        → Escena principal del juego
```

---

## Scripts Principales

### 1. ShootingController.cs
Controlador del arquero. Gestiona toda la entrada del jugador (mouse + teclado):
- **Apuntado:** Convierte la posición del mouse a coordenadas del mundo para calcular el ángulo de disparo (limitado entre 5° y 70°).
- **Carga de fuerza:** Al mantener ESPACIO, la fuerza sube gradualmente hasta un máximo de 55. La barra de fuerza cambia de color (verde → amarillo → rojo) y pulsa al superar el 80%.
- **Disparo:** Al soltar ESPACIO, instancia una flecha y le aplica velocidad en la dirección del ángulo actual.
- **Línea de trayectoria:** Dibuja una parábola predictiva con 20 segmentos usando la fórmula de tiro parabólico.

### 2. ArrowController.cs
Controla el comportamiento de cada flecha en vuelo:
- Rota la flecha para que siempre apunte en la dirección de su velocidad.
- Al entrar en el trigger de la diana, verifica si la velocidad es aceptable (< 65 u/s).
- Rastrea la distancia mínima al centro durante 0.05 segundos para determinar la zona de impacto.
- Calcula los puntos según la zona y los envía al GameManager.
- Fija la flecha a la diana (se convierte en hijo del objeto) y se autodestruye tras 2 segundos.

### 3. TargetMovement.cs
Mueve la diana horizontalmente de forma constante:
- Usa `Rigidbody2D.MovePosition()` en `FixedUpdate` para movimiento suave compatible con triggers.
- Se desplaza entre un límite izquierdo y derecho a velocidad configurable.
- Al alcanzar un límite, invierte la dirección automáticamente.

### 4. GameManager.cs
Gestor central del juego implementado como Singleton:
- **Patrón Singleton:** Garantiza una única instancia accesible desde cualquier script con `GameManager.Instance`.
- **AddScore(int):** Suma puntos y muestra el mensaje correspondiente.
- **ShowMissMessage():** Muestra "FUERA DE LA DIANA".
- **ShowOvershootMessage():** Muestra "DEMASIADA FUERZA".
- Los mensajes se muestran durante 1.5 segundos y desaparecen automáticamente.

---

## Arquitectura

```
ShootingController  →  Instancia flechas (ArrowController)
       ↓
ArrowController     →  Detecta colisión con diana (OnTriggerEnter2D)
       ↓
TargetMovement      →  Mueve la diana horizontalmente
       ↓
GameManager         →  Recibe puntos y actualiza la UI
```

---

## Física

La flecha sigue las ecuaciones de tiro parabólico:

```
x(t) = x₀ + vx · t
y(t) = y₀ + vy · t − ½ · g · t²
```

- Gravedad efectiva: `9.81 × 0.6 = 5.886 m/s²`
- Fuerza máxima: 55 unidades
- Ángulo: 5° a 70°

---

## Cómo Ejecutar

1. Abrir el proyecto en **Unity 6.0.3.9f1** o superior.
2. Abrir la escena `Assets/SampleScene.unity`.
3. Presionar **Play** en el editor de Unity.
4. Usar el **mouse** para apuntar y **ESPACIO** para cargar y disparar.

---

## Construcción de la Escena

El proyecto incluye scripts de editor en `Assets/Scripts/Editor/`:
- **BuildFullGame.cs:** Genera proceduralmente toda la escena (fondos, diana, bote, UI, prefabs y referencias).
- **CleanScene.cs:** Limpia la escena para reconstruirla desde cero.

Estos scripts se ejecutan desde el menú del editor de Unity, no durante el juego.
