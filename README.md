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

## Demo
<img width="1919" height="1140" alt="Screenshot_1" src="https://github.com/user-attachments/assets/70e3ffae-ac4e-4cab-9d34-73730e1096df" />
<img width="1919" height="1137" alt="Screenshot_2" src="https://github.com/user-attachments/assets/a4b91c46-0ec8-45fe-be5d-d70126e94350" />
<img width="1919" height="1128" alt="Screenshot_3" src="https://github.com/user-attachments/assets/17d9a244-8816-421a-9e55-1d8021bb7f99" />
<img width="1919" height="1115" alt="Screenshot_4" src="https://github.com/user-attachments/assets/4740d250-e82b-4f46-a5f5-b3a0304c7c94" />
<img width="1919" height="1134" alt="Screenshot_5" src="https://github.com/user-attachments/assets/75ca8f6b-d5c3-406c-8c5e-b46fd11e5c5f" />
<img width="1919" height="1122" alt="Screenshot_6" src="https://github.com/user-attachments/assets/40b3edf0-aa63-4cbb-91e8-624a89c6e4fb" />
<img width="1919" height="1121" alt="Screenshot_7" src="https://github.com/user-attachments/assets/26793c5f-2b5f-4e3d-bfc1-51c4e1d85a37" />
<img width="1919" height="1126" alt="Screenshot_8" src="https://github.com/user-attachments/assets/84cd813b-f66c-4031-935e-4c1bc092e51e" />
<img width="1919" height="1128" alt="Screenshot_9" src="https://github.com/user-attachments/assets/17338232-2eb0-4982-8638-29a73634786c" />
<img width="1911" height="1131" alt="Screenshot_10" src="https://github.com/user-attachments/assets/61d9fb07-36ec-449a-b476-1df0c3ff0a0e" />
<img width="1919" height="1125" alt="Screenshot_11" src="https://github.com/user-attachments/assets/98dc9e96-7618-4be1-bd75-8d8725c25324" />
<img width="607" height="1136" alt="Screenshot_12" src="https://github.com/user-attachments/assets/477036ba-95da-4e32-8fc4-74def4454ab7" />
<img width="611" height="1135" alt="Screenshot_13" src="https://github.com/user-attachments/assets/08e44337-050d-466d-80d1-0da9008c3557" />
<img width="607" height="1132" alt="Screenshot_14" src="https://github.com/user-attachments/assets/d83ae5b3-c559-4749-8678-212de9a620f2" />
<img width="609" height="1134" alt="Screenshot_15" src="https://github.com/user-attachments/assets/c33e1c63-084f-466a-b234-0669d85a8e6b" />
<img width="603" height="1137" alt="Screenshot_16" src="https://github.com/user-attachments/assets/c64b4641-a1e6-4549-b270-6bd88938966e" />
<img width="608" height="1132" alt="Screenshot_17" src="https://github.com/user-attachments/assets/8aa7348d-bb38-4047-a7f2-381160a8fe8c" />
<img width="607" height="1141" alt="Screenshot_18" src="https://github.com/user-attachments/assets/a8e36e38-dbc4-4bcb-ae22-a6c4a2ac564e" />
<img width="610" height="1137" alt="Screenshot_19" src="https://github.com/user-attachments/assets/01d65676-43bf-413b-b081-1f33b86266eb" />
<img width="603" height="1148" alt="Screenshot_20" src="https://github.com/user-attachments/assets/ca29a72e-89a3-439a-9c05-d1531a5c7460" />
<img width="607" height="1138" alt="Screenshot_21" src="https://github.com/user-attachments/assets/91ef307b-3be5-4572-85b9-4dcfaf9f5e93" />
<img width="604" height="1137" alt="Screenshot_22" src="https://github.com/user-attachments/assets/c5b9b3e7-fc57-481e-ad3d-f5b431a7e64e" />
<img width="606" height="1141" alt="Screenshot_23" src="https://github.com/user-attachments/assets/34b61e79-1dce-45ff-940a-1fa8d690a744" />

