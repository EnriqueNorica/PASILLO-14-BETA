# PASILLO 14 — videojuego escolar 2.5D

Juego de sigilo y entregas hecho en Unity. El Estudiante busca libros en las aulas y los entrega a tres compañeros mientras evita a La Profesora. La escena combina movimiento y colisiones 2D con modelos volumétricos sencillos y cámara isométrica.

## Requisitos

- Unity **6000.6.9f1**.
- Paquetes incluidos por Unity: Universal Render Pipeline e Input System (revisar `Packages/manifest.json`).
- Windows recomendado para probar la escena como se configuró en el equipo del proyecto.

## Abrir y ejecutar

1. Clona `https://github.com/EnriqueNorica/PASILLO-14-BETA.git`.
2. Agrega la carpeta a Unity Hub y ábrela con Unity 6000.6.9f1.
3. Abre `Assets/Scenes/SampleScene.unity` y pulsa **Play**.
4. En el menú elige **Iniciar juego**. La escuela se genera al comenzar la partida.

Si ya tenías una carpeta antigua, no la abras pensando que se actualiza al cambiar GitHub. Cierra Unity, clona `main` en una carpeta nueva y agrega esa carpeta en Unity Hub. Sigue la guía [Abrir la versión actual en Unity](docs/ABRIR_VERSION_ACTUAL.md). El menú debe indicar la campaña de cuatro niveles; al completar las entregas de una jornada aparece una transición al siguiente ambiente.

Si Unity vuelve a importar paquetes, espera a que termine antes de abrir la escena. Si aparece un error de compilación, revisa que el editor sea 6000.6.9f1 y que la restauración de paquetes haya terminado. No se necesita descargar música ni modelos externos.

## Controles

| Acción | Control inicial | Configurable |
|---|---|---|
| Moverse | WASD o flechas | Sí |
| Correr | Shift izquierdo | Sí; consume estamina |
| Entregar libros | E o botón **Entregar tarea** | Sí para teclado |
| Esconderse/salir del casillero azul | E al estar junto al casillero | Usa la misma tecla de interacción |
| Lanzar el último objeto recogido | Q | En esta versión, Q es fijo |
| Pausar/volver al menú | Esc o botón en pantalla | — |

## Mecánicas y niveles

- Cada etapa requiere recoger nueve libros y entregar 2 a Ana, 3 a Luis y 4 a Sofía. Se muestran reloj, puntaje y estamina.
- La campaña tiene cuatro etapas: día, atardecer, noche y jefa final. Conservan el plano escolar para que la dificultad sea comparable; cambian iluminación, color, tiempo disponible y velocidad de La Profesora.
- La Profesora patrulla los pasillos, entra en aulas y solo detecta dentro de un cono de 4.8 unidades sin atravesar colisionadores sólidos. Su velocidad normal es 3.05 unidades/s; el nivel final sube a 3.55, aún por debajo de la carrera del estudiante (4.8).
- Hay bolas de papel arrugado y botellas vacías lima y azul. Se recogen y se lanzan hacia donde mira el jugador. Un impacto aturde a La Profesora hasta cinco segundos; los impactos repetidos no amplían ese límite.
- Hay un casillero azul de escondite por aula. Se puede usar hasta diez segundos y tiene veinte segundos de recarga.
- Las animaciones procedurales cubren idle, caminar, correr, recoger, aturdimiento y la reacción al ser atrapado. Las puertas escolares abren desde una bisagra y vuelven a cerrar al pasar.
- El menú, juego, persecución y Game Over usan pistas originales sintetizadas durante la ejecución. La persecución tiene ritmo sincopado y percusión creada por código; usa el tema citado como referencia de energía, sin copiar su melodía ni sus grabaciones. [The WereCleaner Soundtrack](https://store.steampowered.com/app/3461070/The_WereCleaner_Soundtrack/).

## Estructuras de datos del curso

Las estructuras no son ejemplos aislados: participan en el nivel, inventario, patrullaje, rutas o puntuación. La tabla explica su mecánica y la ruta de código para demostrarlas: [docs/ESTRUCTURAS_DE_DATOS.md](docs/ESTRUCTURAS_DE_DATOS.md).

## Equipo, historial y evidencias

- El historial de GitHub conserva commits, ramas y cambios del proyecto; consulta la pestaña **Commits** del repositorio.
- Los autores visibles del historial y las aportaciones identificables están documentados en [docs/EQUIPO.md](docs/EQUIPO.md). La lista completa del equipo debe confirmarse con el grupo antes de la entrega.
- [GDD del juego](docs/GDD.md) y [plan de evidencias y pruebas](docs/EVIDENCIAS.md). El video de demostración y la evidencia capturada en Unity quedan pendientes de agregarse cuando el equipo los produzca; no se presentan como ya realizados.

## Organización

- `Assets/Scripts/`: generación de escuela, personajes, físicas, enemigos, inventario, menús y música procedural.
- `Assets/Scenes/SampleScene.unity`: escena para abrir y ejecutar.
- `Packages/manifest.json`: dependencias del proyecto.
- `docs/`: GDD, mapa de estructuras, equipo e instrucciones para preparar evidencias.

La escuela se construye durante la ejecución; `Library/` y `Temp/` son cachés locales y no forman parte del repositorio.
