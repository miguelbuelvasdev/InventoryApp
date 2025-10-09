using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Supplier> Suppliers { get; set; } = null!;
        public DbSet<Sale> Sales { get; set; } = null!;
        public DbSet<SaleDetail> SaleDetails { get; set; } = null!;
        public DbSet<Purchase> Purchases { get; set; } = null!;
        public DbSet<PurchaseDetail> PurchaseDetails { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🔹 Asegura compatibilidad con PostgreSQL (Supabase)
            modelBuilder.HasPostgresExtension("uuid-ossp"); // Opcional si usas UUIDs

            // 🔹 Configuración automática de timestamps para todas las entidades que los necesiten.
            // Esto evita tener que configurar cada entidad una por una.
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                // Configura CreatedAt para que la base de datos genere el valor por defecto.
                var createdAtProperty = entityType.FindProperty("CreatedAt");
                if (createdAtProperty != null && createdAtProperty.ClrType == typeof(DateTime))
                {
                    createdAtProperty.SetDefaultValueSql("NOW() AT TIME ZONE 'UTC'");
                }

                // Configura UpdatedAt para que se actualice automáticamente en las modificaciones.
                // Nota: La generación automática en 'UPDATE' es más compleja y a menudo se maneja
                // en la lógica de la aplicación (como en SaveChangesAsync), pero esto es un buen comienzo.
                var updatedAtProperty = entityType.FindProperty("UpdatedAt");
                if (updatedAtProperty != null && updatedAtProperty.ClrType == typeof(DateTime?))
                {
                    // Podrías configurar un trigger en la BD o manejarlo en la lógica de la app.
                }
            }
        }
    }
}
