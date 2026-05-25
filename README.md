# MaestroDetalle_MauiApp

Este repositorio contiene una aplicación móvil multiplataforma desarrollada con **.NET MAUI** (Multi-platform App UI) para el control y monitoreo de unidades de transporte de una cooperativa de autobuses. La aplicación implementa un patrón clásico de **Maestro-Detalle (Master-Detail)** para gestionar la flota de autobuses (Maestro) y los viajes programados para cada unidad (Detalle).

---

## Arquitectura del Sistema

La aplicación sigue un enfoque de diseño limpio, estructurado y modular, separando las responsabilidades de negocio, acceso a datos y presentación de la interfaz de usuario en capas claramente definidas:

```mermaid
graph TD
    subgraph "Capa de Presentación (Views)"
        A[MainPage.xaml] -->|Navega a| B[DetalleAutobusPage.xaml]
        A -->|Navega a| C[AddEditAutobusPage.xaml]
        B -->|Navega a| D[AddEditViajePage.xaml]
    end

    subgraph "Capa de Control y Navegación"
        E["AppShell / Code-Behind"] -->|Paso de parámetros QueryProperty| A
        E -->|Parámetros de Navegación| B
    end

    subgraph "Capa de Acceso a Datos (Services)"
        F["DatabaseService.cs (Singleton)"]
    end

    subgraph "Capa de Modelos (Models)"
        G[Autobus.cs]
        H[Viaje.cs]
    end

    subgraph "Almacenamiento Embebido"
        I["SQLite DB: cooperativa.db"]
    end

    A & B & C & D -->|Consumen| F
    F -->|Mapea ORM con Dapper| G & H
    F -->|CRUD Queries via Dapper| I
```


### 1. Capa de Modelos (Domain / Models)
Representa las entidades del dominio de la aplicación, implementadas como objetos planos de C# (POCOs) independientes de la interfaz de usuario:
*   **`Autobus` ([Autobus.cs](file:///c:/Users/User/source/repos/MaestroDetalle_MauiApp/MaestroDetalle_MauiApp/Models/Autobus.cs))**: Entidad "Maestra" que modela una unidad de transporte físico. Almacena atributos como el `Conductor`, `Ruta`, `Capacidad` de pasajeros y `Marca` del autobús.
*   **`Viaje` ([Viaje.cs](file:///c:/Users/User/source/repos/MaestroDetalle_MauiApp/MaestroDetalle_MauiApp/Models/Viaje.cs))**: Entidad "Detalle" asociada a una unidad. Representa un recorrido asignado que contiene `Origen`, `Destino`, `FechaHora` y la `Tarifa` del boleto. Incluye propiedades de solo lectura convenientes para el enlace de datos (Data Binding) tales como `Trayecto`, `InfoTarifa` e `InfoFechaHora`.

### 2. Capa de Acceso a Datos (Services)
Toda la lógica de persistencia e interacción con la base de datos se encapsula en un único punto de acceso:
*   **`DatabaseService` ([DatabaseService.cs](file:///c:/Users/User/source/repos/MaestroDetalle_MauiApp/MaestroDetalle_MauiApp/Services/DatabaseService.cs))**: Clase de servicio que implementa el **patrón Singleton** (`DatabaseService.Instance`) para garantizar que la conexión SQLite y la inicialización de esquemas se controlen de manera centralizada.
    *   **Micro-ORM (Dapper)**: Utiliza **Dapper** para realizar consultas SQL parametrizadas de alto rendimiento de manera directa, mapeando los resultados de forma automática a los modelos correspondientes. Esto reduce sustancialmente el código repetitivo de lectura (`SqliteDataReader`) y proporciona seguridad contra inyección de SQL.
    *   **Integridad Referencial**: Configura explícitamente `PRAGMA foreign_keys = ON;` para forzar restricciones relacionales a nivel de base de datos.
    *   **Eliminación en Cascada (Cascading Delete)**: La clave foránea de `Viajes` vinculada a `Autobuses` incluye la regla `ON DELETE CASCADE`. Esto significa que al eliminar un autobús, el motor SQLite limpia y elimina automáticamente todos sus viajes asociados para evitar registros huérfanos.

### 3. Capa de Presentación (Views / UI)
Las vistas utilizan archivos de marcado **XAML** para la estructura visual responsiva enriquecida con componentes estilizados y código subyacente **(code-behind)** en C# para la manipulación de eventos y llamadas al servicio de datos:
*   **`MainPage`**: Página principal que presenta el listado maestro de autobuses disponibles en un `CollectionView` interactivo. Incluye una barra de búsqueda en tiempo real que filtra por conductor, ruta o marca, y proporciona accesos para agregar, editar o eliminar elementos.
*   **`DetalleAutobusPage`**: Vista de detalle que se activa al seleccionar un autobús de la lista. Muestra las características de la unidad seleccionada y, en la parte inferior, recupera y lista dinámicamente la colección de viajes asignados a dicha unidad, permitiendo operaciones individuales de creación, edición y cancelación de viajes.
*   **`AddEditAutobusPage` y `AddEditViajePage`**: Formularios dinámicos reutilizables que detectan si la acción es una nueva inserción o una edición basándose en la presencia o ausencia de parámetros de entrada, realizando las validaciones de negocio correspondientes (como obligatoriedad de campos y conversión de tipos).

---

## Patrón de Navegación y Paso de Parámetros

La navegación entre las vistas de la aplicación se gestiona enteramente mediante **Shell de .NET MAUI**, el cual optimiza el rendimiento y simplifica el flujo de navegación de la aplicación:

1.  **Registro de Rutas**: Las páginas secundarias a las que se navega de forma dinámica se registran formalmente en el constructor de [AppShell.xaml.cs](file:///c:/Users/User/source/repos/MaestroDetalle_MauiApp/MaestroDetalle_MauiApp/AppShell.xaml.cs) usando `Routing.RegisterRoute`.
2.  **Direccionamiento Asíncrono**: Se utiliza la API simplificada `Shell.Current.GoToAsync` para viajar a través del árbol jerárquico de pantallas o regresar a la página anterior mediante el operador relativo `".."`.
3.  **Paso de Objetos Complejos mediante Query Parameters**: .NET MAUI permite transferir parámetros tipados como diccionarios. Las páginas receptoras declaran atributos de enlace de consulta `[QueryProperty(nameof(PropiedadLocal), "NombreParametro")]` lo que permite inyectar el estado directamente en el ciclo de vida del componente:
    ```csharp
    // Envío desde MainPage
    var navigationParameter = new Dictionary<string, object> { { "SelectedAutobus", autobus } };
    await Shell.Current.GoToAsync(nameof(DetalleAutobusPage), navigationParameter);

    // Recepción en DetalleAutobusPage
    [QueryProperty(nameof(SelectedAutobus), "SelectedAutobus")]
    public partial class DetalleAutobusPage : ContentPage {
        public Autobus SelectedAutobus { get; set; } // Se enlaza automáticamente
    }
    ```

---

## Modelo de Base de Datos (SQLite)

La persistencia se realiza localmente mediante un archivo embebido de base de datos SQLite denominado `cooperativa.db` almacenado en el directorio aislado de almacenamiento seguro de la aplicación (`FileSystem.AppDataDirectory`).

### Esquema de Tablas

```sql
-- Tabla: Autobuses (Maestro)
CREATE TABLE IF NOT EXISTS Autobuses (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Conductor TEXT NOT NULL,
    Ruta TEXT NOT NULL,
    Capacidad INTEGER NOT NULL,
    Marca TEXT NOT NULL
);

-- Tabla: Viajes (Detalle)
CREATE TABLE IF NOT EXISTS Viajes (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    AutobusId INTEGER NOT NULL,
    Origen TEXT NOT NULL,
    Destino TEXT NOT NULL,
    FechaHora TEXT NOT NULL,
    Tarifa REAL NOT NULL,
    FOREIGN KEY(AutobusId) REFERENCES Autobuses(Id) ON DELETE CASCADE
);
```

---

## Tecnologías Empleadas

*   **[.NET MAUI 8.0+](https://learn.microsoft.com/dotnet/maui/)**: Multi-platform App UI para compilar aplicaciones nativas de iOS, Android, macOS y Windows usando una base de código compartida única.
*   **[SQLite (Microsoft.Data.Sqlite)](https://learn.microsoft.com/dotnet/standard/data/sqlite/)**: Base de datos SQL ligera, embebida y de alto rendimiento.
*   **[Dapper](https://github.com/DapperLib/Dapper)**: Micro-ORM rápido para realizar mapeos y consultas flexibles y rápidas.
*   **FontAwesome Icons**: Integración tipográfica externa registrada en `MauiProgram.cs` para el renderizado estilizado de fuentes de iconos en botones e indicadores visuales.

---

## Estructura General del Proyecto

```text
MaestroDetalle_MauiApp
├── MaestroDetalle_MauiApp
│   ├── Models                 # Clases de Dominio / Entidades (Autobus, Viaje)
│   ├── Services               # Gestión de base de datos y consultas (DatabaseService)
│   ├── Views                  # Interfaz de usuario (XAML y Code-Behind)
│   ├── Platforms              # Código de configuración específica para cada plataforma nativa
│   ├── Resources              # Fuentes (FontAwesome), Iconos, Imágenes y Estilos globales
│   ├── App.xaml / App.xaml.cs # Inicialización del contenedor principal de la App
│   ├── AppShell.xaml / .cs    # Sistema de enrutamiento y contenedor de navegación
│   └── MauiProgram.cs         # Punto de arranque, registro de recursos e inyecciones iniciales
└── MaestroDetalle_MauiApp.slnx # Solución del proyecto
```

---

## Requisitos para Ejecución

1.  **Visual Studio 2022** (versión 17.3 o superior) o **VS Code** con la extensión de desarrollo de .NET MAUI.
2.  Carga de trabajo instalada: **Desarrollo para plataformas móviles con .NET (.NET MAUI)**.
3.  SDK de .NET 8.0 o posterior.
4.  Emulador de Android configurado o dispositivo físico para pruebas de depuración.
