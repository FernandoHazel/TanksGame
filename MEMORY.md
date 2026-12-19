# MEMORY.md - Tanks Game

Memoria del proyecto entre sesiones. Máximo ~50 líneas: resumir o eliminar lo que ya no aporte.

## Estado actual
- Prototipo de conducción (Unity 6000.3.11f1, URP) en `Assets/Scenes/Control Prototype.unity`.
- Movimiento frontal del vehículo + UI de prueba de manejo (`StraightRoadHandlingTest`) y audio básico.
- `DriveAudioManager`: motor con arranque -> idle en loop; RPM simulada por "marchas" (sube con velocidad en km/h al acelerar y cae al cambiar de marcha). Freno con loop + fade-out.
- `DriveController`: acelerar/frenar analógicos (0-1); dirección limitada por velocidad (`speedKmh`).

## Decisiones (y por qué)
- Velocidad gameplay/UI/config en **km/h** para legibilidad. Física interna en m/s solo cuando Unity/Rigidbody lo requiera; convertir en el límite.
- Sonido motor: una sola fuente/loop con pitch+volumen por RPM simulada; RPM solo sube al acelerar (evita "acelerar" al caer). Cambios de marcha automáticos por umbrales de km/h para sensación más realista.
- Unity CLI/Pipeline para validar en Editor/Play Mode (`unity status/console`, etc.).

## Aprendizajes y errores a evitar
- Al usar 2 `AudioSource` en el mismo objeto, no usar `GetComponent<AudioSource>()` ambiguo; asignar referencias por Inspector.
- Coast brake dinámico debe usar `abs(kmh)` y clamp para evitar frenadas excesivas.

## Próximos pasos
- Afinar en Inspector umbrales de marcha (`gearMaxSpeedsKmh`), `shiftDropRpm` y velocidades de subida/bajada de RPM según el feel.
