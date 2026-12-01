# GDD — PASILLO 14

## Resumen

Juego escolar 2.5D de sigilo, búsqueda y entrega. El Estudiante debe recoger nueve libros por etapa y dárselos a tres compañeros. La Profesora patrulla y persigue al jugador cuando lo ve o investiga una alerta. Se pierde si el tiempo llega a cero o si lo atrapan.

## Público y tono

Partidas cortas para público general. Suspenso accesible con personajes animales estilizados, colores escolares vivos, música original de persecución y controles de teclado.

## Bucle de juego

1. Leer el pasillo y decidir si correr, caminar o esconderse.
2. Entrar a los salones, recoger libros y buscar objetos arrojables.
3. Evitar el cono de visión y los obstáculos sólidos de La Profesora.
4. Repartir la cantidad indicada a cada compañero antes del reloj.
5. Avanzar por las cuatro ambientaciones y conservar la puntuación alta.

## Progresión

| Etapa | Ambiente | Tiempo | Cambio de desafío |
|---|---|---:|---|
| 1 | Día | 240 s | Presenta patrullaje, aulas y escondites. |
| 2 | Atardecer | 220 s | Menos tiempo y luz cálida. |
| 3 | Noche | 200 s | Fondo oscuro y luz fría. |
| 4 | Jefa final | 180 s | La Profesora se mueve más rápido; conserva la visión limitada y los muros bloquean su vista. |

Las cuatro etapas usan el mismo plano escolar en esta entrega; cambia el contexto visual, el reloj y la presión del enemigo.

## Controles y accesibilidad

WASD/flechas mueven en el plano de suelo. Shift corre y consume estamina. E entrega libros o usa el escondite si el jugador está junto a un casillero azul. Q arroja el objeto más reciente. El menú permite reasignar movimiento, carrera y entrega, y ajustar música y sonido.

## Personajes y objetos

- **El Estudiante:** recoge libros, administra estamina y puede ocultarse temporalmente.
- **La Profesora:** patrulla el pasillo, comprueba línea de visión sin atravesar paredes y busca alertas de ruido.
- **Ana, Luis y Sofía:** requieren 2, 3 y 4 libros respectivamente.
- **Arrojables:** pelota de papel arrugado y botella vacía lima o azul. El impacto aturde un máximo de cinco segundos.
- **Casilleros:** uno azul por aula; escondite de diez segundos con veinte segundos de recarga.

## Arte, audio y cámara

El mapa se construye con volúmenes de bajo poligonaje y colisionadores 2D. La cámara isométrica conserva legibles las rutas. La paleta escolar usa amarillos, verdes, maderas y uniformes vivos. Las pistas de menú, juego, persecución y derrota se sintetizan en código para evitar archivos de terceros; la persecución usa un pulso sincopado propio como referencia de tensión y energía.

## Fin de partida

Derrota por captura o fin del reloj. Victoria al completar la campaña; el récord se conserva localmente con PlayerPrefs. El menú de fin muestra puntaje y récord y permite reintentar o volver al menú.
