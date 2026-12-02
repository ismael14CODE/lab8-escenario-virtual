# Guion del video: Campus GeoRA

Duración sugerida: 3 a 4 minutos. Grábalo con la **Barra de juegos de Windows**: abre Unity y pulsa **Win + Alt + R** para empezar y para terminar la grabación. El video se guarda en `Videos\Capturas`.

Antes de grabar:
- Abre el proyecto en Unity Hub y luego la escena `Assets/Lab8/Scenes/Lab8_EscenarioVirtual`.
- En la vista Game, elige **Play Maximized** para que se vea grande.
- Cierra las otras ventanas y silencia las notificaciones.

## 1. Presentación (0:00 a 0:20)

**En pantalla:** el README del repositorio en GitHub.

**Qué decir:** "Hola, soy Ismael. Mi proyecto se llama Campus GeoRA. Es un escenario virtual en Unity que simula una aplicación de realidad aumentada geoespacial, donde el contenido aparece según la ubicación del usuario."

## 2. El problema (0:20 a 0:40)

**Qué decir:** "Probar una app de RA por GPS es lento: hay que salir con el celular y caminar en cada prueba. Por eso hice un campus virtual para probar toda la lógica de ubicación desde la PC."

## 3. El escenario en el Editor (0:40 a 1:10)

**En pantalla:** la vista Scene. Muestra la jerarquía `Campus GeoRA` y el menú **Lab 8 → Crear escenario virtual**.

**Qué decir:** "El escenario se genera con código desde este menú. Tiene una plaza, una fuente con un globo de satélites GPS, cuatro edificios, un mirador y seis puntos de interés con coordenadas reales."

## 4. Demostración en Play (1:10 a 2:40)

**En pantalla:** presiona Play y camina.

1. Señala el panel **GPS simulado**: "Aquí se ven mi latitud y longitud. Cambian mientras camino y tiemblan un poco, como un GPS real."
2. Camina hacia la **Fuente GPS** siguiendo el texto de "Destino": "El radar y la brújula me indican hacia dónde está cada punto y a cuántos metros."
3. Al entrar al círculo, muestra la tarjeta y pulsa **E**: "Al estar a menos de 8 metros, calculado con la fórmula de Haversine, aparece la información y puedo registrar el punto."
4. Pulsa **N**: "También tiene ciclo de día y noche: de noche se encienden los faroles."
5. Visita uno o dos puntos más y muestra el contador **Puntos**.

## 5. Cómo funciona por dentro (2:40 a 3:20)

**En pantalla:** el script `GeoLocationSimulator.cs` en el editor de código.

**Qué decir:** "Este script convierte la posición en metros a latitud y longitud. Luego cada punto calcula la distancia con Haversine y el rumbo, y la interfaz lo muestra. Resolví problemas como los materiales rosados en URP y el nuevo Input System de Unity 6."

## 6. Cierre (3:20 a 3:40)

**En pantalla:** el repositorio en GitHub.

**Qué decir:** "Todo el proyecto está en GitHub con una guía paso a paso. Como mejora, se puede llevar al celular con ARCore para usar el GPS real. Gracias."

## Después de grabar

1. Sube el video a YouTube (como **No listado**) o a Google Drive con permiso de lectura.
2. Copia el enlace y pégalo en la tabla "Producto entregado" del informe.
