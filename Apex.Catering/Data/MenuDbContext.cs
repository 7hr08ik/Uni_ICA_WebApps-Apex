using Microsoft.EntityFrameworkCore;


namespace Apex.Catering.Data
{
    /// <summary>
    /// Provides Entity Framework Core access to menu-related data.
    /// In here we setup that details for the database, and the relationships between the tables
    /// The database is created in the user's Documents folder, and is called [E4491341-Rob-Hickling]ICA-WebApps.db
    /// </summary>
    /// <remarks>Uses a SQLite database stored in the user's Documents folder and configures the composite key
    /// and relationships for menu items.</remarks>
    public class MenuDbContext : DbContext
    {
        // Use DbSet to create a table for each of the classes in the Data folder
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<MenuFoodItem> MenuFoodItems { get; set; }
        public DbSet<FoodBooking> FoodBookings { get; set; }

        private string DbPath { get; set; } = string.Empty;

        // Constructor to setup the database path and name
        public MenuDbContext()
        {
            // Get the path to the database file
            var folder = Environment.SpecialFolder.MyDocuments;
            var path = Environment.GetFolderPath(folder);
            DbPath = System.IO.Path.Join(path, "[E4491341-Rob-Hickling]ICA-WebApps-MenuDB.db");
        }

        // OnConfiguring method to specify the SQLite DB
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlite($"Data Source={DbPath}");
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Composite (Compound) key
            builder.Entity<MenuFoodItem>()
                .HasKey(mfi => new { mfi.MenuId, mfi.FoodItemId });

            // Setup MenuFoodItem Relationship to Menu
            builder.Entity<MenuFoodItem>()
                .HasOne(mfi => mfi.Menu)
                .WithMany(m => m.MenuFoodItems)
                .HasForeignKey(mfi => mfi.MenuId);

            // Setup MenuFoodItem Relationship to FoodItem
            builder.Entity<MenuFoodItem>()
                .HasOne(mfi => mfi.FoodItem)
                .WithMany(fi => fi.MenuFoodItems)
                .HasForeignKey(mfi => mfi.FoodItemId);

        }
    }
}
