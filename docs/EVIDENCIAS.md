# Evidencias y revisión

Este archivo es una lista para la demostración del equipo. No se inventaron capturas, resultados de Play Mode ni un video que todavía no se han agregado.

## Verificaciones realizadas en esta edición

- Los scripts C# de la versión actual de GitHub se compilaron con el compilador Roslyn incluido en Unity 6000.6.9f1 y las referencias de Unity instaladas: **sin errores de compilación**.
- Se corrigió el error que aparece en la captura: `PlayerPrefs.HasKey` ya no se ejecuta al construir `Pasillo14CourseStructures`; se carga el récord desde `Pasillo14Game.Start`. La excepción de Unity y el `NullReferenceException` en `StartGame` eran una cadena del mismo fallo. Los scripts de la copia local actualizada compilaron sin errores después del arreglo.
- El intento de abrir Unity en modo batch no terminó en este entorno: el cliente de licencias/IPC no inicializó y Burst no pudo iniciar su servidor. No se cuenta como prueba de Play Mode; falta abrir la copia actual desde Unity Hub y recorrer los cuatro niveles.
- La captura también muestra un error de tipo de asset dentro del paquete integrado de URP/ProbeVolume. Se debe revisar de nuevo después de que termine la indexación/importación de Unity; la compilación C# no valida ese error del importador.
- Se revisó el flujo de colisiones de los arrojables, el límite de aturdimiento, la cola de alertas, el bloqueo de visión por colisionadores sólidos y la selección de puertas/rutas.
- El proyecto dibuja escenario y personajes mediante primitivas, con colliders 2D (cajas y círculos); no se encontraron sprites de juego con mallas de polígonos que puedan tener un contorno de importación defectuoso. Se debe inspeccionar visualmente el resultado en Play Mode en la resolución final.

## Capturas recomendadas para la entrega

| Caso | Qué capturar | Resultado esperado |
|---|---|---|
| Inicio | Menú, configuración de teclas y audio | Todos los botones y valores legibles. |
| Carrera | Barra al 100%, parcialmente gastada y agotada | Porcentaje y colores comunican la energía disponible. |
| Visión | Profesora frente al jugador y luego separada por muro | Persigue solo con línea de visión; el muro bloquea el cono. |
| Arrojables | Bola de papel y ambas botellas impactando | Conteo por tipo y aturdimiento no mayor de 5 s. |
| Escondite | Entrada, contador de salida y recarga | Se oculta máximo 10 s; espera 20 s para reusar. |
| Niveles | Día, atardecer, noche y final | Paleta y temporizador cambian; el plano sigue jugable. |
| Finales | Captura y campaña completada | Game Over, puntaje y récord se muestran correctamente. |
| Datos | Inventario, patrulla, entregas y cambio de nivel | Sirve como evidencia de las estructuras descritas en `ESTRUCTURAS_DE_DATOS.md`. |

## Enlaces pendientes del equipo

- Video corto de demostración: **pendiente de grabación y publicación**.
- Capturas de prueba en Unity: **pendientes de agregar**.
- GDD: este archivo documenta el diseño; si el curso solicita una plantilla institucional, reemplazar/adaptar el contenido a esa plantilla.
- El equipo debe verificar la clonación en un segundo equipo y completar la invitación del docente como colaborador usando la cuenta GitHub correcta.
