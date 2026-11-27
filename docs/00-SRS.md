# 1. Introducción y Alcance
## In-Scope
- Combate táctico 1v1 entre un jugador humano y una IA en un mapa 2D.
- Simulación 2D de las unidades y del mapa
- Generación procedural reproducible (a partir de una semilla) del escenario: estrellas, planetas, satélites, meteoroides y sistemas planetarios.
- Física newtoniana: integración del movimiento, gravedad de los cuerpos celestes y colisiones.
- Formación en enjambre mediante una ley de control entre las unidades de una misma flota, dentro de un radio de N metros.
- Colisiones entre unidades y entre unidades y cuerpos celestes.
- Control de unidades por mouse: selección, movimiento y cancelación de órdenes.
- Control de la cámara por teclado
- Daño acumulado modelado como proceso de degradación (ver Apéndice A.4).
- Sincronización y ejecución del motor y la interfaz en el mismo frame, máximo 3 frame separados entre acción y consecuencia

## Out-Scope
- Editor de mapas
- Audio
- Sprites individuales para cada unidad (se usa representación vectorial).
- Gravedad ejercida por las unidades: las unidades no ejercen gravedad entre sí.
- Multijugador en red, campañas y más de dos bandos.

## Definiciones y Acrónimos
- Tick: paso discreto de simulación de duración fija, Δt = 1/30 s (≈ 33,3 ms).
- Snapshot: estado de solo lectura que C# publica al final de cada tick.
- Command: intención del usuario enviada desde Python a C# (por ejemplo, MoveFleetCommand).
- Flota: conjunto de unidades que se controla y se mueve como grupo.
- Radio de emisión: distancia a la que una flota puede ser detectada por el rival.
- Radio de detección: alcance del sensor propio de una flota.
- Niebla de guerra: restricción de la información del jugador y de la IA a lo que sus sensores detectan.
- Estado de creencia (belief state): estimación probabilística que la IA mantiene sobre la posición y velocidad de las flotas enemigas.
- EKF: Filtro de Kalman Extendido (Extended Kalman Filter).
- IPC: comunicación entre procesos (Inter-Process Communication). El mecanismo concreto es memoria compartida y `SOCK_SEQPACKET`
- SoA: Structure of Arrays, disposición de datos por columnas en memoria contigua.
- GC: recolector de basura de .NET (Garbage Collector).

# 2. Descripción general del sistema
## Contexto
El sistema se compone de dos procesos. C# contiene la simulación, el motor del juego y la ejecución de la IA. Python (Pygame) es la capa de presentación: renderiza el estado publicado por C# y captura la entrada del jugador.

## Restricciones de diseño e implementación
- El cliente de Python tiene prohibido ejecutar lógica de física o estado de juego; toda mutación de estado ocurre exclusivamente en C#
- C# es la única fuente de verdad del estado de la partida.
- La IA no tiene una fuente de información mayor que la del jugador humano (ver RF-IA-02).
- La simulación es determinista: la misma semilla y la misma secuencia de Commands producen el mismo estado en cada tick (ver RNF-CON-02).
- El motor de C# debe poder ejecutarse sin cliente Python conectado (ver RNF-OBS-01).

## Supuestos y dependencias
- Hardware:
    - CPU x86-64 con soporte AVX2
    - Mínimo 1 núcleo físico
    - Memoria RAM: 512 MB
- Software:
    - .NET 10
    - Python 3.12+ con Pygame
    - Sistema operativo objetivo: GNU/Linux

# 3. Requisitios funcionales
## Gestión de flotas y movimiento (RF-MOV)
- RF-MOV-01: El sistema debe modelar unidades agrupadas en flotas con vectores de posición, velocidad y aceleración en un plano bidimensional continuo.
- RF-MOV-02: El movimiento debe resolverse en pasos de tiempo fijos (Δt = 1/30 s) y deterministas.
- RF-MOV-03: El jugador debe poder ordenar el movimiento de las unidades seleccionadas hacia un punto del mapa.
- RF-MOV-04: Las unidades de una misma flota deben seguir una ley de control de formación en enjambre basada en distancia euclidiana: cada unidad mantiene una distancia objetivo respecto a sus vecinos de la flota, dentro de un radio de N metros (N configurable, TBD). La ley se especifica en el Apéndice A.2.
- RF-MOV-05: Todas las unidades deben estar afectadas por la gravedad de los cuerpos celestes del mapa. Las unidades no ejercen gravedad sobre otras unidades.
- RF-MOV-06: El sistema debe soportar tres clases de unidad: Acorazado, Crucero y Explorador. Cada clase define sus parámetros (masa, blindaje, cadencia de fuego, velocidad máxima, radio de emisión y radio de detección) en un archivo de configuración. Los valores iniciales son TBD.

## Detección, Radar y Guerra electrónica (RF-SEN)
- RF-SEN-01: Cada flota debe tener un radio de emisión electromagnética y un radio de detección. El radar en modo activo debe incrementar el radio de emisión de la flota; el modo pasivo no lo modifica.
- RF-SEN-02: El sistema debe ocultar la posición exacta de las flotas enemigas fuera del rango de detección. Fuera de ese rango solo se entregan lecturas ruidosas, modeladas como z = h(x) + v con v ~ N(0, R) (Apéndice A.3).
- RF-SEN-03: Un contacto que deja de ser detectado debe conservarse como "última posición conocida" durante T ticks (TBD), mostrando su antigüedad, y luego eliminarse.
- RF-SEN-04: Las reglas de detección deben aplicarse de forma simétrica al jugador y a la IA.

## Resolución de combate (RF-CMB)
- RF-CMB-01: El daño debe calcularse de forma discreta por tick en función de la distancia, la clase de blindaje y la cadencia de fuego. El daño acumulado debe modelarse como un proceso de degradación, en oposición a un proceso de renovación o regenerativo: la integridad de una unidad solo disminuye durante la partida, sin reparación (Apéndice A.4).
- RF-CMB-02: Un arma solo puede disparar sobre un objetivo que esté en el registro de contactos del atacante, ya sea detectado en ese tick o como última posición conocida (RF-SEN-03).
- RF-CMB-03: Cuando la integridad de una unidad llega a cero, la unidad debe destruirse y eliminarse de su flota.
- RF-CMB-04: Una flota sin unidades debe considerarse derrotada.

## Colisiones (RF-COL)
- RF-COL-01: El sistema debe detectar, en cada tick, las colisiones entre unidades y entre unidades y cuerpos celestes, sin que los objetos se atraviesen aunque su velocidad sea alta (mediante barrido continuo o subpasos).
- RF-COL-02: Las colisiones entre unidades deben conservar el momento lineal. Las colisiones contra cuerpos celestes deben producir un rebote con coeficiente de restitución TBD.
- RF-COL-03: Una colisión puede destruir la unidad afectada con una probabilidad p que depende de la velocidad relativa y de la clase de blindaje (Apéndice A.4). El muestreo aleatorio debe usar el generador sembrado de la partida.

## Inteligencia Artificial (RF-IA)
- RF-IA-01: La IA debe mantener un estado de creencia por cada flota enemiga, con estimación de posición, velocidad y su matriz de covarianza. Debe predecir el estado en cada tick con la dinámica del modelo (incluida la gravedad) y actualizarlo con un Filtro de Kalman Extendido ante cada nueva lectura de radar.
- RF-IA-02: La IA solo puede usar su estado de creencia y la información que el jugador humano podría obtener con sus propios sensores. Tiene prohibido leer variables ocultas del estado real. Esta restricción debe garantizarse por arquitectura (la IA recibe una vista filtrada del estado, no el estado completo), no solo por convención.
- RF-IA-03: La IA solo puede usar su estado de creencia y la información que el jugador humano podría obtener con sus propios sensores. Tiene prohibido leer variables ocultas del estado real. Esta restricción debe garantizarse por arquitectura (la IA recibe una vista filtrada del estado, no el estado completo), no solo por convención.
- RF-IA-04: Las distribuciones de probabilidad de la IA deben estar disponibles para la telemetría (RIE-UI-02).

## Control de usuario (RF-CTL)
- RF-CTL-01: El jugador debe poder seleccionar unidades con el mouse, individualmente (clic) o por área (arrastre), y cancelar la orden en curso de las unidades seleccionadas.
- RF-CTL-02: El jugador debe poder desplazar y hacer zoom en la cámara mediante el teclado.

## Partida (RF-PAR)
- RF-PAR-01: Una partida debe iniciarse a partir de una semilla que genere el escenario y la posición inicial de las flotas de ambos bandos.
- RF-PAR-02: La semilla de cada partida debe registrarse para permitir reproducirla.
- RF-PAR-03: La partida termina cuando una flota queda derrotada (RF-CMB-04).

# 4. Requisitos de Interfaces Externas (Fronteras del Sistema)
Todo aquello que no es lógica pura del juego ni métricas internas de velocidad vive aquí (RIE-XX).

## Interfaz de software (RIE-SW)
- RIE-SW-01: El mecanismo de transporte está pendiente de decisión entre memoria compartida y pipes con nombre. La decisión debe registrarse en un ADR, con criterio de latencia (RNF-PERF-02) y compatibilidad de Python con .NET en el sistema operativo objetivo.
- RIE-SW-02: La serialización debe ser binaria con esquema versionado: FlatBuffers o structs planos de tamaño fijo, según la decisión de RIE-SW-01.
- RIE-SW-03: La dirección del flujo de datos es la siguiente: C# publica Snapshots de solo lectura y Python envía Commands de intención del usuario (por ejemplo, MoveFleetCommand).
- RIE-SW-04: Los Snapshots enviados a Python deben contener únicamente la información visible para el jugador: unidades propias, contactos detectados, últimas posiciones conocidas y telemetría. No deben incluir posiciones ocultas del enemigo, para que el cliente no pueda obtener información oculta.
- RIE-SW-05: Los Commands se encolan y se aplican al inicio del siguiente tick, ordenados por número de secuencia, para mantener el determinismo.
- RIE-SW-06: Todo Command debe validarse en C# (propiedad de la flota, rango de coordenadas, estado de la unidad). Los Commands inválidos se descartan y se registran.
- RIE-SW-07: La simulación no debe esperar a Python. Si en un tick no hay Commands, el tick se ejecuta con la cola vacía.

## Interfaz de usuario (RIE-UI)
- RIE-UI-01: El renderizado táctico 2D (estilo mapa vectorial o radar) debe ejecutarse a una tasa independiente de la simulación. Debe diferenciar visualmente los contactos actuales de las últimas posiciones conocidas. La interpolación entre Snapshots es opcional.
- RIE-UI-02: Debe existir un panel de telemetría en tiempo real que grafique los tiempos de ejecución de C# por fase y las distribuciones de probabilidad de la IA.

# 5. Requisitos No Funcionales (Presupuesto de Rendimiento y Calidad)
## Rendimiento y Latencia (RNF-PERF)
- RNF-PERF-01: El bucle de simulación en C# debe ejecutarse a 30 Hz, lo que implica un período de 33,3 ms por tick. La simulación debe consumir como máximo 4 ms de tiempo de pared por tick para hasta 5000 entidades activas, medido en el hardware de referencia definido en Supuestos.
- RNF-PERF-02: La serialización y transferencia de un Snapshot de hasta 5000 entidades debe completarse en menos de 2 ms.
- RNF-PERF-03: Un Command recibido debe aplicarse como máximo en el tick siguiente a su recepción.

## Gestión de Memoria y Simpatía Mecánica (RNF-MEM)
- RNF-MEM-01: El bucle crítico de simulación debe realizar cero asignaciones en el heap (0 bytes asignados) tras la inicialización de la partida. Como consecuencia, no debe ocurrir ninguna ejecución del GC (Gen 0, 1 o 2) durante el combate.
- RNF-MEM-02: Los datos de las entidades deben almacenarse en SoA, en memoria contigua, para aprovechar las líneas de caché L1/L2 y facilitar la vectorización con AVX2.
- RNF-MEM-03: Los buffers (entidades, cola de Commands, Snapshots) deben preasignarse con capacidad máxima fija durante la inicialización.

## Concurrencia y Determinismo (RNF-CON)
- RNF-CON-01: El procesamiento de físicas y detección debe paralelizarse a nivel de datos sobre los hilos disponibles, sin bloqueos (lock-free) en la ruta crítica.
- RNF-CON-02: Con la misma semilla y la misma secuencia de Commands, el estado de la partida debe ser idéntico tick a tick (mismo hash de estado), independientemente del número de hilos. Para cumplirlo, las reducciones entre hilos deben realizarse en un orden fijo.

## Observabilidad y Mantenibilidad (RNF-OBS)
- RNF-OBS-01: El motor en C# debe poder ejecutarse en modo headless (sin cliente Python) para pruebas automatizadas de estrés y benchmarks (por ejemplo, BenchmarkDotNet).
- RNF-OBS-02: El motor debe medir y exportar el tiempo de cada fase (físicas, colisiones, detección, IA y serialización) para alimentar RIE-UI-02.
- RNF-OBS-03: Los parámetros de juego (clases de unidad, radios, N de formación, coeficientes) deben residir en archivos de configuración y no en el código.

# 6. Apéndices y Modelos Matemáticos
En proyectos con fuerte carga algorítmica, se anexa la especificación formal para no sobrecargar los requisitos funcionales. Los apéndices A.1 a A.5 deben completarse antes de implementar RF-MOV, RF-SEN, RF-CMB e RF-IA.

## Apéndice A: Formulación matemática
 
### A.1 Dinámica de las unidades
Integración con paso fijo Δt = 1/30 s, por ejemplo Euler semi-implícito (o Verlet):
 
```
a_i = g(p_i) + u_i          g: gravedad de los cuerpos celestes; u_i: control de formación
v_i ← v_i + a_i · Δt
p_i ← p_i + v_i · Δt
```
 
### A.2 Ley de formación en enjambre
Para la unidad i, sobre los vecinos j de su misma flota con ||p_j − p_i|| ≤ R_vecindad (TBD):
 
```
u_i = Σ_j k · (||p_j − p_i|| − N) · (p_j − p_i) / ||p_j − p_i||
```
 
k es la ganancia y N la distancia objetivo, ambas TBD.
 
### A.3 Modelo de medición radar y EKF
Vector de estado x = [px, py, vx, vy]. La medición radar, respecto a la posición del sensor, es en coordenadas polares:
 
```
z = h(x) + v,   h(x) = [ sqrt(px² + py²), atan2(py, px) ],   v ~ N(0, R)
```
 
Como la dinámica incluye la gravedad, el sistema es no lineal y se usa EKF:
 
```
Predicción:   x⁻ = f(x),            P⁻ = F·P·Fᵀ + Q
Actualización: K = P⁻·Hᵀ·(H·P⁻·Hᵀ + R)⁻¹
               x = x⁻ + K·(z − h(x⁻))
               P = (I − K·H)·P⁻
```
 
F y H son los jacobianos de f y h respecto al estado.
 
### A.4 Degradación del daño y probabilidad de destrucción por colisión
- La integridad de una unidad parte de un valor inicial I₀ y decrece con cada impacto: Iₙ = Iₙ₋₁ − Dₙ, donde Dₙ depende de la distancia, el blindaje y la cadencia.
- Las llegadas de impactos se modelan como un proceso de Poisson de intensidad λ(distancia, cadencia).
- La teoría de la renovación y los procesos regenerativos describen sistemas que se reinician tras cada evento. Aquí el modelo es de deterioro monótono, por lo que esa teoría sirve como contraste y no como base del modelo.
- La probabilidad p de destrucción por colisión es función de la velocidad relativa y de la clase de blindaje, a definir.
### A.5 Criterio de exploración basado en información
El README menciona la "divergencia de Fisher-Rho". Este término no corresponde a una métrica estándar identificable, por lo que debe definirse con precisión antes de implementar RF-IA-03. Candidatas a evaluar: la información de Fisher de la medición radar o una divergencia entre distribuciones de creencia.
 
## Apéndice B: Ciclo de vida de un tick
 
```mermaid
sequenceDiagram
    participant P as Python (Pygame)
    participant Q as Cola de Commands
    participant S as Simulación C#
    participant IA as IA (paralela)
    participant SN as Publicación de Snapshot
 
    P->>Q: Commands (con número de secuencia)
    Q->>S: Inicio de tick: aplicar Commands válidos
    S->>S: Física y colisiones (paralelo)
    S->>S: Detección y niebla de guerra
    S->>IA: Vista filtrada del estado
    IA-->>S: Maniobras seleccionadas
    S->>SN: Snapshot de solo lectura
    SN-->>P: Serialización y envío (< 2 ms)
    P->>P: Render (tasa independiente)
```
