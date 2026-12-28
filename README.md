# M Unity Tools

Colección de herramientas para Unity Editor orientada a la creación y administración de animaciones, parámetros y layers para avatars de VRChat.

Los scripts deben colocarse dentro de una carpeta llamada `Editor` de un proyecto Unity. Varias herramientas requieren los SDK de VRChat y `VRCExpressionParameters`.

## Herramientas incluidas

### Tools Hub

**Archivo:** `M.Menu 4.1/editor/MUnityToolsHub.cs`

Ventana principal organizada con:

- Categorías para Animación, Parámetros, Editor y Ayuda.
- Búsqueda por nombre, descripción, atajo o ruta de menú.
- Tarjetas con acción directa, atajo y ubicación del menú.
- Entradas jerárquicas en `M Unity Tools`.

**Menus:**

- `M <3 Menu/Tools Hub`
- `M Unity Tools/Principal`
- `M Unity Tools/Animación`
- `M Unity Tools/Parámetros`
- `M Unity Tools/Editor`
- `M Unity Tools/Ayuda`
- `M Unity Tools/Bool Creators`
- `M Unity Tools/Ints Creator`

### Main Menu Creation

**Archivo:** `M.Menu 4.1/editor/menu brigido.cs`

Ventana guiada en tres pasos: recursos, objetos y opciones.

Funciones principales:

- Permite seleccionar el Animator Controller y el asset VRC Expression Parameters.
- Captura y administra los objetos desde una lista separada.
- Permite elegir qué se debe crear: clips, parámetros Bool, layers o asignaciones.
- Crea un parámetro Bool y un layer por cada objeto seleccionado en el Animator.
- Puede crear parámetros Bool adicionales en VRCExpressionParameters.
- Evita duplicar parámetros que ya existen.
- Cada layer incluye estados `On` y `Off`.
- Genera animaciones que activan o desactivan objetos.
- Asigna clips existentes a los estados automáticamente cuando se solicita.

**Menus:**

- `M <3 Menu/Bool Creators/Main Menu Creation`
- `M <3 Menu/Main Menu Creation`
- `M Unity Tools/Bool Creators/Main Menu Creation`

### Parameters Generator

**Archivo:** `M.Menu 4.1/editor/menu brigido.cs`

Crea parámetros Bool dentro de un asset `VRCExpressionParameters`.

Funciones principales:

- Permite seleccionar el asset de parámetros de expresiones.
- Recuerda el asset seleccionado entre sesiones.
- Captura los objetos seleccionados en la jerarquía.
- Evita duplicar parámetros con el mismo nombre.
- Guarda los cambios en el asset.

**Menus:**

- `M <3 Menu/Bool Creators/Parameters Generator`
- `M <3 Menu/Parameters Generator`
- `M Unity Tools/Bool Creators/Parameters Generator`

### Ints Creator

**Archivo:** `M.Menu 4.1/editor/ints_creator.cs`

Herramienta guiada para crear estados numerados controlados por parámetros Int.

Funciones principales:

- Permite seleccionar el Animator Controller y la layer.
- Permite escribir un parámetro Int o reutilizar uno existente.
- Detecta automáticamente parámetros Int usados en la layer.
- Crea estados numerados sin reutilizar valores existentes.
- Vincula estados mediante condiciones `Equals` y `NotEqual`.
- Permite reemplazar las animaciones asociadas a cada estado.
- Puede asignar el nombre de la animación al estado correspondiente.
- Valida nombres incompatibles y recursos faltantes.

**Menus:**

- `M <3 Menu/Ints Creator/iNTS Creator`
- `M <3 Menu/iNTS Creator`
- `M Unity Tools/Ints Creator/iNTS Creator`

### FX To Menu Parameter

**Archivo:** `M.Menu 4.1/editor/Parameter Transfer.CS`

Transfiere parámetros de un Animator Controller FX a un asset de parámetros de expresiones.

Funciones principales:

- Lee los parámetros del Animator Controller seleccionado.
- Convierte Bool a Bool, Float a Float e Int a Int.
- Evita agregar parámetros duplicados.
- Permite quitar parámetros detectados antes de transferirlos.

**Menu:** `Tools/FX To Menu Parameter`

### Create On/Off Animation

**Archivo:** `M.Menu 4.1/editor/fast_creator.cs`

Crea clips de animación desde el menú contextual de un GameObject.

Funciones principales:

- `Create On Animation` activa el objeto seleccionado.
- `Create Off Animation` desactiva el objeto seleccionado.
- Calcula automáticamente la ruta del objeto dentro de la jerarquía.
- Guarda los clips en `Assets/Animations`.
- Genera nombres únicos si ya existe un clip con el mismo nombre.

**Menus:** `GameObject/Create On Animation` y `GameObject/Create Off Animation`

### Toggle Active

**Archivo:** `M.Menu 4.1/editor/FastHide.cs`

Alterna rápidamente el estado activo de los objetos seleccionados.

- Si algún objeto está desactivado, activa todos los seleccionados.
- Si todos están activados, desactiva todos los seleccionados.
- Registra las acciones en el sistema Undo de Unity.

**Menu:** `GameObject/Toggle Active`

**Atajo:** Alt + A

### Inspector Lock

**Archivo:** `M.Menu 4.1/editor/tooglelock.cs`

Bloquea o desbloquea el Inspector de Unity.

**Menu:** `Edit/Block Inspector`

**Atajo:** Ctrl + E en Windows o Cmd + E en macOS

### Folder Inspector Detection

**Archivo:** `M.Menu 4.1/editor/detectedfolder.cs`

Controla automáticamente el bloqueo del Inspector al navegar por el Project window.

Funciones principales:

- Bloquea el Inspector al hacer clic en una carpeta.
- Desbloquea el Inspector al seleccionar después un archivo u otro asset.
- Recuerda si la detección está habilitada entre sesiones.
- Se puede habilitar o deshabilitar desde el menú.

**Menu:** `M <3 Menu/Folder Inspector Detection`

### Prevent Game View Focus

**Archivo:** `M.Menu 4.1/editor/autoscene focus.cs`

Al iniciar el modo Play, devuelve el foco a la ventana Scene en lugar de dejarlo en Game.

**No tiene menú propio ni configuración.**

## Instalación

1. Copia la carpeta `M.Menu 4.1` dentro de la carpeta `Assets` del proyecto Unity.
2. Mantén los scripts de herramientas dentro de una carpeta `Editor`.
3. Instala los SDK y paquetes necesarios para VRChat.
4. Reinicia Unity o fuerza una recompilación de scripts si las herramientas no aparecen en los menús.

## Carpetas utilizadas

- `Assets/Animations`: destino predeterminado de los clips generados.
- `Assets/Animator Controller`: no se crea automáticamente; debe seleccionarse manualmente en las ventanas correspondientes.

