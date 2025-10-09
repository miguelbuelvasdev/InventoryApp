# Backend - InventoryApp API

Este es el backend de la aplicación InventoryApp, una API RESTful desarrollada en ASP.NET Core 8.0 que maneja la lógica de negocio, validación y persistencia de datos para la gestión de inventario.

## Descripción

La API proporciona endpoints para gestionar productos, proveedores, compras, ventas y reportes. Utiliza Entity Framework Core con PostgreSQL (hospedado en Supabase) como base de datos, y incluye documentación interactiva con Swagger.

## Tecnologías Utilizadas

- **ASP.NET Core 8.0**: Framework para construir la API web.
- **Entity Framework Core**: ORM para interactuar con la base de datos.
- **PostgreSQL (Supabase)**: Base de datos relacional.
- **Swagger/OpenAPI**: Documentación y prueba de la API.
- **DotNetEnv**: Manejo de variables de entorno.
- **FluentValidation**: Validación de modelos (usado en algunos controladores).

## Prerrequisitos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Una cuenta en [Supabase](https://supabase.com) para la base de datos (o PostgreSQL local).
- Variable de entorno `SUPABASE_PASSWORD` configurada (ver sección de configuración).

## Configuración

1. **Clona el repositorio** y navega a la carpeta `Backend`.

2. **Configura las variables de entorno**:
   - Crea un archivo `.env` en la raíz del proyecto `Backend` con:
     ```
     SUPABASE_PASSWORD=tu_contraseña_de_supabase
     ```
   - O establece la variable de entorno en tu sistema operativo.

3. **Configura la conexión a la base de datos**:
   - En `appsettings.json`, verifica la cadena de conexión `DefaultConnection`.
   - Asegúrate de que apunte a tu instancia de Supabase o PostgreSQL local.

4. **Aplica las migraciones de base de datos**:
   ```
   dotnet ef database update
   ```

## Cómo Ejecutar

1. **Instala las dependencias**:
   ```
   dotnet restore
   ```

2. **Ejecuta la aplicación**:
   ```
   dotnet run
   ```
   - La API estará disponible en `https://localhost:5001` (o el puerto configurado en `launchSettings.json`).
   - En desarrollo, Swagger UI estará disponible en `https://localhost:5001/swagger`.

3. **Verifica la conexión**:
   - Abre Swagger UI en el navegador para explorar y probar los endpoints.

## Estructura del Proyecto

```
Backend/
├── Controllers/          # Controladores de la API (Products, Suppliers, etc.)
├── Data/                 # Contexto de base de datos y fábricas
├── Middleware/           # Filtros globales (excepciones, validación)
├── Migrations/           # Migraciones de Entity Framework
├── Models/               # Modelos de datos y validadores
├── Services/             # Lógica de negocio (si aplica)
├── Properties/           # Configuración de lanzamiento
├── appsettings.json      # Configuración de la aplicación
├── Program.cs            # Punto de entrada de la aplicación
└── Backend.csproj        # Archivo de proyecto
```

## Endpoints Principales

La API incluye los siguientes controladores principales:

- **ProductsController**: Gestión de productos (CRUD, stock bajo).
  - `GET /api/products` - Lista todos los productos.
  - `GET /api/products/{id}` - Obtiene un producto por ID.
  - `POST /api/products` - Crea un nuevo producto.
  - `PUT /api/products/{id}` - Actualiza un producto.
  - `DELETE /api/products/{id}` - Elimina un producto.
  - `GET /api/products/low-stock` - Lista productos con stock bajo.

- **SuppliersController**: Gestión de proveedores.
- **PurchasesController**: Gestión de compras.
- **SalesController**: Gestión de ventas.
- **ReportsController**: Generación de reportes.

Para una documentación completa, consulta Swagger UI al ejecutar la aplicación.

## Configuración de CORS

La API está configurada para permitir solicitudes desde el frontend Vue.js local (`http://localhost:5173`). Si necesitas cambiar esto, modifica la política "AllowVueApp" en `Program.cs`.

## Notas Adicionales

- En modo desarrollo, se habilita el logging de datos sensibles en EF Core para facilitar la depuración.
- Las migraciones están diseñadas para PostgreSQL y son compatibles con Supabase.
- Asegúrate de que tu firewall permita conexiones a Supabase si usas IPv6 (posiblemente habilita IPv4).

Para más detalles sobre la configuración de Supabase, consulta `README_Supabase.md`.
