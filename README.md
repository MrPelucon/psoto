# NEXO — Laberinto 3D

Proyecto para **Unity 2021.1.3f1** (Built-in Render Pipeline). Se conserva SampleScene y los scripts originales como referencia. La nueva implementación está en Assets/Script/Nexo y utiliza exclusivamente primitivas de Unity para la geometría, con audio sintetizado mediante C#.

## Ejecutar

1. Abrir la raíz del repositorio en Unity Hub con la versión indicada.
2. Abrir Assets/Scenes/Laberinto01.unity y pulsar Play. Los mapas se construyen al iniciar la escena; antes de Play se ve el gestor.
3. Ingresar un nombre y comenzar. Las dos escenas están registradas en Build Settings.
4. WASD o flechas para mover; Tab alterna con ratón (clic sobre el suelo); C alterna cámara de seguimiento y cenital. Preferir cenital para planificar rutas.
5. La puerta dorada conduce al nivel siguiente o final. El atajo verde se habilita con 25 puntos del nivel y lleva al marcador verde.

## Reglas

| Elemento | Regla |
|---|---|
| Nivel 1 | 60 puntos del nivel en 120 segundos |
| Nivel 2 | 75 puntos del nivel en 105 segundos |
| Moneda | +25 puntos y se deshabilita |
| Muro / panel | -5 por impacto lateral |
| Obstáculo rotatorio / saltador | -10 por contacto |
| Tiempo crítico | Alarma en bucle a partir de 20 segundos restantes |
| Persistencia | Historial JSON local con nombre, score, fecha ISO, tiempo y resultado |

El puntaje total se conserva al cambiar de escena; cada escenario exige su propio incremento de puntaje. Los puntos pueden quedar negativos. Si las penalizaciones impiden alcanzar la meta, se puede empezar una nueva partida al terminar el tiempo. La puerta sube al cumplir el requisito, y el paso exige que siga cumpliéndose. El resultado se guarda también si se agota el tiempo. La ruta de puntajes.json es Application.persistentDataPath; en Windows suele ser %USERPROFILE%/AppData/LocalLow/[CompanyName]/[ProductName]/puntajes.json.

## Arquitectura

- MazeGame: reglas, estados, temporizador y presentación.
- GameSession: datos persistentes entre escenas.
- MazeLayout: mapas de caracteres y construcción de primitivas.
- MazePlayer / MazeCamera: entrada y cámaras.
- MazeObject: clase abstracta; PointPickup, RotatingHazard, JumpingHazard son tres especializaciones que sobrescriben Animate e Interact. Los tres prefabs derivados del prefab Coleccion se instancian en ambos mapas.
- MazeDoor: puerta elevable y paso condicionado.
- DynamicBackground / MazeAudio: ambientación y efectos.
- ScoreStore: persistencia JSON y ranking.

## Trazabilidad con la rúbrica (objetivo, no nota verificada)

| Criterio | Puntos | Evidencia |
|---|---:|---|
| Estilo | 5 | Responsabilidades separadas, nombres descriptivos, comentarios y fuente |
| Herencia y POO | 20 | MazeObject y tres clases concretas; encapsulación, abstracción y polimorfismo |
| Control | 5 | MazePlayer, Tab; dos cámaras con C |
| Sonido | 5 | MazeAudio: música, colisión, premio, descuento y alarma |
| Fondo dinámico | 5 | DynamicBackground y color cambiante de cámara |
| Obstáculos y prefabs | 10 | Tres prefabs instanciados en ambos niveles |
| Score, tiempo y nombre | 10 | MazeGame, HUD y pantalla final |
| Puertas | 10 | MazeDoor: salida por score y tiempo; atajo por score |
| Almacenamiento | 20 | ScoreStore, JSON y ranking |
| Funcionalidad y originalidad | 10 | Dos mapas nuevos, transición, victoria y derrota |

## Pruebas manuales pendientes en Unity

- Abrir la primera escena: comprobar Console sin errores, nombre obligatorio y HUD.
- Tab: probar teclado y ratón; C: alternar ambas cámaras en los dos niveles.
- Recoger moneda una vez; tocar muros (no el suelo) y ambos obstáculos; confirmar penalizaciones y sonidos.
- Probar puerta cerrada sin puntuación, atajo con 25 puntos, salida con 60/75 y tiempo restante.
- Confirmar continuidad del nombre, puntos y tiempo total en nivel 2.
- Esperar a 20 segundos y comprobar alarma repetida; agotar el tiempo y verificar resultado.
- Completar ambos niveles, revisar JSON, cerrar y reabrir; comprobar que se acumulan registros y ranking.
- Crear una build de escritorio desde File > Build Settings y repetir los flujos.

## Fuentes y autoría

Código de Nexo propuesto con asistencia de ChatGPT (OpenAI), 30-11-2026. Geometría y prefabs derivados del repositorio base MrPelucon/psoto (Coleccion.prefab); sin modelos externos. La documentación de la evaluación exige trabajo individual, declaración de fuentes y capacidad de explicar el código. Revisar y personalizar los mapas, reglas y código según las indicaciones del docente antes de presentar. No se ha ejecutado el editor Unity en el entorno de generación.
