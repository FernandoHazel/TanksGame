# TanksGame

Prototipo de un **juego de conducción y aventuras** para **PC y móviles**, desarrollado en Unity por Fhazel.

> Estado: prototipo en desarrollo. El proyecto se limpió para enfocarse en una sola escena de prototipo de conducción; el bucle de aventura, progresión y contenido final todavía están por construir.

## Visión del proyecto

La idea del juego es combinar conducción y exploración en escenarios pensados para jugar tanto en computadora como en dispositivos móviles. El proyecto busca una experiencia accesible, con controles cómodos en teclado/mando y pantalla táctil.

## Lo que incluye este prototipo

- **Escena única de prototipo** para iterar la conducción.
- **Conducción con física de ruedas** (`WheelCollider`) mediante `DriveController`.
- **Configuración de tracción**: FWD (delantera), RWD (trasera) o AWD (total).
- **Controles con Unity Input System** (`PlayerControls`) para teclado, gamepad y controles táctiles.
- **Cámara de seguimiento** para el vehículo.
- **Prefabs base** del prototipo (vehículo del jugador, cámara, canvas y GameManager).

## Convención de unidades

- La velocidad del vehículo/juego se maneja y se muestra en **km/h** (no en m/s) para facilitar lectura y ajuste.
- La física interna de Unity puede usar m/s cuando sea necesario, pero la conversión se hace al exponer/configurar valores en gameplay/UI.

## Controles

Acciones definidas en `Assets/Settings/PlayerControls.inputactions`.

| Acción | Teclado | Mando | Móvil |
| --- | --- | --- | --- |
| Mover / girar | `W`, `A`, `S`, `D` | Stick izquierdo | Joystick en pantalla (según la escena) |
| Acelerar | `W` (eje de movimiento) | Gatillo derecho (`RT`) | Botón en pantalla |
| Frenar / reversa | `S` (eje de movimiento) / freno | Gatillo izquierdo (`LT`) | Botón en pantalla |
| Apuntar (pruebas) | Flechas de dirección | Stick derecho | — |
| Disparar (pruebas) | `Espacio` | Botón sur / gatillo | — |

> Nota: algunas acciones (apuntar/disparar) existen en el mapa de entrada, pero pueden no usarse en la escena actual del prototipo.

## Escena

| Escena | Ruta | Uso |
| --- | --- | --- |
| Control Prototype | `Assets/Scenes/Control Prototype.unity` | Escena actual del prototipo de conducción |

Abre `Assets/Scenes/Control Prototype.unity` y presiona **Play** para probar el prototipo.

## Estructura del proyecto

```text
Assets/
├── Scenes/                # Escena de prototipo (Control Prototype)
├── Scripts/               # Lógica de conducción, cámara y utilidades
├── Prefabs/               # Vehículo del jugador, cámara, canvas y GameManager
├── Settings/              # Input Actions, perfiles URP y configuración de render
├── Assets-prototipo/      # Materiales, sprites y recursos del prototipo
└── UI/                    # Recursos de interfaz
```

Scripts relevantes:

- `Assets/Scripts/DriveController.cs`: controlador del vehículo (aceleración, frenado, dirección, tracción).
- `Assets/Scripts/CameraController.cs`: seguimiento de cámara.
- `Assets/Scripts/GameManager.cs` / `UIManager.cs`: base de flujo de juego/UI.
- `Assets/Scripts/LookAtCamera.cs` / `TurrerController.cs`: utilidades incluidas en el prototipo.

## Requisitos

- **Unity 6000.3.11f1** (ver `ProjectSettings/ProjectVersion.txt`)
- **Universal Render Pipeline 17.3**
- Paquetes clave: Input System, AI Navigation, Splines, Timeline, Post Processing, Recorder (ver `Packages/manifest.json`)

## Cómo abrir y ejecutar

1. Clona o descarga este repositorio.
2. Abre la carpeta del proyecto con **Unity Hub** usando Unity **6000.3.11f1**.
3. Espera la importación inicial de assets y paquetes.
4. Abre la escena `Assets/Scenes/Control Prototype.unity`.
5. Presiona **Play** en el Editor.

### Conexión con agentes de IA (Unity Pipeline / Unity CLI)

Shift + Tab sobre la terminal de opencode para alternar entre el modo plan y el modo build. También se puede usar el comando "/agents" para alternar entre los modos.

Modo plan: permite planificar cambios, revisar código y generar instrucciones para el agente de IA sin ejecutar comandos destructivos. Recomendable usarlo antes de hacer tareas granes como funcionalidades completas o refactors.
Modo build: es el encargado de ejecutar los cambios. Permite ejecutar comandos de Unity CLI para abrir el Editor, compilar, probar y generar builds. Para que un agente de IA (o Unity CLI) pueda conectarse al Editor, el proyecto usa el paquete **Unity Pipeline** (`com.unity.pipeline`, ya incluido en `Packages/manifest.json`). Recomandado usar sin modo plan primero sólo para tareas pequeñas como solución de bugs o sugerencias.

Para que un agente de IA (o Unity CLI) pueda conectarse al Editor, el proyecto usa el paquete **Unity Pipeline** (`com.unity.pipeline`, ya incluido en `Packages/manifest.json`).

Al clonar el repo en otra computadora, verifica este paso:

1. Instala Unity CLI (`unity`) en la máquina.
2. Abre este proyecto con Unity **6000.3.11f1** y espera a que se resuelva el paquete `com.unity.pipeline`.
3. Con el Editor abierto, confirma la conexión:

   ```powershell
   unity status --project-path "<ruta-del-proyecto>"
   ```

   Debe mostrar el Editor en estado `ready`.

Si el paquete no está instalado o falta resolverlo, puedes instalarlo con:

```powershell
unity pipeline install --project-path "<ruta-del-proyecto>"
```

> Nota: si el Editor entra en Safe Mode por errores de compilación, Unity Pipeline no se carga y la conexión no funcionará hasta corregirlos. Referencia: [Unity AI](https://unity.com/es/features/ai?utm_source=chatgpt.com&clickref=1101lEcbZEKw).

### Builds

Actualmente solo existe la escena `Assets/Scenes/Control Prototype.unity` en el proyecto. Antes de generar una build para PC o móvil, revisa la lista de escenas en **Build Settings** y configura esta escena como escena inicial.

## Plataformas objetivo

- **PC** (teclado y mando)
- **Móvil** (controles táctiles)

## Próximos pasos sugeridos

- Definir el bucle principal de aventura (objetivos, exploración, progresión).
- Consolidar la escena de conducción como base del juego.
- Integrar UI móvil definitiva (acelerar/frenar/giro) y ajustes de cámara.
- Añadir misiones, checkpoints y sistemas de guardado.
- Pulir físicas, feedback visual/sonoro y rendimiento en dispositivos móviles.

## Autor

Desarrollado por **Fhazel**.
