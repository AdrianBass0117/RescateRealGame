# Rescate Real — contexto y guía para continuar

## Para la IA que retome el proyecto

El usuario es principiante en Unity y quiere construir **Rescate Real** paso a paso, con instrucciones sencillas en español. No asumas que conoce términos del editor: indica rutas de menú, qué objeto seleccionar en Hierarchy y qué campo tocar. Da un bloque pequeño de tareas por turno y espera confirmación/capturas antes de encadenar cambios grandes. El usuario está trabajando en Unity en su propia computadora; no hay copia local del proyecto en esta sesión. El repositorio es https://github.com/AdrianBass0117/RescateReal.

El juego debe ajustarse al PDF de actividad/rúbrica que compartió. Concepto: plataformas lateral 2.5D de fantasía, un caballero rescata a la familia real. La rúbrica valora el bucle de juego (40%), interacciones/mecánicas combinadas (35%) y estabilidad/cierre (25%). Se requieren menú, objetivos claros, victoria, Game Over y reinicio fiable. La actividad también pide un ejecutable Windows, informe de práctica PDF con coevaluación, gameplay de unos 3 minutos y presentación. La guía inicial del diseño propone correr, salto/doble salto, ataque, enemigos, obstáculos, pociones, salud, checkpoints, plataformas móviles/trampas, HUD y jefe. Distinguir lo ya implementado de lo pendiente; no afirmar que el nivel está listo para entregar hasta probar la versión final.

## Estado conocido del proyecto

- Repositorio: `AdrianBass0117/RescateRealGame`, rama `main`.
- `ProjectSettings/ProjectVersion.txt` reportó Unity `6000.5.0f1` en una inspección anterior. En capturas posteriores la interfaz mostró una indicación de Unity 6.2; confirmar la versión real en **Help > About Unity** antes de dar instrucciones dependientes de versión.
- El proyecto usa **Input System Package (New)**; no cambiar a Both salvo que exista una necesidad concreta.
- Proyecto inicialmente en 3D URP con escena `Nivel1`; las escenas estaban inicialmente desordenadas y se movió `Nivel1` bajo `Assets/Scenes`. Confirmar en Project que las escenas estén ahí.
- En Build Profiles se agregaron `MenuPrincipal`, `SeleccionNivel`, `Nivel1`, `Nivel2`; el usuario confirmó que el flujo de menú y carga de escenas funcionaba. Verificar orden y escenas marcadas al preparar la build final.
- El usuario creó y probó un ejecutable Windows antes de añadir todo el flujo actual de menú, niveles, plataformas y fondo. Hace falta reconstruir y volver a probar una build final.

## Mecánicas/scripts que se han implementado o descrito

Confirmados por el usuario como funcionales en pruebas:

- `PlayerMovement`: movimiento horizontal con A/D o flechas; Space para salto y doble salto. Usa `Rigidbody.linearVelocity` (API de Unity 6). Gira un objeto visual para mirar a izquierda/derecha; referencia `Visual` asignada a `KnightVisual`.
- `PlayerAttack`: F ataca dentro de un radio; el enemigo pierde salud.
- `EnemyHealth`: salud del enemigo; al llegar a cero se destruye.
- `EnemyContactDamage`: el contacto con enemigo daña al caballero.
- `PlayerHealth`: máximo 3, HUD visible, Game Over al llegar a cero, controles desactivados, R reinicia. Se añadió curación mediante `Heal(int)` y el usuario confirmó que una poción cura 1 sin pasar de 3.
- `ScoreManager` y `Collectible`: recoger esfera incrementa puntos; probado inicialmente.
- `LevelGoal`: zona de salida muestra victoria, R reinicia; se amplió a un array `enemiesToDefeat`, y el usuario confirmó que requiere derrotar a los tres enemigos antes de ganar.
- `FallZone`: al caer daña al jugador con daño suficiente para activar Game Over; usuario confirmó funcionamiento.
- `HealingPotion`: trigger recoge y destruye la poción.
- `MainMenu`: navegación de escenas. Flujo probado: `MenuPrincipal` → botón JUGAR abre `SeleccionNivel`; Nivel 1, Nivel 2 y Volver funcionan.
- `CameraFollow`: cámara sigue al caballero en X e Y con suavizado; el usuario confirmó que ahora sigue al jugador durante los saltos.
- **PauseMenu aún no está creado/probado.** Última instrucción: crear `PauseMenu.cs`, añadir panel `PausePanel` en Canvas en cada nivel y botones Continuar, Reiniciar nivel y Menú principal, teclado Escape. Próxima tarea inmediata es guiar/depurar esta implementación y probar ambos niveles.

No asumir que los archivos del usuario contienen exactamente la última versión de los códigos compartidos. Si hay errores de compilación, pedir el mensaje de Console y el script completo relevante; evitar reemplazos amplios sin revisar el código real.

## Escenas y objetos

- Escenas de menú: `MenuPrincipal`, `SeleccionNivel`.
- Escenas jugables: `Nivel1` (bosque) y `Nivel2` (montaña, duplicada como base). El acceso a las escenas fue probado desde menú.
- En `Nivel1` se construyó un camino de varias plataformas, tres goblins/enemigos, salida, zona de caída, pociones, HUD y cámara.
- Los objetos de gameplay deben mantener sus componentes/colliders en el objeto padre. Las islas/modelos son hijos visuales; en varios padres se desactivó solamente `Mesh Renderer` de la forma provisional, conservando el collider.
- Organización visual recomendada: crear Empty GameObjects como grupos por función si ayuda (Plataformas, Obstáculos, Decoración), pero no resetear Transform de objetos agrupados. No mover hijos individualmente si el padre ya tiene collider/scripts.
- `Caballero` mantiene Rigidbody, PlayerMovement, PlayerAttack y PlayerHealth. Jerarquía visual: `Caballero > KnightVisual > Low Poly Knight`.
- `KnightVisual` se llegó a dejar en posición/rotación cero y escala uno para que el modelo hijo mantuviera su tamaño/orientación. El Animator del FBX debe quedar **desactivado**: las animaciones de raíz cambiaban orientación/tamaño del modelo. No reactivar sin una estrategia segura para transformar el rig.
- El modelo Goblin (`Monstrinho1`) se importó y se agregó como visual del objeto de enemigo. El combate se probó tras reemplazar la cápsula por el modelo.
- Se importó un pack de islas low-poly de itch.io y se colocó como hijos visuales de los objetos de plataforma. Texturas se asignaron manualmente. El resultado se ve algo oscuro en previsualización; se decidió no perder más tiempo ajustando iluminación.
- Imagen de bosque importada bajo `Assets/Images/Backgrounds/...`; se puso en material URP/Unlit sobre un Quad. Usuario cambió rotación Y a 0, escala X a 18 y Z a 30 por sombras/interferencias; el Quad se hizo hijo de Main Camera para que el fondo acompañe la cámara. Confirmar apariencia al editar escenas; no reemplazar ajustes sin necesidad.
- La poción es una esfera; se configuró material verde/emisión, pero no se ha confirmado claramente Bloom ni halo.

## Assets y créditos

Mantener los archivos de licencia/créditos de cada descarga y añadir pantalla o sección de créditos antes de entregar.

- Caballero Sketchfab “Low Poly Knight (Rigged)” de Yanez Designs, licencia CC BY 4.0: https://sketchfab.com/3d-models/low-poly-knight-rigged-6d15613997ae4fe29ec3f4beb976b773 y https://creativecommons.org/licenses/by/4.0/. Crédito propuesto: “Low Poly Knight (Rigged)” por Yanez Designs, CC BY 4.0. El modelo tiene clips Idle/Run/Attack, pero se dejaron sin usar por los problemas del root motion.
- Goblin Sketchfab por Factory3d2d, página: https://sketchfab.com/3d-models/goblin-8c2086dc392a4e9b889ad0c2544a3119. Se dijo que la página ofrecía CC Attribution; verificar y copiar la atribución exacta que indique el autor antes de publicar.
- Pack “Magic Land” de Imzaiko, https://imzaiko.itch.io/magic-land. La página indica uso gratis con crédito; confirmar y copiar el texto exacto de crédito/condiciones de la página en el momento de entregar.
- Fondo importado de un pack llamado `FondosNature`; hay una carpeta `License` visible en Unity. Leerla y registrar autor/licencia/origen exactos antes de distribuir.
- Cualquier otro paquete de plataformas/obstáculos: conservar carpeta License/README y confirmar términos.

## Pendiente, en orden recomendado

1. Implementar y probar el menú de pausa en Nivel1 y Nivel2. Debe permitir Continuar, Reiniciar nivel y Menú principal; Escape abre/cierra. Restaurar siempre `Time.timeScale = 1` al recargar o cargar otra escena. No permitir abrir pausa superpuesta a Victory/Game Over cuando el nivel ya está pausado.
2. Probar completo cada nivel: saltos/colisiones, enemigos requeridos, daño, poción, caída, victoria, Game Over, reinicios y pausa/menú.
3. Decidir y conectar progresión de victoria: Nivel1 debería ofrecer “Siguiente nivel” hacia Nivel2 o “Menú”; completar Nivel2 debería mostrar felicitación final y volver al menú. Hoy LevelGoal solo ofrece victoria y R para repetir; esta progresión aún falta.
4. Añadir música y sonidos básicos (menú, salto/ataque/daño/colección/victoria si queda tiempo), con licencia y volumen razonable. Que la música no se duplique al cambiar escenas; elegir una gestión sencilla.
5. Mejorar HUD/legibilidad y revisar que el fondo no tape o distraiga del gameplay. Añadir checkpoints/obstáculos solo si el plazo lo permite.
6. Completar créditos de assets y guardar el documento de diseño actualizado.
7. Crear build Windows final desde Build Profiles con menú como escena índice 0 y todas las escenas requeridas marcadas; probar en una carpeta limpia el EXE y su `_Data`.
8. Preparar informe de práctica PDF, coevaluación, grabación de gameplay continua de aproximadamente 3 minutos y presentación.

## Forma de trabajo / precauciones

- El usuario aprende mejor con instrucciones secuenciales muy concretas en español y confirma cada paso con “listo” o captura.
- La subida de imágenes en Edge ha fallado a veces; no dependas de capturas si el usuario puede describir el resultado o pegar errores.
- Diferenciar claramente objeto padre de objeto hijo, escena de archivo asset y componente de objeto.
- Antes de pedir cambios en Unity, indicar detener Play y guardar si procede.
- Hacer cambios incrementales y probar después de cada sistema; mantener copias/escenas funcionando.
- No afirmar que una causa está confirmada solo por una captura parcial. En caso de incertidumbre, pide el texto completo de Console o del Inspector antes de tocar materiales/curvas.
- Mantener al usuario informado de si una recomendación es requerida por la rúbrica o es una mejora opcional.