# Campus GeoRA: escenario virtual en Unity 3D

**Laboratorio 8 · Patrones de Diseño de Realidad Virtual · Tema: Realidad Aumentada basada en localización**

Procedimiento pedido por la guía: *"Crea un nuevo proyecto en Unity 3D y diseña un escenario básico virtual."*

Este proyecto es un **campus virtual** que funciona como una maqueta de prueba de una app de RA por ubicación:
caminas en primera persona, un **GPS simulado** muestra tu latitud y longitud reales mientras te mueves,
y al acercarte a cada **punto de interés geolocalizado** aparece su información (como pasaría en el celular).
La misión es visitar y registrar los 6 puntos del campus.

---

## ¿Qué hay en el escenario?

| Elemento | Detalle |
|---|---|
| Plaza central | Piso de piedra, bancas y 8 faroles alrededor |
| Fuente con **globo GPS** | Holograma que gira, con 3 satélites en órbita (representa cómo funciona el GPS) |
| 4 edificios | Biblioteca, Laboratorio de RA, Cafetería y Auditorio, cada uno con su color, ventanas y puerta |
| Mirador | Colina con escalones y pérgola; desde arriba se ve todo el campus |
| Vegetación | 75 árboles con posición aleatoria pero repetible (semilla fija), algunos con flores |
| Puntos de interés (POI) | 6 marcadores tipo "pin" de mapa que flotan, giran y brillan, con un círculo que marca su radio |
| Interfaz (HUD) | Coordenadas GPS, precisión, rumbo, brújula, radar, distancia al destino, tarjeta de información, progreso y tiempo |
| Ciclo día/noche | El sol se mueve; de noche se encienden los faroles |

### Controles

| Tecla | Acción |
|---|---|
| Clic | Capturar el ratón (Esc para soltarlo) |
| W A S D / flechas | Caminar |
| Shift | Correr |
| Espacio | Saltar |
| **E** | Registrar el punto de interés donde estás |
| Tab | Cambiar el destino del navegador |
| N | Cambiar entre día y noche |
| G | Activar o quitar el error del GPS |
| R | Reiniciar el recorrido |
| H | Mostrar u ocultar la ayuda |

---

## Paso a paso

### Lo que necesitas

1. **Unity Hub** y **Unity 6 (6000.0 LTS)**. También funciona con Unity 2022.3 LTS.
2. **GitHub Desktop** (es lo más fácil) o Git.
3. Tu cuenta de GitHub.

### Paso 1. Clonar este repositorio

1. Abre GitHub Desktop → **File → Clone repository**.
2. Elige este repositorio y una carpeta, por ejemplo `Documentos/Unity/lab8-escenario-virtual`.
3. Clic en **Clone**.

### Paso 2. Crear el proyecto de Unity

1. Abre **Unity Hub → New project**.
2. Elige la plantilla **Universal 3D** (o **3D (Built-In Render Pipeline)**; las dos sirven).
3. Nombre: `Lab8_Temporal`. Ubicación: cualquier carpeta **distinta** a la del repositorio.
4. Clic en **Create project** y espera a que abra. Luego **cierra Unity**.

### Paso 3. Juntar el proyecto con el repositorio

1. Abre la carpeta `Lab8_Temporal` que creó Unity.
2. Copia las carpetas **`Assets`**, **`Packages`** y **`ProjectSettings`**.
3. Pégalas dentro de la carpeta del repositorio clonado. Si pregunta, elige **combinar/reemplazar**
   (la carpeta `Assets/Lab8` del repositorio se mantiene).
4. En Unity Hub: **Add → Add project from disk** y elige la carpeta del repositorio.
5. Abre el proyecto desde Unity Hub. Ya puedes borrar `Lab8_Temporal`.

> ¿Por qué así? Unity Hub necesita una carpeta vacía para crear un proyecto nuevo, y el repositorio ya tiene archivos.
> Juntándolos, el proyecto queda dentro del repositorio y todo se sube a GitHub.

### Paso 4. Crear el escenario

1. En la barra de arriba de Unity aparece el menú **Lab 8**.
2. Clic en **Lab 8 → Crear escenario virtual**.
3. Aparece el mensaje "¡Escenario creado!". La escena se guarda en `Assets/Lab8/Scenes/Lab8_EscenarioVirtual.unity`
   y los materiales en `Assets/Lab8/Materials`.
4. En la ventana **Hierarchy** verás `Campus GeoRA` con todo dentro: `Entorno`, `Decoracion`, `PuntosDeInteres`, `Jugador` y `Sistemas`.

### Paso 5. Probarlo

1. Presiona **Play (▶)**.
2. Haz clic dentro de la vista **Game** y camina con WASD.
3. Sigue el texto de "Destino" o el radar, entra en el círculo de cada punto y pulsa **E**.
4. Al registrar los 6 puntos aparece **"¡RECORRIDO COMPLETADO!"** con tu tiempo.

### Paso 6. Personalizarlo (sube nota en creatividad)

* **Tus coordenadas reales:** selecciona `Campus GeoRA` y cambia `Origin Latitude` y `Origin Longitude`
  por las de tu universidad (las sacas de Google Maps con clic derecho). Luego vuelve a usar **Lab 8 → Crear escenario virtual**.
* **Textos de los puntos:** en `PuntosDeInteres`, selecciona un `POI_...` y cambia nombre, descripción, color o radio en el Inspector.
* **Duración del día:** en `Sistemas → Day Night Cycle`, cambia `Day Length Minutes` (0 = el tiempo no avanza) u `Hour`.
* **Agregar un punto nuevo:** duplica un `POI_...` (Ctrl+D), muévelo y pon `Latitude` y `Longitude` en 0 para que se calculen solas.

### Paso 7. Subir a GitHub

En GitHub Desktop verás los archivos nuevos (incluidos los `.meta`, que **sí** deben subirse).
Escribe un mensaje, clic en **Commit to main** y luego **Push origin**.

Para que el docente vea tu avance paso a paso, haz un commit por cada paso, por ejemplo:

1. `Proyecto Unity creado (Universal 3D)`
2. `Escena generada con el menú Lab 8`
3. `Coordenadas cambiadas a mi campus`
4. `Capturas de evidencia`

### Paso 8. Evidencias

Capturas tomadas en Unity 6.5 (6000.5.0f1) con la plantilla Universal 3D:

| Vista general de día | Punto registrado con E |
|---|---|
| ![Vista general](docs/capturas/01_vista_general_dia.jpg) | ![Punto registrado](docs/capturas/02_punto_registrado.jpg) |

| Tarjeta de información de noche | Faroles encendidos de noche |
|---|---|
| ![Tarjeta de noche](docs/capturas/03_tarjeta_de_noche.jpg) | ![Noche](docs/capturas/04_noche_faroles.jpg) |

Puedes agregar más capturas tuyas en `docs/capturas/` (por ejemplo el mensaje final "¡RECORRIDO COMPLETADO!").

---

## Cómo cumple la rúbrica

### Creatividad en el diseño (8 puntos)

* No es una escena de ejemplo: es un **campus temático** ligado al tema de la sesión (RA por localización).
* Elementos propios: globo holográfico con satélites GPS, marcadores tipo "pin" que flotan y brillan, mirador con escalones.
* Ambiente vivo: ciclo de día y noche con faroles que se encienden solos, niebla para dar profundidad.
* Interfaz inspirada en una app real de RA: brújula, radar, coordenadas y tarjetas de información.

### Funcionamiento (12 puntos)

* **Geolocalización de verdad:** la posición en Unity (metros) se convierte a latitud/longitud alrededor de un origen real
  (`GeoLocationSimulator.WorldToGeo`). Las distancias a cada punto se calculan con la **fórmula de Haversine**
  y la dirección con el **rumbo (bearing)**, igual que en una app con GPS real.
* **Error del GPS simulado:** las coordenadas "tiemblan" unos metros con ruido Perlin, como en un celular (tecla G).
* **Interacción:** caminar, correr, saltar, registrar puntos con E, cambiar destino, día/noche y reinicio.
* **Misión completa:** contador de puntos, cronómetro y mensaje final.
* **Resolución de problemas:** ver la tabla de abajo.

### Problemas que resolví

| Problema | Solución |
|---|---|
| Unity 6 trae el **Input System** nuevo y el código clásico `Input.GetKey` da error | `GeoInput.cs` detecta cuál está activo y funciona con los dos |
| Los materiales salen **rosados** en proyectos URP | `GeoBootstrap.LitShader()` detecta el render pipeline y usa el shader correcto (URP Lit o Standard) |
| Al crear la escena por código, los materiales se perdían al cerrar Unity | El menú del Editor guarda cada material como archivo `.mat` |
| Un cilindro aplanado (la plaza, la colina) tiene un colisionador en forma de esfera gigante | Se quitó ese colisionador y se usa `MeshCollider` donde hace falta caminar encima |
| El jugador podía caerse fuera del mapa | Muro perimetral y retorno automático al inicio si cae |
| La interfaz dependía de paquetes extra (TextMeshPro) | Se dibuja con `OnGUI`, que viene incluido en Unity |
| La interfaz se veía enorme en la vista Game pequeña del Editor | La escala del HUD se ajusta al alto de la pantalla (entre 0.45x y 2x) |

---

## Estructura del proyecto

```
Assets/Lab8/
├── Editor/
│   └── Lab8SceneMenu.cs        Menú "Lab 8": crea y guarda la escena
├── Scripts/
│   ├── GeoBootstrap.cs         Construye todo el escenario
│   ├── GeoLocationSimulator.cs GPS simulado, Haversine y rumbo
│   ├── PointOfInterest.cs      Punto de interés geolocalizado
│   ├── PlayerController.cs     Movimiento en primera persona
│   ├── GeoHUD.cs               Interfaz: GPS, brújula, radar, misión
│   ├── DayNightCycle.cs        Sol, luz ambiente y faroles
│   ├── GeoInput.cs             Teclado y ratón (Input System o clásico)
│   └── Spinner.cs              Giro y flotación de objetos
├── Scenes/                     (se crea con el menú)
└── Materials/                  (se crea con el menú)
docs/capturas/                  Evidencias
```

## Si algo falla

* **No aparece el menú "Lab 8":** revisa la ventana **Console**. Si hay errores rojos, Unity no compila los scripts.
  Verifica que la carpeta sea exactamente `Assets/Lab8/Editor`.
* **Todo se ve rosado:** vuelve a usar **Lab 8 → Crear escenario virtual** (detecta tu render pipeline).
* **No puedo mover la cámara:** haz clic dentro de la vista Game.
* **Error rojo de "Burst compilation" al abrir:** es un aviso del propio Unity (también sale en un proyecto vacío) y no afecta al escenario. Se puede ignorar.
* **Error sobre "Input System":** en **Edit → Project Settings → Player → Active Input Handling** elige **Both** y reinicia Unity.

## Autor

Ismael · Ciclo VIII · 2026-II
