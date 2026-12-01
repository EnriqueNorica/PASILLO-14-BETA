# Abrir la versión actual en Unity

La captura de la entrega anterior correspondía a una carpeta local anterior a la rama `main`; esa carpeta no contenía `Pasillo14CourseStructures.cs`, `Pasillo14Locker.cs` ni la progresión entre niveles. GitHub no actualiza automáticamente archivos que Unity ya tiene abiertos.

## Instalar la versión publicada

1. Cierra la instancia de Unity que tenga abierta la carpeta vieja.
2. En GitHub descarga la rama `main` (Code → Download ZIP), o clona `https://github.com/EnriqueNorica/PASILLO-14-BETA.git` en una carpeta nueva.
3. En Unity Hub usa **Add → Add project from disk** y selecciona la carpeta nueva, que debe contener `Assets`, `Packages` y `ProjectSettings`.
4. Ábrela con Unity **6000.6.9f1**. Espera a que termine la importación y a que la consola deje de compilar.
5. Abre `Assets/Scenes/SampleScene.unity`, pulsa Play y selecciona **Iniciar juego**.

## Cómo confirmar que sí es esta versión

- El menú indica que la campaña contiene día, atardecer, noche y jefa final.
- El HUD muestra `Nivel 1/4: Día` y conteos de papel, botella lima y botella azul.
- La primera entrega completa no muestra el final: cambia al atardecer. Luego aparecen noche y jefa final; solo al final verás `¡CAMPAÑA COMPLETA!` y puntaje récord.
- En las seis aulas hay un casillero azul utilizable con `E`; dura como máximo diez segundos y recarga durante veinte.
- `Assets/Scripts/Pasillo14CourseStructures.cs` contiene los perfiles de las cuatro etapas y las estructuras de datos enlazadas al juego.

No copies scripts sueltos sobre la carpeta antigua. Si necesitas conservar configuraciones locales, compara primero sus cambios y migra solo aquello que quieras guardar.
