# Configuración de Supabase para InventoryApp

## Pasos para configurar la base de datos en Supabase

1. **Crear un proyecto en Supabase:**
   - Ve a [supabase.com](https://supabase.com) y crea una cuenta si no tienes una.
   - Crea un nuevo proyecto.
   - Espera a que el proyecto se configure.

2. **Obtener la contraseña de la base de datos:**
   - En el dashboard de Supabase, ve a Settings > Database.
   - Copia la contraseña (Password).

3. **Configurar la aplicación:**
   - Crea o edita el archivo `.env` en la carpeta `Backend` con:
     ```
     SUPABASE_PASSWORD=tu_contraseña_real
     ```
     Reemplaza `tu_contraseña_real` con tu contraseña real de Supabase.
   - Alternativamente, establece la variable de entorno `SUPABASE_PASSWORD` en tu sistema.

4. **Aplicar migraciones:**
   - Abre una terminal en la carpeta `Backend`.
   - Ejecuta `dotnet ef database update` para aplicar las migraciones a Supabase.

5. **Ejecutar la aplicación:**
   - Ejecuta `dotnet run` o usa el debugger en Visual Studio.
   - La aplicación debería conectarse a Supabase.

## Notas
- Asegúrate de que tu red permita conexiones a Supabase (posiblemente habilita IPv4 si hay problemas con IPv6).
- Las migraciones están diseñadas para PostgreSQL, compatible con Supabase.
- Si encuentras errores de conexión, verifica la contraseña y la configuración de red.
