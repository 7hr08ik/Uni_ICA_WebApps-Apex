using Microsoft.EntityFrameworkCore;

namespace Apex.Catering.Data
{
    public class MenuDbContext : DbContext
    {
        // Use DbSet to create a table for each of the classes in the Data folder
        public DbSet<FoodItem> FoodItems { get; set; } = null!;
        public DbSet<Menu> Menus { get; set; } = null!;
        public DbSet<MenuFoodItem> MenuFoodItems { get; set; } = null!;
        public DbSet<FoodBooking> FoodBookings { get; set; } = null!;

        private string DbPath { get; set; } = string.Empty;

        // Constructor to setup the database path and name
        public MenuDbContext()
        {
            // Get the path to the database file
            var folder = Environment.SpecialFolder.LocalApplicationData; // TODO: Fix this. Should be in mydocuments
            var path = Environment.GetFolderPath(folder);
            DbPath = System.IO.Path.Join(path, "menu.db");
        }

        // OnConfiguring method to specify the SQLite DB engine and the database path
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlite($"Data Source={DbPath}");
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Composite (Compound) key
            builder.Entity< MenuFoodItem > ()
                .HasKey(mfi => new { mfi.MenuId, mfi.FoodItemId });

            // Setup MenuFoodItem Relationship to Menu
            builder.Entity<MenuFoodItem>()
                .HasOne(mfi => mfi.Menu)
                .WithMany(m => m.MenuFoodItems)
                .HasForeignKey(mfi => mfi.MenuId);

            // Setup FoodItem Relationship to MenuFoodItem
            builder.Entity<MenuFoodItem>()
                .HasOne(mfi => mfi.FoodItem)
                .WithMany(fi => fi.MenuFoodItems)
                .HasForeignKey(mfi => mfi.FoodItemId);

            // Insert Seed/Test Data into FoodItem table
            // TDOD: Remove this once tests are made
            builder.Entity<FoodItem>().HasData(
                new FoodItem { FoodItemId = 1, Description = "Chicken Curry", UnitPrice = 5.99f },
                new FoodItem { FoodItemId = 2, Description = "Beef Stew", UnitPrice = 6.99f },
                new FoodItem { FoodItemId = 3, Description = "Vegetable Stir Fry", UnitPrice = 4.99f }
            );
        }

    }
}
