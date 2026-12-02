```mermaid
C4Context
    title Nivel 1: Diagrama de Contexto del Sistema - gemini-moons

    Person(jugador, "Jugador Humano", "Comandante táctico que controla flotas, gestiona el modo de radar y observa la telemetría.")
    System_Ext(fs, "Sistema de Archivos (OS)", "Almacena archivos de configuración de unidades, parámetros físicos y registros de semillas.")
    System_Ext(bench, "Entorno Headless / Benchmarks", "Ejecuta pruebas de estrés y rendimiento (ej. BenchmarkDotNet) sin renderizado gráfico.")

    System(gemini_moons, "Sistema gemini-moons", "Simulador de estrategia táctica espacial 2D en tiempo real a 30 Hz con física newtoniana, niebla de guerra e IA estocástica (EKF).")

    Rel(jugador, gemini_moons, "Envía órdenes de movimiento/selección y control de cámara; visualiza mapa táctico y telemetría", "Mouse / Teclado / Pantalla")
    Rel(gemini_moons, fs, "Lee parámetros de balanceo, constantes de formación y escribe/lee semillas de partida", "E/S de Archivos (JSON/TOML)")
    Rel(bench, gemini_moons, "Ejecuta simulación acelerada y recolecta métricas de tiempo de pared y GC", "CLI / API .NET")

    UpdateLayoutConfig($c4ShapeInRow="3", $c4BoundaryInRow="1")
```

===

```mermaid
C4Container
    title Nivel 2: Diagrama de Contenedores - gemini-moons

    Person(jugador, "Jugador Humano", "Interactúa con la interfaz táctica 2D.")
    System_Ext(fs, "Sistema de Archivos", "Configuración de unidades y semillas.")
    System_Ext(bench, "Runner Headless", "Pruebas automatizadas y perfilado de rendimiento.")

    System_Boundary(c1, "Sistema gemini-moons (GNU/Linux x86-64)") {
        Container(python_ui, "Cliente de Visualización y UI", "Python 3.12+, Pygame", "Renderiza el mapa vectorial a FPS independientes, muestra la niebla de guerra, grafica telemetría/distribuciones EKF y captura entrada del usuario.")
        
        Container(ipc_bridge, "Canal IPC y Serialización Binaria", "Memoria Compartida / SOCK_SEQPACKET (Structs planos / FlatBuffers)", "Transporte lock-free (< 2 ms). Transfiere Commands secuenciados hacia el motor y expone Snapshots filtrados de solo lectura hacia la UI.")
        
        Container(csharp_engine, "Motor de Simulación e IA", "C# / .NET 10 (SoA, AVX2, Multi-hilo)", "Única fuente de verdad (30 Hz, < 4 ms/tick, 0 GC). Ejecuta física newtoniana, colisiones, combate, radar simétrico e IA con Filtro de Kalman Extendido.")
    }

    Rel(jugador, python_ui, "Selecciona flotas, emite órdenes y mueve la cámara", "Eventos Mouse / Teclado")
    Rel(python_ui, jugador, "Muestra estado táctico, contactos y panel de telemetría", "Renderizado Vectorial 2D")

    Rel(python_ui, ipc_bridge, "Escribe Commands de intención (ej. MoveFleetCommand)", "Binario secuenciado")
    Rel(ipc_bridge, csharp_engine, "Entrega cola de Commands al inicio del tick", "Lectura sin bloqueos")
    
    Rel(csharp_engine, ipc_bridge, "Publica Snapshot filtrado (solo entidades visibles y telemetría)", "Escritura binaria (< 2 ms)")
    Rel(ipc_bridge, python_ui, "Lee último Snapshot disponible para renderizado", "Lectura de solo lectura")

    Rel(csharp_engine, fs, "Carga parámetros de unidades/física y guarda semillas", "E/S de Archivos")
    Rel(bench, csharp_engine, "Instancia y ejecuta ticks sin cliente gráfico", "Invocación directa .NET")

    UpdateLayoutConfig($c4ShapeInRow="2", $c4BoundaryInRow="1")
```

===

```mermaid
C4Component
    title Nivel 3: Diagrama de Componentes - Motor C y Cliente Python (gemini-moons)

    Person(jugador, "Jugador Humano", "Controla flotas y observa el mapa táctico.")
    System_Ext(fs, "Sistema de Archivos", "JSON/TOML de unidades y semillas.")
    System_Ext(bench, "Runner Headless", "BenchmarkDotNet / Pruebas CI.")

    Container_Boundary(csharp_proc, "Contenedor: Motor de Simulación e IA (C# / .NET 10)") {
        Component(orchestrator, "TickOrchestrator", "C# Loop 30 Hz", "Coordina el ciclo de vida del tick, sincroniza fases paralelas y mide tiempos de pared.")
        Component(builder, "ProceduralWorldBuilder", "C# / PRNG Sembrado", "Carga configuración y genera cuerpos celestes y flotas iniciales de forma determinista.")
        Component(soa_state, "WorldStateSoA", "Memoria Contigua / Structs", "Almacén preasignado (0 GC) con arreglos SoA para física, integridad y sensores.")
        Component(cmd_proc, "CommandProcessor", "C# Queue", "Valida y aplica Commands secuenciados (jugador e IA) al inicio del tick.")
        Component(physics, "PhysicsAndCollisionEngine", "C# SIMD / AVX2 / Parallel", "Integra gravedad, leyes de enjambre y resuelve colisiones continuas.")
        Component(combat, "CombatResolver", "C# / Proceso Poisson", "Calcula degradación de blindaje y destrucción de unidades.")
        Component(sensors, "SensorAndFogEngine", "C# / Modelo Polar + Ruido", "Evalúa detección simétrica, ruido gaussiano y memoria de contactos.")
        Component(ai_agent, "StochasticAIAgent", "C# / EKF + Fisher-Rao", "Estima estado enemigo bajo niebla de guerra y emite Commands tácticos.")
        Component(pub, "SnapshotPublisher", "C# / Span<byte>", "Filtra estado visible para el jugador y serializa el Snapshot (< 2 ms).")
    }

    Container_Boundary(ipc, "Contenedor: Canal IPC") {
        ComponentDb(shm_commands, "RingBuffer Commands", "Memoria Compartida / Socket", "Cola lock-free de órdenes Python -> C#.")
        ComponentDb(shm_snapshot, "DoubleBuffer Snapshot", "Memoria Compartida", "Buffer de solo lectura C# -> Python.")
    }

    Container_Boundary(python_proc, "Contenedor: Cliente de Visualización y UI (Python / Pygame)") {
        Component(ipc_client, "IpcBridgeClient", "Python ctypes / mmap", "Lee Snapshots binarios sin bloquear y envía Commands serializados.")
        Component(input_ctrl, "InputAndCameraController", "Python / Pygame Events", "Gestiona selección por mouse, cámara por teclado y genera Commands.")
        Component(renderer, "TacticalRadarRenderer", "Python / Pygame Vector", "Renderiza mapa 2D, flotas, niebla de guerra y contactos históricos.")
        Component(telemetry, "TelemetryOverlay", "Python / Pygame UI", "Grafica tiempos por fase de C# y distribuciones EKF de la IA.")
    }

    %% Relaciones Externas e Inicialización
    Rel(builder, fs, "Lee config y semillas", "E/S")
    Rel(builder, soa_state, "Inicializa buffers SoA", "Escritura")
    Rel(bench, orchestrator, "Ejecuta ticks headless", "API")

    %% Flujo interno del Tick en C#
    Rel(orchestrator, cmd_proc, "1. Procesa órdenes")
    Rel(cmd_proc, shm_commands, "Lee Commands", "IPC")
    Rel(cmd_proc, soa_state, "Actualiza intenciones")

    Rel(orchestrator, physics, "2. Ejecuta física/colisiones")
    Rel(physics, soa_state, "Lee/Escribe pos, vel", "AVX2")

    Rel(orchestrator, combat, "3. Resuelve combate")
    Rel(combat, soa_state, "Aplica daño/bajas")

    Rel(orchestrator, sensors, "4. Evalúa sensores")
    Rel(sensors, soa_state, "Calcula visibilidad y ruido")

    Rel(orchestrator, ai_agent, "5. Ejecuta ciclo IA")
    Rel(sensors, ai_agent, "Entrega vista filtrada IA", "Solo lectura")
    Rel(ai_agent, cmd_proc, "Emite órdenes IA", "Interno")

    Rel(orchestrator, pub, "6. Publica estado")
    Rel(sensors, pub, "Entrega vista filtrada Jugador", "Solo lectura")
    Rel(ai_agent, pub, "Entrega covarianzas EKF", "Telemetría")
    Rel(pub, shm_snapshot, "Escribe Snapshot binario", "IPC < 2 ms")

    %% Flujo en Python
    Rel(jugador, input_ctrl, "Mouse / Teclado")
    Rel(input_ctrl, ipc_client, "Envía Command")
    Rel(ipc_client, shm_commands, "Escribe Command", "IPC")
    Rel(ipc_client, shm_snapshot, "Lee Snapshot", "IPC")
    Rel(ipc_client, renderer, "Pasa estado táctico")
    Rel(ipc_client, telemetry, "Pasa métricas y EKF")
    Rel(input_ctrl, renderer, "Transformación vista/zoom")
    Rel(renderer, jugador, "Renderizado 2D")
    Rel(telemetry, jugador, "Gráficos telemetría")

    UpdateLayoutConfig($c4ShapeInRow="3", $c4BoundaryInRow="1")
```