1. Base simulación y configuración
    - [~] Parámetros en archivos de configuración (RNF-OBS-03)
    - [ ] Semilla y registro de la semilla de cada partida (RF-PAR-01, RF-PAR-02)
    - [ ] Tick fijo de 1/30 s, determinista (RF-MOV-02, RNF-CON-02)
    - [ ] Buffers preasignados y estructuras SoA (RNF-MEM-02, RNF-MEM-03)
2. Mapa y generación procedural
    - [ ] Generación reproducible de estrellas, planetas, satélites y meteoroides
    - [ ] Gravedad y dinámica celestial (RF-MOV-05)
3. Unidades y movimiento
    - [ ] Modelo de unidades y flotas con posición, velocidad y aceleración (RF-MOV-01)
    - [ ] Clases Acorazado, Crucero y Explorador (RF-MOV-06)
    - [ ] Integración numérica de la dinámica (Apéndice A.1)
    - [ ] Formación en enjambre (RF-MOV-04, Apéndice A.2)
4. Colisiones
    - [ ] Detección sin atravesamiento (RF-COL-01)
    - [ ] Conservación de momento y rebotes con cuerpos celestes (RF-COL-02)
    - [ ] Destrucción probabilística por colisión (RF-COL-03)
5. Sensores y niebla de guerra
    - [ ] Radio de emisión y de detección, modo activo y pasivo (RF-SEN-01)
    - [ ] Lecturas ruidosas fuera de rango (RF-SEN-02, Apéndice A.3)
    - [ ] Registro de contactos y última posición conocida (RF-SEN-03)
6. Combate
    - [ ] Daño discreto por tick con degradación monótona (RF-CMB-01, Apéndice A.4)
    - [ ] Disparo solo sobre contactos registrados (RF-CMB-02)
    - [ ] Destrucción de unidades y derrota de flota (RF-CMB-03, RF-CMB-04)
7. Control de usuario y cámara
    - [ ] Selección por clic y arrastre, cancelación de órdenes (RF-CTL-01)
    - [ ] Movimiento y zoom de cámara por teclado (RF-CTL-02)
    - [ ] Commands validados en C# (RIE-SW-05, RIE-SW-06)
8. Puente IPC y visualización
    - [ ] Snapshots por memoria compartida y Commands por socket, según el ADR 01-IPC (RIE-SW-01, RIE-SW-03)
    - [ ] Snapshot filtrado que no expone posiciones ocultas (RIE-SW-04)
    - [ ] Render 2D independiente de la simulación (RIE-UI-01)
    - [ ] Telemetría de tiempos por fase (RNF-OBS-02, RIE-UI-02)
9. Partida completa sin IA
    - [ ] Condición de fin de partida (RF-PAR-03)
    - [ ] Pruebas de estrés y benchmarks en modo headless (RNF-OBS-01, RNF-PERF-01)
    - [ ] Paralelización y verificación de determinismo por hash (RNF-CON-01, RNF-CON-02)
10. Inteligencia artificial
    - [ ] Vista filtrada del estado para la IA (RF-IA-02, RF-IA-03)
    - [ ] Estado de creencia por flota enemiga (RF-IA-01)
    - [ ] Filtro de Kalman Extendido (Apéndice A.3)
    - [ ] Criterio de exploración basado en información, pendiente de definir (Apéndice A.5)
    - [ ] Distribuciones de probabilidad en telemetría (RF-IA-04)

*Notas:*
- Pruebas deterministas para 1. hasta 3.
- Política de caída de C# con Python vivo afecta al paso 8