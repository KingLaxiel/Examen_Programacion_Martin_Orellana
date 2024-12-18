							🕹️ Examen Programación 

Este es mi examen para la materia de Programación. Este es un juego de exploración donde el jugador debe recolectar notas, evitar enemigos y resolver ciertos acertijos para ganar. El objetivo principal es sobrevivir, recolectar todas las notas y encontrar la salida.

							🔧 Características Principales

Inventario Dinámico: El jugador puede recoger notas que se añaden automáticamente al inventario.

Sistema de Salud: La salud del jugador se muestra con una barra de vida animada que cambia de color según la cantidad de vida restante.

Enemigos Inteligentes: Los enemigos patrullan usando NavMesh y persiguen al jugador cuando lo detectan.

Zona de Peligro: Si el jugador entra en ciertas zonas peligrosas, su salud disminuye con el tiempo.

Sistema de Luz: El jugador puede encender y apagar una linterna para iluminar su camino.

Sistema de Victoria: Una vez que el jugador recoge todas las notas, puede acceder a una salida y ganar el juego.

Animaciones: La ventilación se abre y se cierra según la interacción del jugador.

							🌐 Escenas del Juego

Menu Principal: Donde el jugador puede comenzar el juego o regresar al menú principal desde otras escenas.

Nivel 1: La primera y principal escena donde el jugador explora, recoge notas y evita enemigos.

Menu Restart: Se muestra cuando el jugador pierde o muere.

You Win: La pantalla de victoria se muestra cuando el jugador completa con éxito todos los objetivos.

							💻 Estructura de Archivos Importantes

1. GameManager

Este script controla el estado general del juego, la salud del jugador y el evento de "Game Over". Usa un patrón Singleton para asegurar que haya una sola instancia del GameManager en la escena.

2. Inventory_Ui

Controla el inventario del jugador. Cada vez que se recoge una nota, se crea un nuevo elemento de inventario con un nombre y un ícono visible en la interfaz de usuario.

3. Item

Clase que define un objeto de inventario. Cada ítem tiene un nombre, una descripción y un ícono.

4. HealthBarController

Gestiona la barra de salud del jugador, mostrando visualmente la salud con animaciones y cambios de color.

5. DangerZone_Controler

Si el jugador entra en una "zona de peligro", este script reduce su salud continuamente.

6. Enemy

Controla el comportamiento del enemigo. El enemigo patrulla usando NavMesh, detecta al jugador con un raycast y lo persigue.

7. Note_Controler

Controla la recogida de notas. Cada vez que el jugador interactúa con una nota, ésta se añade al inventario.

8. WinController

Detecta si el jugador ha recolectado todas las notas y le permite acceder a la salida para ganar el juego.

9. Light_Controller

Permite al jugador encender y apagar su linterna pulsando la tecla L.

10. Ventilation_Controler

Permite al jugador abrir la ventilación si ha recolectado todas las notas.

11. RandomLightController

Este script hace que las luces de la escena se enciendan y apaguen aleatoriamente para crear una sensación de tensión y suspenso.

							📊 Diagramas de Flujo de Lógica

1. Flujo de Recolección de Notas

El jugador recoge una nota (colisión con un objeto con tag "Note").

La nota se añade al inventario.

El controlador de notas verifica si se han recogido todas las notas.

Si todas las notas se recogen, se desbloquea la ventilación y se permite la victoria.

2. Flujo de Persecución del Enemigo

El enemigo patrulla usando NavMesh.

Cuando detecta al jugador con un raycast, comienza a perseguirlo.

Si el enemigo alcanza al jugador, el jugador pierde (se carga la escena de "Menu Restart").

3. Flujo de Zona de Peligro

El jugador entra en una zona de peligro.

La salud del jugador comienza a disminuir con el tiempo.

Si la salud del jugador llega a 0, se muestra la pantalla de Game Over.

							🚀 Cómo Jugar

Movimiento: Usa WASD para moverte por la escena.

Recoger Notas: Acércate a las notas y se recogerán automáticamente.

Encender/Apagar Linterna: Pulsa L para encender o apagar la linterna.

Abrir Inventario: Pulsa E para abrir el inventario y ver las notas que has recogido.

                                                📊 Controles

Moverse: WASD

Encender/Apagar Linterna: L

Abrir/Cerrar Inventario: E
