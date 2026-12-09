# DESPAIR

Videojuego de supervivencia en realidad virtual para Meta Quest 2, 3 y 3S (Android standalone, APK, sin PC conectado).
Ambientación: ciudad oscura, abandonada y parcialmente invadida por la vegetación.

**Estado: base técnica (puntos 1 y 2 del encargo). Nada de esto se ha abierto en Unity ni compilado todavía.**

## Pila tecnológica

Unity 6 (6000.0 LTS) · C# · URP · OpenXR · XR Interaction Toolkit · Android ARM64 / IL2CPP.
Versiones de paquetes en `Packages/manifest.json` (URP 17.0.3, OpenXR 1.13.0, XRI 3.0.7, XR Management 4.5.0, Input System 1.11.2).
`ProjectSettings/ProjectVersion.txt` indica 6000.0.23f1: al abrirlo con un 6000.0.x más reciente, Unity Hub ofrecerá actualizar el parche.
Meta XR SDK no está incluido a propósito: aún no se necesita ninguna función específica de Meta. Se añadirá cuando haga falta.

## Cómo abrirlo

1. Unity Hub → Add project → carpeta `DESPAIR`. Instalar el módulo **Android Build Support** (con OpenJDK y Android SDK & NDK).
2. Esperar a que el Package Manager resuelva los paquetes. Si alguna versión no existe, usar la más cercana compatible con Unity 6.
3. Menú **DESPAIR → 1. Configurar proyecto**: cambia a Android, ajusta jugador/URP/OpenXR y muestra un informe paso a paso.
4. Menú **DESPAIR → 2. Crear escena inicial**: genera `DESPAIR_Main` y la añade a Build Settings.
5. Menú **DESPAIR → 3. Validar proyecto**: comprueba la configuración real. Corregir lo que marque FALLO.
6. File → Build Settings → Android → Build (APK) → instalar con `adb install` o SideQuest.

## Arquitectura

```
Assets/_Despair/
  Scripts/
    Core/         Despair.Core        ServiceLocator, EventBus<T>, estado global, IPlayerPoseSource, bootstrap
    Characters/   Despair.Characters   HumanoidBody (contrato anatómico), CharacterVisualSwapper, PlayerCharacter, humano provisional
    XR/           Despair.XR          DespairXRRig (único punto que conoce el rig XR)
    Editor/       Despair.Editor      Configuración del proyecto, constructor de escena, validador
  Art/ Audio/ Prefabs/ Scenes/ Settings/
```

- `Characters` solo depende de `Core`; no conoce XR. El avatar recibe la pose del jugador a través de `IPlayerPoseSource`.
- Cambiar el modelo de un personaje no toca su lógica: `CharacterVisualSwapper.Swap(prefab)` solo exige un `HumanoidBody` con cabeza, torso, 2 brazos y 2 piernas; si falta algo, rechaza el modelo y conserva el anterior.
- Los sistemas se comunican por eventos tipados (`EventBus<T>`) y servicios por interfaz, no por referencias directas.

## Sin verificar (revisar al abrir en Unity)

- Que el proyecto compile: los scripts de Editor usan APIs de OpenXR/XR Management/URP que pueden variar entre versiones de paquete.
- Que el paso XR del menú 1 asigne de verdad el loader OpenXR. Si falla, activar a mano en Project Settings → XR Plug-in Management → Android → OpenXR, con **Meta Quest Support** y **Oculus Touch Controller Profile**.
- Los dispositivos de destino (Quest 2, 3, 3S) en las opciones de *Meta Quest Support*: no se configuran por script, marcarlos a mano.
- Que el manifiesto Android generado incluya los requisitos de VR de Quest.
- Rendimiento real en las gafas. Los valores de URP (MSAA x4, sombras a 15 m) son un punto de partida.

## Fuera de alcance por ahora

Movimiento, combate, enemigos, inventario, supervivencia, fabricación, equipamiento y el resto de sistemas de juego.
