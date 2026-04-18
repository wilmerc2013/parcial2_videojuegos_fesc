# Diana Marina en Movimiento — Documentación del Proyecto

**Autor:** Wilmer Contreras  
**Motor:** Unity 6.0.3.9f1  
**Plataforma:** 2D — Universal Render Pipeline (URP)  
**Lenguaje:** C# 9.0  

---

## 1. Descripción General

Juego 2D de tiro con arco ambientado en el mar. El jugador controla un arquero ubicado en un bote que debe disparar flechas hacia una diana flotante que se mueve horizontalmente sobre una boya. El objetivo es acumular la mayor cantidad de puntos posibles acertando en las diferentes zonas de la diana.

### Controles
| Acción | Control |
|--------|---------|
| Apuntar | Mover el mouse (define el ángulo de disparo) |
| Cargar fuerza | Mantener presionada la tecla **ESPACIO** |
| Disparar | Soltar la tecla **ESPACIO** |

---

## 2. Estructura de Archivos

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
│   └── Arrow.prefab             → Prefab de la flecha (generado por BuildFullGame)
└── Sprites/
    ├── WhiteSquare.png           → Sprite base cuadrado
    └── Circle256.png             → Sprite base circular
```

---

## 3. Arquitectura del Juego

El juego sigue una arquitectura basada en **componentes de Unity** con un **GameManager Singleton** como punto central de comunicación.

```
┌─────────────────────┐
│   ShootingController │ ← Input del jugador (mouse + teclado)
│   (ShootPoint)       │
└────────┬────────────┘
         │ Instancia flechas
         ▼
┌─────────────────────┐
│   ArrowController    │ ← Física 2D (Rigidbody2D + gravedad)
│   (Arrow prefab)     │
└────────┬────────────┘
         │ OnTriggerEnter2D
         ▼
┌─────────────────────┐     ┌──────────────────┐
│   Diana (Target)     │◄───│  TargetMovement   │
│   CircleCollider2D   │    │  (movimiento X)   │
│   trigger             │    └──────────────────┘
└────────┬────────────┘
         │ AddScore() / ShowMissMessage()
         ▼
┌─────────────────────┐
│   GameManager        │ ← Singleton: puntaje + mensajes UI
│   (Canvas/UI)        │
└─────────────────────┘
```

---

## 4. Scripts — Descripción Detallada

### 4.1 ShootingController.cs

**Ubicación:** Se adjunta al GameObject `ShootPoint` (posición: -5.8, 0.6).  
**Responsabilidad:** Maneja toda la entrada del jugador, el sistema de apuntado, la carga de fuerza y la creación de flechas.

#### Variables públicas principales
| Variable | Valor | Descripción |
|----------|-------|-------------|
| `maxForce` | 55 | Fuerza máxima de disparo |
| `chargeSpeed` | 20 | Velocidad de carga (unidades/segundo) |
| `minAngle` | 5° | Ángulo mínimo permitido |
| `maxAngle` | 70° | Ángulo máximo permitido |

#### Flujo de funcionamiento

1. **Apuntado (`UpdateAimDirection`):**
   - Convierte la posición del mouse de coordenadas de pantalla a coordenadas del mundo usando `Camera.ScreenToWorldPoint`.
   - Calcula el ángulo entre el punto de disparo y el mouse con `Mathf.Atan2`.
   - Limita el ángulo entre `minAngle` (5°) y `maxAngle` (70°).

2. **Carga de fuerza:**
   - Al presionar ESPACIO, `currentForce` empieza en 0 y sube a razón de `chargeSpeed` por segundo.
   - Se limita al valor `maxForce` (55).
   - La barra de fuerza cambia de color: **verde** (0-40%) → **amarillo** (40-70%) → **rojo** (70-100%).
   - Al superar el 80%, el fondo de la barra pulsa visualmente como advertencia.

3. **Disparo (`Shoot`):**
   - Al soltar ESPACIO, se instancia el prefab `Arrow` en la posición del `ShootPoint`.
   - Se calcula el vector de dirección: `(cos(ángulo), sin(ángulo))`.
   - Se asigna la velocidad: `rb.linearVelocity = dirección × currentForce`.

4. **Línea de trayectoria (`DrawAimLine`):**
   - Dibuja una parábola predictiva usando `LineRenderer` con 20 segmentos.
   - Aplica la fórmula de tiro parabólico: `y = y₀ + vy·t − ½·g·t²`.
   - La línea cambia de color según la carga (blanco → amarillo → rojo).

---

### 4.2 ArrowController.cs

**Ubicación:** Se adjunta al prefab `Arrow`.  
**Responsabilidad:** Controla el comportamiento de la flecha en vuelo, detecta colisiones con la diana y calcula la puntuación.

#### Sistema de puntuación por zonas

La diana tiene 3 zonas de puntuación basadas en la distancia al centro:

| Zona | Radio máximo | Puntos | Mensaje |
|------|-------------|--------|---------|
| Centro (amarillo) | ≤ 0.5 | **10** | "DIANA +10" |
| Anillos internos | ≤ 1.05 | **5** | "BUEN TIRO +5" |
| Anillos externos | ≤ 1.75 | **2** | "ROZANDO +2" |
| Fuera de la diana | > 1.75 | **0** | "FUERA DE LA DIANA" |

#### Flujo de detección

1. **Trigger Enter (`OnTriggerEnter2D`):**
   - Verifica que el objeto tenga tag "Target".
   - Mide la velocidad de entrada. Si supera `overshootSpeed` (65), la flecha pasa de largo → muestra "DEMASIADA FUERZA".
   - Si la velocidad es aceptable, marca `insideDiana = true` y comienza a rastrear la distancia mínima al centro.

2. **Rastreo en Update:**
   - Mientras la flecha está dentro de la diana, mide la distancia al centro en cada frame.
   - Guarda siempre la distancia mínima (`minDistToCenter`).
   - Después de 0.05 segundos, resuelve el impacto.

3. **Resolución (`ResolveHit`):**
   - Compara `minDistToCenter` con los radios de cada zona.
   - Llama a `GameManager.AddScore()` con los puntos correspondientes.
   - Fija la flecha a la diana (la hace "hijo" del objeto diana) y la destruye tras 2 segundos.

4. **Rotación en vuelo:**
   - En `Update`, la flecha rota para apuntar siempre en la dirección de su velocidad usando `Mathf.Atan2`.

#### Componentes físicos de la flecha
| Componente | Configuración |
|-----------|---------------|
| `Rigidbody2D` | gravityScale = 0.6, Continuous collision |
| `CircleCollider2D` | isTrigger = true, radio = 0.15, offset = (0.45, 0) |

---

### 4.3 TargetMovement.cs

**Ubicación:** Se adjunta al GameObject `Diana`.  
**Responsabilidad:** Mueve la diana horizontalmente de forma constante.

#### Funcionamiento
- Usa `Rigidbody2D.MovePosition()` en `FixedUpdate` para movimiento suave compatible con triggers.
- Se desplaza entre `leftLimit` (2) y `rightLimit` (9) a velocidad `speed` (3.2 unidades/segundo).
- Al alcanzar un límite, invierte la dirección.

```
        ← 3.2 u/s →
   [2] ════════════════ [9]
        Diana se mueve
```

---

### 4.4 GameManager.cs

**Ubicación:** GameObject `GameManager` (Singleton).  
**Responsabilidad:** Gestiona el puntaje global y los mensajes en pantalla.

#### Patrón Singleton
```csharp
void Awake()
{
    if (Instance == null)
        Instance = this;
    else
        Destroy(gameObject);
}
```
Esto garantiza que solo exista una instancia. Cualquier script puede acceder al GameManager con `GameManager.Instance`.

#### Métodos públicos
| Método | Descripción |
|--------|-------------|
| `AddScore(int points)` | Suma puntos y muestra mensaje según la cantidad |
| `ShowMissMessage()` | Muestra "FUERA DE LA DIANA" |
| `ShowOvershootMessage()` | Muestra "DEMASIADA FUERZA" |

Los mensajes se muestran durante 1.5 segundos y desaparecen automáticamente.

---

### 4.5 BuildFullGame.cs (Script de Editor)

**Ubicación:** `Assets/Scripts/Editor/`  
**Responsabilidad:** Genera proceduralmente toda la escena del juego desde cero.

Este script **no se ejecuta durante el juego**. Es una herramienta de editor que construye todos los elementos visuales y configura todas las referencias.

#### Secciones de construcción

| # | Sección | Qué genera |
|---|---------|------------|
| 1 | Camera Setup | Cámara ortográfica, tamaño 6, fondo azul cielo |
| 2 | Backgrounds | Cielo, horizonte, océano, olas, espuma, sol con rayos, nubes |
| 3 | Diana | 6 anillos concéntricos, mástil, boya flotante con espuma |
| 4 | Boat | Casco, cabina, marinero, arco, barandilla, bandera, estela |
| 5 | Arrow Prefab | Flecha con cuerpo, punta y plumas → se guarda como prefab |
| 6 | Shoot Point | Punto de disparo + ShootingController configurado |
| 7 | Game Manager | Singleton con referencia al UI |
| 8 | UI Canvas | Panel de puntos, barra de fuerza vertical, ángulo, mensajes |
| 9 | Wire References | Conecta todos los componentes entre sí |

#### Métodos auxiliares
- `MakeSprite()` — Crea un sprite en la escena con posición, escala y color.
- `MakeChildSprite()` — Crea un sprite hijo de un objeto padre.
- `MakeUIText()` — Crea un elemento de texto UI con TextMeshPro.

---

## 5. Física del Juego

### Tiro parabólico

La flecha sigue las ecuaciones de tiro parabólico:

```
x(t) = x₀ + vx · t
y(t) = y₀ + vy · t − ½ · g · t²
```

Donde:
- `(x₀, y₀)` = posición del ShootPoint (-5.8, 0.6)
- `vx = fuerza × cos(ángulo)`
- `vy = fuerza × sin(ángulo)`
- `g = 9.81 × gravityScale` = 9.81 × 0.6 = **5.886 m/s²**

### Ejemplo de trayectoria (fuerza 100%, ángulo 25°)
- Velocidad horizontal: 55 × cos(25°) = 49.8 u/s
- Velocidad vertical: 55 × sin(25°) = 23.2 u/s
- Distancia horizontal a diana: ~11.8 unidades
- Tiempo de vuelo: ~0.24 segundos

---

## 6. Interfaz de Usuario (UI)

La UI usa el sistema **Canvas** de Unity con **TextMeshPro** para texto de alta calidad.

### Layout

```
┌──────────────────────────────────────────────┐
│              ┌──────────┐                     │
│              │  PUNTOS  │                     │
│              │    0     │                     │
│              └──────────┘                     │
│                                               │
│                                               │
│          ┌───────────────────┐                │
│          │  DIANA +10        │                │
│          └───────────────────┘                │
│                                               │
│                                               │
│                                    ┌───┐      │
│                                    │0% │      │
│                             ┌───┐  ├───┤      │
│                             │ANG│  │   │      │
│                             │25°│  │▓▓▓│      │
│                             └───┘  │▓▓▓│      │
│                                    │FZA│      │
│  MOUSE → Apuntar                   └───┘      │
│  ESPACIO → Cargar y Disparar                  │
└──────────────────────────────────────────────┘
```

### Componentes UI
| Elemento | Posición | Descripción |
|----------|----------|-------------|
| Score Panel | Top center | Panel oscuro con label "PUNTOS" + número grande + línea azul |
| Message Text | Centro | Texto grande amarillo bold (auto-size 28-52px) |
| Power Bar | Bottom-right | Barra vertical con fill de abajo hacia arriba, glow azul |
| Angle Panel | Junto a la barra | Panel con label "ANG" + número dorado |
| Instructions | Bottom-left | Texto gris sutil con controles |

### Colores de la barra de fuerza
| Rango | Color |
|-------|-------|
| 0% - 40% | Verde → Amarillo |
| 40% - 70% | Amarillo → Naranja |
| 70% - 100% | Naranja → Rojo |
| > 80% | El fondo pulsa (efecto de advertencia) |

---

## 7. Elementos Visuales de la Escena

### Fondo marino
- **Cielo** con degradado (azul claro arriba, dorado en horizonte)
- **Sol** con rayos y resplandor (8 rayos geométricos)
- **Nubes** decorativas (3 nubes semitransparentes)
- **Océano** con capas: superficie, profundidad, olas y espuma

### Bote (Boat)
- Casco con quilla oscura y cuerpo azul marino
- Línea blanca de flotación
- Cubierta de madera
- Cabina con ventana azul
- Mástil con bandera roja
- Barandilla con 5 postes
- Marinero con gorra, arco y flecha en mano
- Estela de espuma en el agua

### Diana flotante
- 6 anillos concéntricos (beige → rojo → blanco → rojo → blanco → amarillo)
- Tamaños: 3.5, 2.8, 2.1, 1.4, 0.7, 0.3 unidades
- Mástil de madera conectando a la boya
- Boya naranja estilo salvavidas con franjas blancas
- Salpicadura y espuma en la base

### Flecha (Arrow prefab)
- Cuerpo de madera (marrón)
- Punta metálica plateada
- Plumas rojas en la cola

---

## 8. Configuración Técnica

### Componentes de la Diana
| Componente | Configuración |
|-----------|---------------|
| `Rigidbody2D` | Kinematic (necesario para MovePosition y triggers) |
| `CircleCollider2D` | isTrigger = true, radio = 1.75 |
| `TargetMovement` | speed=3.2, leftLimit=2, rightLimit=9 |

### Componentes de la Flecha
| Componente | Configuración |
|-----------|---------------|
| `Rigidbody2D` | Dynamic, gravityScale=0.6, Continuous |
| `CircleCollider2D` | isTrigger=true, radio=0.15, offset=(0.45, 0) |
| `ArrowController` | centerRadius=0.5, middleRadius=1.05, outerRadius=1.75 |

### Resolución de referencia
- Canvas: 1920×1080 con `ScaleWithScreenSize`
- Cámara ortográfica: tamaño 6

---

## 9. Cómo reconstruir la escena

Si se necesita regenerar la escena desde cero:

1. **Detener el juego** (si está corriendo)
2. En el menú de Unity, ejecutar el script `CleanScene.cs` (elimina todos los objetos excepto Camera y Global Light 2D)
3. Ejecutar el script `BuildFullGame.cs` (construye toda la escena)
4. Presionar **Play** para probar

---

## 10. Tecnologías Utilizadas

| Tecnología | Uso |
|-----------|-----|
| Unity 6 (URP) | Motor de juego, rendering 2D |
| C# 9.0 | Lenguaje de programación |
| Unity Physics 2D | Rigidbody2D, Collider2D, triggers |
| New Input System | Keyboard.current, Mouse.current |
| TextMeshPro | Textos UI de alta calidad |
| Canvas UI | Interfaz de usuario (Screen Space Overlay) |
| Editor Scripting | Generación procedural de la escena |
