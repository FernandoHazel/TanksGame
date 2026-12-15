# MEMORY.md - Tanks Game

Memoria del proyecto entre sesiones. Máximo al rededor de 50 líneas: resume o elimina lo que ya no te aporte.

## Estado actual
- Se ha implementado la lógica básica del movimiento frontal del vehículo incluyendo los primeros efectos de sonido.
- `Assets/Scripts/StraightRoadHandlingTest.cs`: la UI del volante ahora rota con `move.x` (input del jugador), con ángulo máximo y suavizado configurables; usa `localRotation`.
- `DriveController`: inputs de acelerar/frenar son analógicos (0-1) y el ángulo de dirección se reduce con la velocidad (`speedKmh` / `steerLimitDivider`).

## Descisiones (y por qúé)
- Se decidió que internamente para las físicas de Unity se utilice la velocidad de los Rigidbody en m/s pero de cara al jugador y para todos los demás cálculos internos del juego que no tengan que ver con las físicas toda la velocidad siempre se calcula en km/h.
- Se configuró el CLI de Unity para que puedas tener acceso al editor y probar por ti mismo en play mode los cambios que vamos realizando.

## Aprendizajes y errores a evitar
- (Vacío por ahora)

## Próximos pasos
- (Vacío por ahora)