# Hotel Nova - Sistema de Gestión y Reserva de Eventos

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-blue?logo=csharp)](https://learn.microsoft.com/aspnet/core/)
[![Entity Framework Core](https://img.shields.io/badge/EF_Core-8.0-blueviolet)](https://learn.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/Database-SQL_Server-CC292B?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server/)
[![Bootstrap](https://img.shields.io/badge/Bootstrap-5.x-7952B3?logo=bootstrap&logoColor=white)](https://getbootstrap.com/)

**Hotel Nova** es una aplicación web desarrollada con **ASP.NET Core MVC (.NET 8)** diseñada para centralizar y optimizar la administración y reserva de salas de eventos y conferencias en un hotel de lujo. Permite a los clientes y administradores cotizar, reservar y gestionar eventos según configuraciones espaciales, capacidades y horarios en tiempo real.

---

## Tabla de Contenidos

- [Características Principales](#-características-principales)
- [Tecnologías Utilizadas](#-tecnologías-utilizadas)
- [Arquitectura del Proyecto](#-arquitectura-del-proyecto)
- [Estructura de Directorios](#-estructura-de-directorios)
- [Base de Datos](#-base-de-datos)
  - [Esquema de Tablas](#esquema-de-tablas)
  - [Procedimiento Almacenado y Vistas](#procedimiento-almacenado-y-vistas)
- [Requisitos Previos](#-requisitos-previos)
- [Instalación y Puesta en Marcha](#-instalación-y-puesta-en-marcha)
- [Módulos y Rutas de la Aplicación](#-módulos-y-rutas-de-la-aplicación)
- [Contribución](#-contribución)

---

## Características Principales

- **Búsqueda Inteligente de Salas Disponibles:**
  - Filtrado por rango de fecha y hora (`FechaInicio` y `FechaFin`).
  - Verificación de capacidad según el tipo de distribución o configuración requerida:
    - *Teatro*, *Recepción*, *Banquete*, *Salón de Clases*, *Forma U*, *Cuadrado*.
  - Validación de conflictos de disponibilidad y traslape de eventos.
- **Cotización Automática:**
  - Cálculo automático del costo total en base al número de horas solicitadas y la tarifa horaria de la sala (`PrecioHora`).
- **Gestión Integral de Eventos ("Mis Eventos"):**
  - Listado detallado de reservaciones activas consolidando información de cliente, sala, categoría y costo.
  - Edición de información de eventos existentes.
  - Eliminación individual y eliminación masiva por selección múltiple (checkboxes) con confirmaciones dinámicas vía **SweetAlert2**.
- **Administración de Salas (CRUD):**
  - Registro, consulta, edición y baja de salas del hotel con especificación de medidas y aforos por distribución.
- **Gestión de Usuarios (CRUD):**
  - Registro de clientes o personal administrativo (Nombre, Apellido, Teléfono, Correo y Rango/Rol).
- **Interfaz Elegante y Moderna:**
  - Maquetación cuidada con tema hotelero de alta gama, tipografía *Poppins*, galería dinámica tipo slider en inicio y animaciones suaves con *Animate.css*.

---

## Tecnologías Utilizadas

### Backend
- **Lenguaje:** C# 12
- **Framework:** .NET 8.0 (ASP.NET Core MVC)
- **Acceso a Datos:**
  - **Entity Framework Core 8.0:** Mapeo objeto-relacional para entidades principales y operaciones CRUD.
  - **ADO.NET (`Microsoft.Data.SqlClient`):** Consumo optimizado de procedimientos almacenados (`dbo.ObtenerSalasDisponibles`) y vistas complejas (`dbo.VistaEventos`).

### Frontend
- **Motor de Vistas:** Razor Pages / CSHTML
- **Estilos:** CSS3 personalizado (`style.css`), Bootstrap 5
- **Interactividad:** JavaScript (ES6+), jQuery, [SweetAlert2](https://sweetalert2.github.io/), [Animate.css](https://animate.style/)

### Base de Datos
- **Motor:** Microsoft SQL Server

---

## Arquitectura del Proyecto

El sistema adopta el patrón **Modelo-Vista-Controlador (MVC)** complementado con una **Capa de Servicios**:

```mermaid
flowchart LR
    subgraph Cliente
        UI[Vistas Razor / Browser]
    end

    subgraph Backend [.NET 8 ASP.NET Core MVC]
        C[Controladores]
        S[Servicios de Negocio]
        M[Modelos / Entidades]
        EF[DbContext EF Core]
    end

    subgraph BaseDatos [SQL Server]
        Tables[(Tablas Relacionales)]
        SP[SP: ObtenerSalasDisponibles]
        View[Vista: VistaEventos]
    end

    UI <-->|HTTP Requests / HTML| C
    C --> S
    C --> EF
    S -->|ADO.NET / SqlClient| SP
    S -->|Query / SqlClient| View
    EF <--> Tables
    SP <--> Tables
    View <--> Tables
    C --> UI
```

---

## Estructura de Directorios

```plaintext
Hotel_Nova/
├── Hotel_Nova.sln                      # Archivo de solución de Visual Studio
├── README.md                           # Documentación del proyecto
└── Hotel_Nova/                         # Proyecto principal Web MVC
    ├── Controllers/                    # Controladores de la aplicación
    │   ├── HomeController.cs           # Página de inicio y navegación básica
    │   ├── SalasController.cs          # Búsqueda, reserva y gestión de eventos
    │   ├── SalasEventoController.cs    # Mantenimiento CRUD de salas
    │   └── UsuariosController.cs       # Mantenimiento CRUD de usuarios
    ├── Models/                         # Clases del modelo y ViewModels
    │   ├── Categorium.cs               # Entidad Categoría (Social, Corporativo, etc.)
    │   ├── Evento.cs                   # Entidad Evento / Reservación
    │   ├── HotelnovaContext.cs         # DbContext de EF Core
    │   ├── Sala.cs                     # Entidad Sala y sus capacidades
    │   ├── SalaDisponible.cs           # DTO para resultados de salas cotizadas
    │   ├── Usuario.cs                  # Entidad Usuario
    │   └── VistaEvento.cs              # DTO para presentación de eventos
    ├── Services/                       # Capa de lógica de acceso y procedimientos
    │   ├── EventoService.cs            # Operaciones SQL de eventos y consultas
    │   └── SalaService.cs              # Ejecución de SP de salas disponibles
    ├── Views/                          # Vistas Razor (.cshtml)
    │   ├── Home/                       # Inicio y bienvenida
    │   ├── Salas/                      # Formulario de reserva, cotizador y listado
    │   ├── SalasEvento/                # Vistas CRUD de Salas
    │   ├── Usuarios/                   # Vistas CRUD de Usuarios
    │   └── Shared/                     # Layout maestro, menús y componentes
    ├── wwwroot/                        # Archivos estáticos públicos
    │   ├── css/                        # Hojas de estilo personalizadas
    │   ├── js/                         # Scripts del cliente
    │   └── img/                        # Fotografías de salas, habitaciones y branding
    ├── appsettings.json                # Configuración de conexiones y logging
    ├── Hotel_Nova.csproj               # Dependencias de paquetes NuGet
    └── Program.cs                      # Configuración de servicios y pipeline HTTP
```

---

## Base de Datos

### Esquema de Tablas

1. **`Usuario`**: Almacena clientes y administradores (`IdUsuario`, `Nombre`, `Apellido`, `Telefono`, `Correo`, `Rango`).
2. **`Categoria`**: Clasificación de los eventos (`IdCategoria`, `NombreCategoria`, `Descripcion`) tales como *Social* o *Corporativo*.
3. **`Sala`**: Información física y tarifas de cada salón (`IdSala`, `NombreSala`, `Espacio`, `PrecioHora`, `Teatro`, `Recepcion`, `Banquete`, `SalonDeClases`, `FormaU`, `Cuadrado`, `Disponibilidad`).
4. **`Evento`**: Registra cada evento/reserva (`IdEvento`, `NombreEvento`, `IdSala`, `IdCategoria`, `IdUsuario`, `CantidadAsistentes`, `ConfiguracionSala`, `FechaInicio`, `FechaFin`, `Precio`).

### Procedimiento Almacenado y Vistas

Para inicializar la base de datos `HOTELNOVA` con las estructuras complementarias requeridas por el proyecto:

```sql
-- 1. Base de datos
CREATE DATABASE HOTELNOVA;
GO

USE HOTELNOVA;
GO

-- 2. Vista para consolidar detalles de eventos
CREATE VIEW dbo.VistaEventos AS
SELECT 
    e.IdEvento,
    e.NombreEvento,
    s.NombreSala,
    c.NombreCategoria,
    u.Nombre,
    e.CantidadAsistentes,
    e.ConfiguracionSala,
    e.FechaInicio,
    e.FechaFin,
    e.Precio
FROM Evento e
INNER JOIN Sala s ON e.IdSala = s.IdSala
INNER JOIN Categoria c ON e.IdCategoria = c.IdCategoria
INNER JOIN Usuario u ON e.IdUsuario = u.IdUsuario;
GO

-- 3. Procedimiento para consultar salas disponibles
CREATE PROCEDURE dbo.ObtenerSalasDisponibles
    @ConfiguracionSala NVARCHAR(100),
    @CantidadAsistentes INT,
    @FechaInicio DATETIME,
    @FechaFin DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Horas DECIMAL(10,2) = DATEDIFF(MINUTE, @FechaInicio, @FechaFin) / 60.0;

    SELECT 
        s.IdSala,
        s.NombreSala,
        s.Espacio,
        s.PrecioHora,
        CAST((s.PrecioHora * @Horas) AS DECIMAL(10,2)) AS Precio,
        CASE @ConfiguracionSala
            WHEN 'Teatro' THEN s.Teatro
            WHEN 'Recepcion' THEN s.Recepcion
            WHEN 'Banquete' THEN s.Banquete
            WHEN 'SalonDeClases' THEN s.SalonDeClases
            WHEN 'FormaU' THEN s.FormaU
            WHEN 'Cuadrado' THEN s.Cuadrado
            ELSE 0
        END AS Capacidad
    FROM Sala s
    WHERE s.Disponibilidad = 1
      AND (
            CASE @ConfiguracionSala
                WHEN 'Teatro' THEN s.Teatro
                WHEN 'Recepcion' THEN s.Recepcion
                WHEN 'Banquete' THEN s.Banquete
                WHEN 'SalonDeClases' THEN s.SalonDeClases
                WHEN 'FormaU' THEN s.FormaU
                WHEN 'Cuadrado' THEN s.Cuadrado
                ELSE 0
            END
      ) >= @CantidadAsistentes
      AND s.IdSala NOT IN (
          SELECT e.IdSala
          FROM Evento e
          WHERE e.FechaInicio < @FechaFin
            AND e.FechaFin > @FechaInicio
      );
END;
GO
```

---

## Requisitos Previos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) o superior instalado.
- [Microsoft SQL Server](https://www.microsoft.com/sql-server/) (Express, Developer o LocalDB) y [SSMS](https://learn.microsoft.com/sql/ssms/download-sql-server-management-studio-ssms).
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (con la carga de trabajo de *Desarrollo web y ASP.NET*) o [Visual Studio Code](https://code.visualstudio.com/) con la extensión de C# Dev Kit.

---

## Instalación y Puesta en Marcha

### 1. Clonar el repositorio
```bash
git clone https://github.com/tu-usuario/hotel-nova.git
cd hotel-nova
```

### 2. Configurar la Cadena de Conexión
Abre el archivo [Hotel_Nova/appsettings.json](file:///c:/Users/PC/Desktop/BACKUP%20PC/WAYO/u%20n%20i%20v%20e%20r%20s%20i%20d%20a%20d/CICLO%203/PROGRAMACION%20III/PROYECTO%20NOVA/Hotel_Nova-b3%20-%20copia/Hotel_Nova-b2/Hotel_Nova/Hotel_Nova/appsettings.json) y actualiza el valor de `DefaultDatabase` con la instancia de tu SQL Server:

```json
{
  "ConnectionStrings": {
    "DefaultDatabase": "Server=localhost;Database=HOTELNOVA;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

> [!TIP]
> Si estás utilizando SQL Server con autenticación de Windows o una instancia local con nombre, asegúrate de colocar el nombre del servidor correcto (por ejemplo `Server=localhost\\SQLEXPRESS;...`).

### 3. Restaurar dependencias y compilar
Desde la terminal en el directorio raíz o en `Hotel_Nova`:

```bash
dotnet restore
dotnet build
```

### 4. Ejecutar la aplicación
```bash
dotnet run --project Hotel_Nova/Hotel_Nova.csproj
```

La aplicación se ejecutará en los puertos locales asignados (por defecto `https://localhost:7082` o `http://localhost:5082`). Ábrela en tu navegador favorito.

---

## Módulos y Rutas de la Aplicación

| Ruta | Controlador | Acción | Descripción |
| :--- | :--- | :--- | :--- |
| `/` | `HomeController` | `Index` | Página principal de presentación del hotel |
| `/Salas` | `SalasController` | `Index` | Formulario de búsqueda y cotización de salas |
| `/Salas/BuscarResultados` | `SalasController` | `BuscarResultados` (POST) | Procesamiento y visualización de salas disponibles |
| `/Salas/ConfirmarReserva` | `SalasController` | `ConfirmarReserva` (POST) | Guardado de la reserva y pantalla de confirmación |
| `/Salas/Listar_Eliminar` | `SalasController` | `Listar_Eliminar` | Lista completa de eventos con opciones de edición y baja |
| `/SalasEvento` | `SalasEventoController` | `Index` | CRUD de salas registradas en el hotel |
| `/Usuarios` | `UsuariosController` | `Index` | CRUD de usuarios y clientes del sistema |

---

