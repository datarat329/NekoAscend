# NekoAscend – Guía maestra para la IA de desarrollo

_Documento de instrucciones para la IA integrada en mi PC. Léelo completo antes de escribir una sola línea de código._

---

## 0. Cómo usar este documento

**Para ti (la IA):** este documento tiene tres funciones:

1. Explicarte **qué juego quiero hacer** (secciones 1 a 4).
2. Decirte **qué debes programar y con qué reglas** (secciones 5 a 9).
3. Decirte **cómo debes responderme y qué debes pedirme** (secciones 10 a 12).

**Mi nivel:** puedo seguir pasos de Unity (arrastrar componentes, crear prefabs, configurar el Inspector) si me los explicas con claridad, pero no soy experto. Usa términos técnicos de Unity y explícalos brevemente la primera vez.

---

## 1. Visión del juego

**Nombre:** NekoAscend

**Género:** plataformas 2D de **pixel art** con acción y puzles de agilidad, tema **futurista / cyberpunk**.

**Referencia visual y de ambiente:** el juego _Nine Sols_. Lo que quiero tomar de él es la **atmósfera** (escenarios oscuros y misteriosos, luces de neón suaves, sensación de tecnología antigua mezclada con futuro, movimiento preciso y fluido), no copiar su estilo de dibujo. **Nuestro juego es pixel art**, con paleta oscura y colores brillantes para lo jugable y lo peligroso.

**Protagonista:** **Nova**, una **gata sintoide** (androide con forma de gata, con piel/cuerpo sintético). Referencia de diseño: **Visión de Marvel** (cuerpo sintético, gema/cristal en la frente o el pecho que brilla, líneas limpias, aspecto elegante y tecnológico), pero con rasgos felinos: orejas, cola expresiva, ojos que brillan. Ella es una **mensajera**.

**Idea central:** _nunca puedes quedarte quieto_. Subes, saltas, resuelves y corres, todo bajo presión. Un enemigo te persigue y se vuelve más rápido y agresivo mientras más subes.

### Historia

La **Torre Nexus** es el cerebro de una ciudad flotante. Una falla convirtió al sistema de limpieza (**El Purgador**) en una entidad corrupta que "borra/limpia" todo lo que no pertenece al sistema. Nova debe salir en busca de ayuda para su dueño enfermo: tiene que llegar con su mensaje de auxilio al **nivel más alto de la Torre Nexus**, donde podrá transmitirlo.

**Uso de la historia en el juego:** pequeños textos en terminales, un cortometraje inicial (imagen estática + texto) y un final en la azotea cuando Nova envía el mensaje. Nada de diálogos largos.

---

## 2. Estructura del juego

- **5 niveles = 5 pisos** de la Torre Nexus, todos de **escalada vertical** (se sube).
- Cada nivel tiene un **objetivo claro**, **3 checkpoints** y **3 gemas ocultas**.
- **Muerte rápida:** al morir se reaparece en el último checkpoint en menos de 1 segundo (estilo _Celeste_ / _Super Meat Boy_).
- Las **gemas** desbloquean skins de Nova; las **monedas** son puntuación y desbloqueos menores.

| #   | Nivel                       | Tema visual                      | Objetivo                                   | Mecánicas nuevas que enseña                                          | Perseguidor                  |
| --- | --------------------------- | -------------------------------- | ------------------------------------------ | -------------------------------------------------------------------- | ---------------------------- |
| 1   | **Núcleo de Arranque**      | Azul oscuro y cian               | Llegar al ascensor                         | Correr, saltar, doble salto, agacharse, pinchos                      | Dron Centinela (lento)       |
| 2   | **Cámaras de Enfriamiento** | Hielo digital, turquesa y blanco | Recoger 3 llaves-chip y abrir la puerta    | Sprint, salto de pared, plataformas que se rompen y que parpadean    | Dron + brazo robótico        |
| 3   | **Invernadero Holográfico** | Verde neón y violeta             | Activar 3 interruptores                    | **Paredes de tela/esponja (adherirse)**, cuerdas, bloques empujables | El Purgador (forma Sombra)   |
| 4   | **Fundición de Plasma**     | Naranja, rojo y magenta          | Sobrevivir 90 s hasta que abra el ascensor | Plasma que sube, plataformas móviles, láseres                        | El Purgador (forma Agresiva) |
| 5   | **Cumbre del Núcleo**       | Negro, dorado y blanco           | Llegar a la terminal y enviar el mensaje   | Mezcla de todo + persecución final                                   | El Purgador (forma Final)    |

**Regla de diseño:** cada mecánica nueva se introduce primero en un lugar seguro, luego con peligro y después combinada con otras.

---

## 3. Stack técnico (fijo, no cambiar sin preguntarme)

| Tema      | Decisión                                                                                                                            |
| --------- | ----------------------------------------------------------------------------------------------------------------------------------- |
| Motor     | Unity (version -> la qu e detectes para este proyecto (6.6 6000.6.4f1))                                                             |
| Lenguaje  | C#                                                                                                                                  |
| Render    | 2D con **URP** (si el proyecto no lo tiene, dímelo y proponme el paso para activarlo)                                               |
| Entrada   | **Input System** (paquete nuevo) con un archivo `.inputactions`. Si el proyecto usa el sistema viejo, pregúntame antes de cambiarlo |
| Física    | `Rigidbody2D` + `Collider2D` (movimiento por velocidad, no por `AddForce`, para el jugador)                                         |
| Niveles   | `Tilemap` + `Tilemap Collider 2D` + `Composite Collider 2D` + **Rule Tiles** (2D Tilemap Extras)                                    |
| Cámara    | **Cinemachine** + **Pixel Perfect Camera** (16 PPU, referencia 320x180)                                                             |
| Animación | `Animator` con Animator Controller                                                                                                  |
| Tweens    | DOTween (si lo instalo) o `Animator`/corrutinas                                                                                     |
| UI        | TextMeshPro + Canvas                                                                                                                |
| Guardado  | `PlayerPrefs` o JSON simple                                                                                                         |

**Nota de versión:** en Unity 6 `Rigidbody2D.velocity` se llama `linearVelocity`. Usa el nombre correcto según la versión que detectes.

**Unidades:** **1 unidad de Unity = 1 tile = 16 píxeles.** Nova mide aproximadamente 1 tile de ancho y 1.5 de alto (sprite 16x24). Todos los valores numéricos de este documento están en esas unidades.

---

## 4. Estructura de carpetas

Crea (o verifica) esta estructura. No muevas ni borres nada existente sin avisarme.

```
Assets/
├── _Project/
│   ├── Art/ (Sprites, Tilesets, Animations, Materials)
│   ├── Audio/ (Music, SFX)
│   ├── Prefabs/ (Player, Enemies, Platforms, Hazards, Items, Checkpoints, UI)
│   ├── Scenes/ (MainMenu, Level_01 ... Level_05)
│   ├── Scripts/
│   │   ├── Player/
│   │   ├── Enemies/
│   │   ├── Platforms/
│   │   ├── Hazards/
│   │   ├── Items/
│   │   ├── Managers/
│   │   ├── UI/
│   │   └── Common/
│   └── Settings/ (InputActions, PhysicsMaterials2D, ScriptableObjects)
└── ThirdParty/
```

### Layers, Tags y Sorting Layers (créalos tal cual)

| Tipo           | Nombre                                                                           | Para qué sirve                            |
| -------------- | -------------------------------------------------------------------------------- | ----------------------------------------- |
| Layer          | `Ground`                                                                         | Suelo y paredes normales                  |
| Layer          | `ClingWall`                                                                      | Paredes de tela/esponja (adherentes)      |
| Layer          | `OneWay`                                                                         | Plataformas que se atraviesan desde abajo |
| Layer          | `Player`                                                                         | Nova                                      |
| Layer          | `Enemy`                                                                          | Enemigos                                  |
| Layer          | `Hazard`                                                                         | Pinchos, plasma, láseres                  |
| Layer          | `Pushable`                                                                       | Bloques empujables                        |
| Tag            | `Player`, `MovingPlatform`, `Checkpoint`, `Collectible`                          | Identificación                            |
| Sorting Layers | `Background`, `Midground`, `Ground`, `Props`, `Player`, `Foreground`, `FX`, `UI` | Orden de dibujo                           |

**Configuración de proyecto que debes darme como pasos:** Physics 2D (gravedad -9.81, jugador con Gravity Scale 3), Layer Collision Matrix (el enemigo perseguidor no colisiona con `Ground`), Pixel Perfect Camera, y que todos los sprites usen _Point (no filter)_, _Compression None_, _PPU 16_.

---

## 5. Jugador: Nova (especificación completa)

### 5.1 Componentes del prefab `Player`

`SpriteRenderer`, `Animator`, `Rigidbody2D` (Dynamic, Gravity Scale 3, Freeze Rotation Z, Continuous, Interpolate), `CapsuleCollider2D` (con Physics Material 2D de fricción 0), y los scripts de abajo. Hijos vacíos: `GroundCheck` (bajo los pies), `WallCheckLeft`, `WallCheckRight`, `CeilingCheck` (sobre la cabeza). Tag `Player`, layer `Player`.

### 5.2 Arquitectura de scripts (modular)

No quiero un único script gigante. Divide así (puedes proponer mejoras, pero explícame por qué):

| Script                                                  | Responsabilidad                                                                                                                  |
| ------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------- |
| `PlayerInputReader`                                     | Lee el Input System y expone: `Move` (Vector2), `JumpPressed`, `JumpHeld`, `JumpReleased`, `SprintHeld`, `CrouchHeld`. Nada más. |
| `PlayerCollisionSensors`                                | Detecta `IsGrounded`, `IsTouchingWallLeft/Right`, `IsTouchingClingWall`, `CeilingAbove`.                                         |
| `PlayerMovement`                                        | Máquina de estados y física: correr, sprint, agacharse, saltos, paredes.                                                         |
| `PlayerStats` (ScriptableObject `PlayerMovementConfig`) | Todos los números ajustables, para que yo pueda tocarlos desde el Inspector sin cambiar código.                                  |
| `PlayerAnimatorBridge`                                  | Envía al `Animator` los parámetros.                                                                                              |
| `PlayerHealth`                                          | Muerte, invencibilidad, reaparición.                                                                                             |
| `PlayerPowerUps`                                        | Velocidad temporal, invencibilidad, imán de monedas.                                                                             |

**Estados de `PlayerMovement`:** `Idle`, `Run`, `Sprint`, `Crouch`, `Jump`, `Fall`, `WallSlide`, `WallCling`, `WallJump`, `Hurt`, `Dead`.

### 5.3 Mecánicas de movimiento (valores iniciales ajustables)

| Mecánica                                             | Comportamiento                                                                                                                                                                                               | Valor inicial                                                                   |
| ---------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------------------- |
| **Correr**                                           | Aceleración y frenado suaves, control en el aire algo reducido                                                                                                                                               | Velocidad 6.5, aceleración 60, desaceleración 70, control aéreo 0.8             |
| **Sprint**                                           | Mantener botón. Mayor velocidad; el salto conserva el impulso                                                                                                                                                | Velocidad 10.5                                                                  |
| **Agacharse**                                        | Reduce el collider (alto 1.5 → 0.8) para pasar por huecos de 1 tile. Si hay techo encima, **no puede levantarse**. Velocidad reducida                                                                        | Velocidad 3                                                                     |
| **Deslizarse** (opcional, pregúntame antes)          | Agacharse mientras haces sprint da un deslizamiento corto                                                                                                                                                    | 0.5 s                                                                           |
| **Salto**                                            | Altura variable: soltar el botón corta el salto. _Coyote time_ y _jump buffer_                                                                                                                               | Fuerza 14, corte 0.5, coyote 0.1 s, buffer 0.12 s                               |
| **Caída**                                            | Gravedad más fuerte al caer para que se sienta ágil                                                                                                                                                          | Multiplicador 1.6, velocidad máxima de caída -20                                |
| **Doble salto**                                      | Un salto extra en el aire. Se recarga al tocar suelo **y al tocar una pared**                                                                                                                                | `maxAirJumps = 1`                                                               |
| **Deslizarse por pared (Wall Slide)**                | En el aire, tocando pared y empujando hacia ella: la caída se limita                                                                                                                                         | Velocidad de caída -2.5                                                         |
| **Salto de pared (Wall Jump)**                       | Salta hacia el lado contrario a la pared. Bloquea brevemente el control horizontal para que se note el impulso. También hay _wall coyote time_                                                               | Impulso (9, 13.5), bloqueo 0.15 s, coyote de pared 0.1 s                        |
| **Doble salto con pared**                            | Después de un salto de pared, el doble salto está disponible otra vez, así se pueden encadenar paredes y saltos                                                                                              | Ver regla de recarga arriba                                                     |
| **Adherirse a paredes de tela/esponja (Wall Cling)** | Solo en paredes `ClingWall`. Nova se **pega** a la pared sin caer, puede **trepar y bajar lento**, y puede saltar desde ella. Consume **energía de agarre** (se muestra en la UI). Al tocar suelo se recarga | Energía 3 s, trepar 2.5, bajar 3, botón: mantener Sprint/Agarrar hacia la pared |

**Superficies adherentes (`WallSurface`):** crea un componente `WallSurface` para las paredes de tela/esponja con estos campos configurables: `clingable` (bool), `staminaDrainMultiplier` (tela gasta más, esponja menos), `climbSpeedMultiplier`, `isBouncy` (la esponja puede dar un salto de pared más fuerte, opcional). Así puedo tener dos variantes visuales con el mismo script. Las paredes normales (`Ground`) **solo** permiten Wall Slide y Wall Jump, no adherencia.

**Interpretación de mis palabras (confírmala en tu primera respuesta):** "doble salto con pared" = salto de pared que recarga el doble salto. "Paredes esponjadas/de tela" = superficies donde Nova puede agarrarse y trepar.

### 5.4 Parámetros del Animator

| Parámetro      | Tipo    | Uso                           |
| -------------- | ------- | ----------------------------- |
| `Speed`        | float   | Velocidad horizontal absoluta |
| `YVelocity`    | float   | Subida/caída                  |
| `Grounded`     | bool    | En suelo                      |
| `Crouching`    | bool    | Agachada                      |
| `Sprinting`    | bool    | Sprint                        |
| `WallSliding`  | bool    | Deslizando por pared          |
| `WallClinging` | bool    | Agarrada a tela/esponja       |
| `Jump`         | trigger | Salto normal                  |
| `DoubleJump`   | trigger | Doble salto                   |
| `WallJump`     | trigger | Salto de pared                |
| `Hurt` / `Die` | trigger | Daño y muerte                 |

Si aún no tengo sprites, crea el Animator Controller con **estados vacíos y transiciones ya conectadas** y dime qué animación va en cada estado.

---

## 6. Enemigos

### 6.1 Perseguidor principal: **El Purgador** (y el Dron Centinela en los niveles 1-2)

- Persigue constantemente, **sin gravedad** (`Rigidbody2D` Kinematic, `CircleCollider2D` Trigger).
- Velocidad = `baseSpeed + alturaGanada * speedPerMeter`, con tope `maxSpeed`.
- **Rubber banding:** si Nova se aleja demasiado, el enemigo acelera; si Nova muere, reaparece unos 12 tiles detrás del checkpoint.
- **Fases** según la altura (parámetro `Phase` int en el Animator): 0 Sombra, 1 Agresiva, 2 Final. Cada fase: más tamaño, más velocidad y efectos (píxeles corruptos, ojo más intenso).
- **No usar `NavMeshAgent`** (es 3D). Usa script de persecución. Si propones pathfinding más avanzado, usa A\* Pathfinding Project o NavMeshPlus y pregúntame primero.
- Al tocar a Nova (si no es invencible) → `PlayerHealth.Die()`.
- Los valores (`baseSpeed`, `speedPerMeter`, `maxSpeed`, `phaseHeights`) deben ser públicos o venir de un ScriptableObject por nivel, porque cada nivel tendrá su propio ritmo.

### 6.2 Enemigos secundarios (a partir del nivel 2, pregúntame antes de hacerlos)

- **Dron patrulla:** va y viene entre 2 puntos, daño por contacto.
- **Torreta láser:** dispara cada X segundos con aviso visual de 0.5 s antes.

---

## 7. Obstáculos, plataformas y puzles

Cada elemento debe ser un **prefab** con su script y valores ajustables. Para cada uno, dame después los pasos de cómo armar el prefab.

| Elemento                    | Comportamiento                                                                                                                                                                                   | Componentes clave                                                       |
| --------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ----------------------------------------------------------------------- |
| **Pinchos**                 | Muerte al tocarlos                                                                                                                                                                               | `Collider2D` Trigger, layer `Hazard`, script `Hazard`                   |
| **Plasma / lava**           | Sube de forma constante (nivel 4); muerte al tocarlo                                                                                                                                             | Sprite grande + Trigger, script `RisingHazard`                          |
| **Láser**                   | Ciclo encendido/apagado con aviso                                                                                                                                                                | Corrutina + Trigger                                                     |
| **Plataforma móvil**        | Va entre 2 o más puntos, velocidad y pausa configurables. **El jugador debe viajar con ella sin deslizarse** (transferir la velocidad de la plataforma al jugador; explica el método que elijas) | `Rigidbody2D` Kinematic + script `MovingPlatform`, tag `MovingPlatform` |
| **Plataforma que se rompe** | Tiembla 0.5 s tras pisarla, desaparece y reaparece a los 3 s                                                                                                                                     | `CrumblingPlatform`                                                     |
| **Plataforma que parpadea** | Aparece/desaparece en ciclo, con aviso visual antes de desaparecer, y con _offset_ para desfasar varias                                                                                          | `BlinkingPlatform`                                                      |
| **Plataforma one-way**      | Se atraviesa desde abajo; botón agacharse + salto para bajar                                                                                                                                     | `PlatformEffector2D`                                                    |
| **Bloque empujable**        | Nova lo empuja caminando; masa alta, fricción media; sirve para llegar a lugares altos o presionar botones                                                                                       | `Rigidbody2D` Dynamic, layer `Pushable`                                 |
| **Cuerda**                  | Nova se agarra y se balancea; salta para soltarse conservando el impulso                                                                                                                         | Cadena de `Rigidbody2D` + `HingeJoint2D`, script `RopeGrab`             |
| **Interruptor / botón**     | Se activa al pisarlo (jugador o bloque) y abre una puerta o activa algo                                                                                                                          | Trigger + `UnityEvent`                                                  |
| **Puerta / ascensor**       | Se abre con llaves o interruptores y finaliza el nivel                                                                                                                                           | Script `LevelExit`                                                      |
| **Pared de tela/esponja**   | Ver sección 5.3                                                                                                                                                                                  | Layer `ClingWall` + `WallSurface`                                       |
| **Checkpoint**              | Terminal que se enciende y guarda la posición de reaparición                                                                                                                                     | Trigger + `Checkpoint`                                                  |

---

## 8. Items y progresión

| Item                           | Efecto                                                                             |
| ------------------------------ | ---------------------------------------------------------------------------------- |
| **Moneda**                     | +1 puntos. Se cuentan por nivel y en total                                         |
| **Gema**                       | 3 por nivel, escondidas. Desbloquean skins de Nova y niveles extra                 |
| **Boost de velocidad**         | +60 % de velocidad por 5 s                                                         |
| **Invencibilidad**             | 5 s, Nova brilla y no muere por enemigos ni pinchos (sí por caídas fuera del mapa) |
| **Imán de monedas** (opcional) | Atrae monedas cercanas                                                             |
| **Llaves-chip**                | Para el nivel 2 y puertas                                                          |

Todos los items son prefabs con Trigger, tag `Collectible`, y notifican al `GameManager`. Los power-ups se aplican con corrutinas en `PlayerPowerUps` (no destruir el objeto antes de que termine el efecto) y deben mostrar un indicador en la UI.

**Managers que necesito:** `GameManager` (estado del nivel, monedas, gemas, checkpoint, muerte, fin de nivel), `LevelTimer` (para el nivel 4), `SaveSystem` (monedas, gemas, skins desbloqueadas, nivel alcanzado), `AudioManager` (música y efectos) y `UIManager` (HUD: gemas, monedas, energía de agarre, power-ups activos, pausa).

---

## 9. Apariencia, paleta y cámara

**Paleta base:** fondo `#0B0B1E`, estructura `#1B1F4B`, plataformas `#3A2E8F`, energía y Nova `#00E5FF`, peligro y enemigo `#FF2E93`, items `#FFD23F`, power-ups y checkpoints `#7CFF6B`, brillos `#F5F5FF`.

**Regla:** el fondo siempre oscuro y desaturado; lo **seguro** en cian/verde, lo **peligroso** en magenta/rojo. Cada nivel cambia su paleta (ver tabla de la sección 2).

**Luces:** `Light 2D` puntuales de neón y _Bloom_ en un `Volume` de URP para dar la atmósfera tipo Nine Sols.

**Cámara:** Cinemachine siguiendo a Nova, zona muerta vertical pequeña, _lookahead_ hacia arriba al subir, `Confiner 2D` por nivel y sacudida de cámara leve al morir.

**Assets:** yo consigo o dibujo los sprites. Tú **no** inventes rutas de archivos de arte. Si necesitas un sprite, dime exactamente qué necesitas (nombre, tamaño, animaciones) y usa un cuadrado de color como _placeholder_ mientras tanto.

---

## 10. Cómo debes trabajar (reglas de comportamiento)

1. **Primero lee mi proyecto.** Revisa la versión de Unity, paquetes instalados (`Packages/manifest.json`), carpetas, scripts existentes y escenas. No asumas nada.
2. **Una función a la vez.** Trabaja por hitos (sección 12). No avances al siguiente hasta que yo confirme que el actual funciona.
3. **Si no entiendes algo o falta información, pregunta.** Máximo 3 preguntas por mensaje, claras y concretas.
4. **No sobrescribas mi trabajo.** Si un archivo ya existe, muéstrame los cambios o explícame qué vas a modificar antes de hacerlo.
5. **No crees archivos `.meta`, ni edites escenas ni prefabs a mano** (`.unity`, `.prefab`) a menos que yo lo pida expresamente. Esas cosas las armo yo en el editor siguiendo tus pasos. Si ves que algo se puede automatizar con un script de Editor (`Assets/_Project/Scripts/Editor/`), propónmelo.
6. **Código limpio:** un `MonoBehaviour` por archivo con el mismo nombre de la clase, `namespace NekoAscend` (puedes proponer otro), campos públicos o `[SerializeField]` con `[Header]` y `[Tooltip]`, comentarios en español simples, sin números mágicos (usa variables), sin `Find` ni `GetComponent` dentro de `Update`.
7. **Física:** movimiento del jugador en `FixedUpdate` (entrada en `Update`), nada de `transform.position +=` para el jugador. Los gizmos de sensores deben dibujarse (`OnDrawGizmosSelected`).
8. **Verifica antes de entregar:** repasa mentalmente que el código compile (usings, nombres, versión de API). Si tienes herramientas para compilar o ver la consola de Unity, úsalas. Si no, dímelo y pide que te pegue los errores de la consola.
9. **Explica los fallos comunes** de cada hito (por ejemplo: "si Nova se queda pegada a la pared, revisa la fricción del Physics Material").
10. **Idioma:** responde en español, simple y directo. Comentarios del código en español; nombres de clases y variables en inglés.

---

## 11. Formato obligatorio de cada respuesta de implementación

Cada vez que me entregues una función o hito, usa **exactamente** esta estructura:

1. **Qué vamos a hacer:** 2-3 líneas.
2. **Archivos creados o modificados:** lista con ruta completa (`Assets/_Project/Scripts/Player/PlayerMovement.cs`) y el **código completo** de cada uno.
3. **Cómo conectarlo en Unity (paso a paso):** numerado, con nombres exactos:
   - qué GameObject crear o abrir y cómo llamarlo,
   - qué componentes añadir y con qué valores,
   - qué asignar en cada campo del Inspector (arrastrar X a Y),
   - qué Layer, Tag y Sorting Layer poner,
   - qué configurar en el Animator o el Input Actions,
   - cómo guardarlo como Prefab.
4. **Cómo probarlo:** qué hacer en Play Mode y qué debería pasar (resultado esperado).
5. **Problemas típicos y soluciones.**
6. **Qué necesito de ti:** assets que me faltan, decisiones que debo tomar o información que debo darte. Si no necesitas nada, dilo.
7. **Siguiente paso sugerido.**

**Cuando algo requiere un asset que no tengo:** dame una lista con el nombre, tamaño en píxeles, número de frames y la descripción de cada animación. Mientras tanto, deja todo funcionando con _placeholders_.

---

## 12. Hitos de desarrollo (en este orden)

Cada hito tiene **criterio de "terminado"**. No pases al siguiente sin mi confirmación.

| Hito                         | Contenido                                                                                                     | Terminado cuando...                                                            |
| ---------------------------- | ------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------ |
| **1. Base del proyecto**     | Carpetas, layers, tags, Physics 2D, Pixel Perfect, Cinemachine, escena de pruebas `Sandbox` con suelo         | Veo la escena con la cámara y la cuadrícula pixel-perfect                      |
| **2. Movimiento base**       | Input Actions, correr, sprint, agacharse, salto variable, coyote, buffer, doble salto, `PlayerMovementConfig` | Puedo moverme y saltar con buena sensación y ajustar valores en el Inspector   |
| **3. Paredes**               | Wall slide, wall jump, recarga de doble salto, wall cling en `ClingWall`, barra de energía                    | Puedo subir una torre solo con saltos de pared y adherirme a una pared de tela |
| **4. Animator y feedback**   | Animator Controller, `PlayerAnimatorBridge`, partículas de polvo, sonidos de placeholder                      | Cada estado cambia de animación correctamente                                  |
| **5. Peligros y muerte**     | `PlayerHealth`, pinchos, plasma, checkpoints, reaparición rápida, `GameManager`                               | Muero, reaparezco en el checkpoint en < 1 s                                    |
| **6. Plataformas**           | Móvil (con transporte del jugador), rompible, parpadeante, one-way                                            | Todas funcionan sin que Nova se deslice o atraviese                            |
| **7. Puzles**                | Bloques empujables, interruptores, puertas, cuerdas                                                           | Puedo resolver un puzle de ejemplo                                             |
| **8. Enemigo perseguidor**   | `ChaserEnemy`, fases, velocidad por altura, rubber banding, Animator                                          | El enemigo me persigue y acelera al subir                                      |
| **9. Items y UI**            | Monedas, gemas, power-ups, HUD, pausa, `SaveSystem`                                                           | Recojo items, se ven en el HUD y se guardan                                    |
| **10. Nivel 1 completo**     | Tilemap, Rule Tiles, nivel 1 jugable de principio a fin                                                       | Lo termino en 2-3 minutos                                                      |
| **11. Niveles 2 al 5**       | Uno por uno, con su temática, objetivo y dificultad                                                           | Cada nivel es terminable y divertido                                           |
| **12. Menú, skins y pulido** | Menú principal, selección de nivel, skins por gemas, audio final, _build_                                     | El juego se exporta y se juega completo                                        |

---

## 13. Qué necesitas pedirme y qué te voy a dar

**Lo que debes pedirme cuando haga falta:**

- Qué versión de Unity tengo y qué paquetes ya están instalados (si no puedes leerlo tú).
- Capturas de pantalla o texto de errores de la consola.
- Confirmación de decisiones de diseño ambiguas (por ejemplo, si quiero el deslizamiento o los enemigos secundarios).
- Los sprites, sonidos o tilesets cuando llegue el hito que los necesita.

**Lo que yo hago:** armar escenas, prefabs y el Inspector siguiendo tus pasos, dibujar o conseguir el arte y probar el juego.

**Lo que tú haces:** todo el código, la explicación de la conexión y la guía de pruebas.

---

## 14. Primer mensaje que debes darme

Cuando termines de leer este documento, **no escribas código todavía**. Responde con:

1. Un resumen de lo que entendiste del juego en máximo 8 líneas.
2. Las **suposiciones** que hiciste (por ejemplo, la interpretación de "paredes esponjadas").
3. El resultado de revisar mi proyecto (versión de Unity, paquetes, estructura) o, si no puedes, qué necesitas que te pase.
4. Máximo 3 preguntas para empezar.
5. Confirmación de que arrancamos con el **Hito 1**.

### 15 ser lo mas agil posible porque esto se entrega a un profesor con una fecha muy ajustada de tiempo
