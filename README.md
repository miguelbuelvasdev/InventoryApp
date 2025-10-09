# InventoryApp

Una aplicación completa de gestión de inventario construida con ASP.NET Core para el backend y Vue.js para el frontend.

## Descripción

InventoryApp es una aplicación web que permite gestionar productos, proveedores, compras, ventas y reportes de inventario. El backend proporciona una API RESTful para manejar las operaciones CRUD y la lógica de negocio, mientras que el frontend ofrece una interfaz de usuario intuitiva para interactuar con el sistema.

## Arquitectura

La aplicación sigue una arquitectura cliente-servidor:

- **Backend**: API RESTful desarrollada en ASP.NET Core 8.0 con Entity Framework Core y PostgreSQL (hospedado en Supabase).
- **Frontend**: Aplicación de una sola página (SPA) desarrollada en Vue.js 3 con Vite, utilizando Pinia para el manejo de estado y TailwindCSS para el diseño.

El frontend se comunica con el backend a través de solicitudes HTTP (usando Axios), y el backend maneja la autenticación, validación y persistencia de datos.

## Tecnologías Utilizadas

### Backend
- ASP.NET Core 8.0
- Entity Framework Core
- PostgreSQL (Supabase)
- Swagger/OpenAPI para documentación de API
- DotNetEnv para variables de entorno

### Frontend
- Vue.js 3
- Vite
- Pinia (manejo de estado)
- Vue Router
- TailwindCSS
- Axios (cliente HTTP)
- Heroicons (iconos)

## Cómo Ejecutar la Aplicación

1. **Configurar el Backend**:
   - Sigue las instrucciones en `Backend/README.md` para configurar la base de datos y ejecutar el servidor API.

2. **Configurar el Frontend**:
   - Sigue las instrucciones en `Frontend/README.md` para instalar dependencias y ejecutar la aplicación Vue.

3. **Acceder a la Aplicación**:
   - Frontend: `http://localhost:5173`
   - Backend API: `https://localhost:5001` (o el puerto configurado)
   - Documentación API (Swagger): `https://localhost:5001/swagger`

## Características Principales

- Gestión de productos (CRUD, control de stock mínimo)
- Gestión de proveedores
- Registro de compras y ventas
- Historial de transacciones
- Reportes y dashboards
- Interfaz responsiva y moderna

## Estructura del Proyecto

```
InventoryApp/
├── Backend/          # API ASP.NET Core
├── Frontend/         # Aplicación Vue.js
└── README.md         # Este archivo
```

Para más detalles sobre cada parte de la aplicación, consulta los READMEs específicos en las carpetas `Backend` y `Frontend`.
