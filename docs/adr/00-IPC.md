# Elección en el IPC del mecanismo de transporte

Los snapshots de estado se transportarán por memoria compartida con triple buffer, de C# a Python en modo solo lectura. Los commands se transportarán por un unix domain socket `SOCK_SEQPACKET`.

- Snapshots por triple buffer cumple RIE-SW-07 (la simulación no espera a Python), porque el escritor nunca se bloquea por el lector. Además, el lector solo necesita conocer el último valor completo. Más no se debe de perder.
- Commands por socket cumple la semántica de evento (se pierden ni reordenan mensajes), y el sistema operativo entrega los límites de mensaje sin framing propio.

El canal único se descartó porque, con un Snapshot que se encola, un Python lento obliga al kernel a acumular mensajes, y eso viola RIE-SW-07 sin una política de descarte explícita.

Esto conlleva a mantener 2 IPC, gestionar la limpieza de la memoria compartida en `/dev/shm` si C# cae, por definir una política en caso de que C# se caiga pero Python continue existiendo y un desconocimiento actual del valor de una snapshot. Si el costo medido de publicación más serialización supera 2 ms con 5000 entidades, se reabre esta decisión.

# Política de caida de C# con Python viviendo
