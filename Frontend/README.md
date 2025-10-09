# Frontend - InventoryApp

Este es el frontend de la aplicación InventoryApp, una aplicación de una sola página (SPA) desarrollada en Vue.js 3 que proporciona una interfaz de usuario intuitiva para gestionar inventario, productos, proveedores, compras y ventas.

## Descripción

La aplicación frontend se conecta a la API backend para realizar operaciones CRUD en productos, proveedores, compras y ventas. Incluye dashboards, formularios, tablas de datos y navegación responsiva, todo construido con componentes reutilizables.

## Tecnologías Utilizadas

- **Vue.js 3**: Framework progresivo para construir interfaces de usuario.
- **Vite**: Herramienta de construcción rápida para desarrollo moderno.
- **Pinia**: Librería de manejo de estado para Vue.js.
- **Vue Router**: Enrutador oficial para Vue.js.
- **TailwindCSS**: Framework CSS utilitario para diseño responsivo.
- **Axios**: Cliente HTTP para realizar solicitudes a la API backend.
- **Heroicons**: Conjunto de iconos SVG para Vue.js.

## Prerrequisitos

- [Node.js](https://nodejs.org/) (versión 16 o superior)
- npm (viene incluido con Node.js)

## Configuración e Instalación

1. **Clona el repositorio** y navega a la carpeta `Frontend`.

2. **Instala las dependencias**:
   ```
   npm install
   ```

3. **Configura la URL de la API**:
   - Verifica el archivo `src/services/api.js` para asegurarte de que la `baseURL` apunte al backend correcto (por defecto `https://localhost:5001`).

## Cómo Ejecutar

1. **Modo desarrollo**:
   ```
   npm run dev
   ```
   - La aplicación estará disponible en `http://localhost:5173`.
   - Incluye hot-reload para desarrollo rápido.

2. **Construir para producción**:
   ```
   npm run build
   ```
   - Los archivos optimizados se generarán en la carpeta `dist`.

3. **Vista previa de producción**:
   ```
   npm run preview
   ```
   - Sirve la versión de producción localmente para pruebas.

## Estructura del Proyecto

```
Frontend/
├── public/               # Archivos estáticos (favicon, etc.)
├── src/
│   ├── assets/           # Recursos estáticos (imágenes, estilos globales)
│   ├── components/       # Componentes reutilizables (Navbar, DataTable, etc.)
│   ├── router/           # Configuración de rutas de Vue Router
│   ├── services/         # Servicios para llamadas a la API (Axios)
│   ├── stores/           # Tiendas de Pinia para manejo de estado
│   ├── views/            # Vistas principales (páginas de la aplicación)
│   ├── App.vue           # Componente raíz de la aplicación
│   └── main.js           # Punto de entrada de la aplicación
├── index.html            # Plantilla HTML principal
├── package.json          # Dependencias y scripts
├── vite.config.js        # Configuración de Vite
├── tailwind.config.js    # Configuración de TailwindCSS
└── postcss.config.js     # Configuración de PostCSS
```

## Rutas Principales

La aplicación incluye las siguientes vistas principales:

- **/**: Página de inicio (HomeView)
- **/inventory**: Gestión de inventario (InventoryView)
- **/suppliers**: Gestión de proveedores (SuppliersView)
- **/purchases**: Registro de compras (PurchasesView)
- **/sales**: Registro de ventas (SalesView)
- **/purchase-history**: Historial de compras (PurchaseHistoryView)
- **/sales-history**: Historial de ventas (SalesHistoryView)

## Comunicación con el Backend

- El frontend utiliza Axios para realizar solicitudes HTTP a la API backend.
- La configuración de la API se encuentra en `src/services/api.js`.
- Asegúrate de que el backend esté ejecutándose y que CORS esté configurado correctamente para permitir solicitudes desde `http://localhost:5173`.

## Componentes Principales

- **Navbar**: Navegación principal de la aplicación.
- **DataTable**: Tabla reutilizable para mostrar listas de datos.
- **DashboardCard**: Tarjetas para dashboards y métricas.
- **Modal**: Componente modal reutilizable.
- **ErrorAlert**: Mostrar mensajes de error.
- **LoadingSpinner**: Indicador de carga.
- **AppButton**: Botón personalizado.
- **NumberInput**: Campo de entrada numérico.

## Manejo de Estado

- Utiliza Pinia para el manejo global de estado.
- Las tiendas principales se encuentran en `src/stores/`.

## Estilos

- **TailwindCSS**: Para estilos utilitarios y diseño responsivo.
- Estilos globales en `src/style.css`.
- Configuración de Tailwind en `tailwind.config.js`.

## Notas Adicionales

- La aplicación está optimizada para ser responsiva y funcionar en dispositivos móviles.
- En desarrollo, Vite proporciona hot-reload para una experiencia de desarrollo fluida.
- Asegúrate de que el backend esté ejecutándose antes de usar el frontend, ya que todas las operaciones dependen de la API.

Para más información sobre Vue.js, consulta la [documentación oficial](https://vuejs.org/).
