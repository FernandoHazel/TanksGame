## Los valores de la escena son:
- Rigidbody: mass=1000, drag=0.1, angularDrag=0.05, centerOfMass=(0, 1.56, 0), constraints=None.
- DriveController (valores reales en escena): driveType=RWD, maxAcceleration=1500, brakeTorque=3000, maxSteerAngle=80, turnSensitivity=0.1, steerSpeed=0.5, coastBrakeTorque=10, maxCoastBrakeTorque=300.
- Fricción configurada en DriveController: forward/sideways stiffness=3 (extSlip/asymSlip como en código).
- WheelColliders en runtime: sf.stiffness=1, ff.stiffness=1, mass=20, radius=0.46, suspension spring=35000 damper=4500.
- Prueba rápida a ~80 km/h con input de giro completo: el ángulo aplicado resultó 8° (80 * 0.1). O sea, el giro es pequeño pero la configuración es confusa (maxSteerAngle/turnSensitivity).

## Por qué probablemente hace trompo >80 km/h en curva
1. Dirección no sensible a la velocidad (causa principal típica). Steer() aplica el mismo ángulo a cualquier km/h. A 80+ km/h el mismo ángulo pide más fuerza lateral de la que el neumático trasero puede dar.
2. RWD + torque completo al girar. Con driveType=RWD y maxAcceleration=1500 solo atrás, acelerar en curva satura las ruedas traseras y pierde agarre lateral (sobreviraje/trompo).
3. Centro de masa alto (y=1.56). Transfiere mucho peso en curva y descarga la rueda trasera interna, facilitando el spin.
4. Poco amortiguamiento de yaw (angularDrag=0.05). Una vez empieza a girar, la rotación se conserva mucho.
5. Agarre lateral/fricción a revisar. Los WheelColliders reportaron stiffness=1 en runtime aunque el componente tenía stiffness=3; conviene confirmar en Inspector que setupWheelPhysics() esté aplicando la curva esperada (y subir agarre lateral si hace falta).
6. Sin ayudas de estabilidad. No hay reducción de torque por deslizamiento, ni anti-roll bar, ni diferencial/limite de giro por velocidad.

## Qué ajustaría (prioridad)
Valores en km/h para lo que se expone/ajusta:
- Reducir ángulo de giro con la velocidad (recomendado): p. ej. ángulo máximo efectivo 30° a baja velocidad y 5–10° a 80–120 km/h (Mathf.Lerp por speedKmh). Mantener física en m/s solo internamente.
- Normalizar steering: usar maxSteerAngle real (25–35°) y turnSensitivity=1 (o renombrar con cuidado si se toca código) para evitar la confusión 80*0.1.
- Bajar CoM: probar centerOfMass.y ~0.2–0.6 (ajustar en escena/prefab y validar que no se clave).
- Reducir torque al girar / a alta velocidad: limitar motorTorque cuando abs(steerAngle) y speedKmh son altos (especialmente en RWD).
- Subir estabilidad: angularDamping ~0.5–2 para amortiguar trompos; evaluar sideways stiffness 1.5–2.5 si el neumático patina.
- Opcional: anti-roll bar (script) y/o cambiar a AWD para el prototipo si se busca manejo más fácil.