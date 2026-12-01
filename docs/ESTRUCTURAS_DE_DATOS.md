# Estructuras de datos integradas

Las operaciones de esta tabla se pueden seguir en Play Mode o leyendo los métodos enlazados. `Pasillo14CourseStructures` coordina las estructuras que no pertenecen al motor de Unity.

| Estructura | Uso jugable | Operaciones demostrables | Código responsable |
|---|---|---|---|
| Matriz `int[,]` | Plano de seis aulas; cada celda habilita el montaje de un aula. | Lectura por fila/columna al generar el mapa. | `Pasillo14CourseStructures.ClassroomLayout`; `Pasillo14Game.CreateClassroomInteriors` |
| Lista simplemente enlazada | Historial reciente de eventos (libro recogido, objeto lanzado, escondite), limitado a 24 nodos. | Agregar al final, recorrer por enlaces, eliminar la cabeza al exceder capacidad. | `Pasillo14SinglyLinkedLog.AddLast`; `Pasillo14CourseStructures.Record` |
| Lista doblemente enlazada | Campaña con Día → Atardecer → Noche → Jefa final. | Avanzar con `Next`, recorrer niveles en orden. | `Pasillo14CourseStructures.campaign` y `AdvanceLevel` |
| Lista circular | Ruta de patrulla de La Profesora, que repite sus puntos sin reiniciar la colección. | Añadir nodos y recorrer circularmente con `Next`. | `Pasillo14CircularList<T>`; `Pasillo14Game.GetRandomHallwayPatrolPoint` |
| `List<T>` | Registro de compañeros NPC y sus entregas. | Agregar cada estudiante, recorrer para entregar y mostrar progreso. | `Pasillo14Game.students`, `CreateStudent`, `DeliverToNearbyStudent` |
| `Stack<T>` | Mochila de objetos arrojables. | Push al recoger, Pop al lanzar: se usa el último objeto guardado. | `Pasillo14CourseStructures.AddThrowable` y `TryUseThrowable` |
| `Queue<T>` | Alertas de ruido que La Profesora investiga tras un lanzamiento cercano (radio 7.5 unidades). | Enqueue al lanzar, Dequeue al consumir una alerta; máximo ocho pendientes. | `AlertTeacher`, `TryGetAlert`; `Pasillo14Game.TryThrowThrowable`; `Pasillo14Enemy.Update` |
| `Dictionary<K,V>` | Conteo separado por tipo de objeto arrojable. | Insertar/incrementar al recoger, decrementar al lanzar, consultar por tipo en el HUD. | `Pasillo14CourseStructures.inventory`, `Count` |
| Grafo con listas de adyacencia | Conexiones del pasillo central con seis salones. BFS valida ruta y puerta hacia el aula objetivo. | Agregar vecinos, visitar con cola y reconstruir ruta con predecesores. | `schoolGraph`, `FindSchoolRoute`; `Pasillo14Game.GetPursuitWaypoint` |
| Árbol binario de búsqueda | Récord de puntuación guardado entre partidas. | Insertar al completar campaña, buscar un valor y consultar máximo. | `Pasillo14ScoreTree.Insert`, `Contains`, `Maximum`; `SaveScore` |

## Recorrido de demostración sugerido

1. Ejecuta el juego y recoge un objeto de cada color; comprueba que el HUD cambia el conteo por tipo. Lanza dos objetos para observar el orden LIFO y la reacción de persecución por ruido.
2. Cruza entre aulas y mira a La Profesora recorrer los tres puntos del pasillo y usar la puerta del salón al perseguir.
3. Entra a un aula, usa `E` junto al casillero azul y espera el límite de diez segundos; vuelve a intentarlo antes de veinte segundos para mostrar la recarga.
4. Entrega libros a los tres NPC y recorre las cuatro etapas. Completar la campaña guarda la puntuación máxima.
5. Consulta el historial Git para relacionar las aportaciones confirmadas con los autores que aparecen en [EQUIPO.md](EQUIPO.md).

El grafo es un modelo pequeño de conectividad del mapa; los colisionadores y la selección de puertas siguen haciendo cumplir el movimiento físico del nivel.
