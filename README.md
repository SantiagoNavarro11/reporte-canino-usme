# Reporte Canino Usme — Aplicación beta (local)

Aplicación beta de reporte ciudadano para casos de perros en condición de calle en la localidad de Usme, Bogotá. Desarrollada en **ASP.NET Core MVC (C#)** con **Entity Framework Core** y **SQL Server**, para ejecución 100% local (sin despliegue público).

## Requisitos previos

- Visual Studio 2022 (con la carga de trabajo "Desarrollo ASP.NET y web")
- .NET 8 SDK
- SQL Server (Express, Developer, o LocalDB)

## Pasos para poner a correr el proyecto

### 1. Crear la base de datos

Abre SQL Server Management Studio (o la herramienta que uses) y ejecuta el script que está en:

```
ReporteCaninoUsme/Database/script_creacion_bd.sql
```

Esto crea la base de datos `ReporteCaninoUsmeDB` y la tabla `Reportes`.

### 2. Ajustar la cadena de conexión

Abre el archivo `ReporteCaninoUsme/appsettings.json` y verifica que la cadena de conexión coincida con tu instancia de SQL Server:

```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=ReporteCaninoUsmeDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

- Si usas **LocalDB**, cambia el `Server` por: `(localdb)\\mssqllocaldb`
- Si tu instancia de SQL Server tiene otro nombre, reemplaza `SQLEXPRESS` por el nombre correspondiente.

### 3. Abrir y ejecutar el proyecto

1. Abre `ReporteCaninoUsme.sln` con Visual Studio.
2. Restaura los paquetes NuGet (Visual Studio lo hace automáticamente al abrir, o clic derecho en la solución → "Restaurar paquetes NuGet").
3. Presiona `F5` o el botón de "Iniciar" para correr el proyecto.
4. El navegador debería abrir automáticamente en la página de listado de reportes (`/Reportes/Index`).

## Estructura del proyecto

```
ReporteCaninoUsme/
├── Controllers/
│   └── ReportesController.cs      # Lógica de crear y listar reportes
├── Models/
│   └── Reporte.cs                  # Modelo de datos con las validaciones
├── Data/
│   └── ApplicationDbContext.cs     # Contexto de Entity Framework Core
├── Views/
│   ├── Reportes/
│   │   ├── Index.cshtml            # Listado de reportes (tarjetas)
│   │   ├── Create.cshtml           # Formulario para publicar un reporte
│   │   └── Details.cshtml          # Detalle de un reporte
│   └── Shared/
│       └── _Layout.cshtml          # Estructura HTML compartida
├── wwwroot/
│   ├── css/site.css                # Estilos de toda la aplicación
│   └── uploads/                    # Aquí quedan guardadas las imágenes subidas
├── Database/
│   └── script_creacion_bd.sql      # Script de creación de la base de datos
└── Program.cs                      # Configuración e inicio de la aplicación
```

## Funcionalidad incluida (alcance de esta versión beta)

- Publicar un reporte con: barrio, dirección, descripción e imagen.
- Listar todos los reportes publicados (más recientes primero).
- Ver el detalle de un reporte individual.
- Validaciones de campos obligatorios y de tipo de archivo de imagen.

**No incluida en esta versión** (queda para desarrollo futuro, según lo definido en el documento): edición/eliminación de reportes, autenticación de usuarios, perfiles diferenciados, mapas de calor, ni despliegue público.
