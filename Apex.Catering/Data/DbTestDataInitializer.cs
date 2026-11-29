namespace Apex.Catering.Data
{
    public class DbTestDataInitializer
    {
        private readonly MenuDbContext _context;

        public DbTestDataInitializer(MenuDbContext context)
        {
            _context = context;
        }

        public void Initialize()
        {
            // Ensure the database is created
            _context.Database.EnsureCreated();

            // Check if there are any existing records in the FoodItems table
            if (_context.FoodItems.Any())
            {
                return; // Database has been seeded
            }

            // Seed the FoodItems table with test data
            var foodItems = new List<FoodItem>
            {
                new FoodItem { FoodItemId = "FI_Pizza_001", Description = "Delicious cheese pizza", UnitPrice = 9.99m },
                new FoodItem { FoodItemId = "FI_Burger_001", Description = "Juicy beef burger", UnitPrice = 7.99m },
                new FoodItem { FoodItemId = "FI_Salad_001", Description = "Fresh garden salad", UnitPrice = 5.99m },
                new FoodItem { FoodItemId = "FI_Soup_001", Description = "Warm and comforting soup", UnitPrice = 4.99m },
                new FoodItem { FoodItemId = "FI_Sandwich_001", Description = "Tasty sandwich", UnitPrice = 6.99m },
                new FoodItem { FoodItemId = "FI_Pasta_001", Description = "Classic spaghetti pasta", UnitPrice = 8.99m },
                new FoodItem { FoodItemId = "FI_Steak_001", Description = "Grilled steak", UnitPrice = 14.99m },
                new FoodItem { FoodItemId = "FI_Fish_001", Description = "Freshly caught fish", UnitPrice = 12.99m },
                new FoodItem { FoodItemId = "FI_Dessert_001", Description = "Decadent chocolate cake", UnitPrice = 4.99m },
                new FoodItem { FoodItemId = "FI_Drink_001", Description = "Refreshing soft drink", UnitPrice = 1.99m }
            };
            _context.FoodItems.AddRange(foodItems);
            _context.SaveChanges();

            // Seed the Menus table with test data
            var menus = new List<Menu>
            {
                new Menu { MenuId = "M_Pizza_001", MenuName = "Pizza" },
                new Menu { MenuId = "M_Burger_001", MenuName = "Burgers" },
                new Menu { MenuId = "M_Salad_001", MenuName = "Salads" },
                new Menu { MenuId = "M_Soup_001", MenuName = "Soups" },
                new Menu { MenuId = "M_Sandwich_001", MenuName = "Sandwiches" },
                new Menu { MenuId = "M_Pasta_001", MenuName = "Pastas" },
                new Menu { MenuId = "M_Steak_001", MenuName = "Steaks" },
                new Menu { MenuId = "M_Fish_001", MenuName = "Fishes" },
                new Menu { MenuId = "M_Dessert_001", MenuName = "Desserts" },
                new Menu { MenuId = "M_Drink_001", MenuName = "Drinks" }
            };
            _context.Menus.AddRange(menus);
            _context.SaveChanges();

            // Seed the MenuFoodItems table with test data
            var menuFoodItems = new List<MenuFoodItem>
            {
                new MenuFoodItem { MenuId = "M_Pizza_001", FoodItemId = "FI_Pizza_001" },
                new MenuFoodItem { MenuId = "M_Burger_001", FoodItemId = "FI_Burger_001" },
                new MenuFoodItem { MenuId = "M_Salad_001", FoodItemId = "FI_Salad_001" },
                new MenuFoodItem { MenuId = "M_Soup_001", FoodItemId = "FI_Soup_001" },
                new MenuFoodItem { MenuId = "M_Sandwich_001", FoodItemId = "FI_Sandwich_001" },
                new MenuFoodItem { MenuId = "M_Pasta_001", FoodItemId = "FI_Pasta_001" },
                new MenuFoodItem { MenuId = "M_Steak_001", FoodItemId = "FI_Steak_001" },
                new MenuFoodItem { MenuId = "M_Fish_001", FoodItemId = "FI_Fish_001" },
                new MenuFoodItem { MenuId = "M_Dessert_001", FoodItemId = "FI_Dessert_001" },
                new MenuFoodItem { MenuId = "M_Drink_001", FoodItemId = "FI_Drink_001" }
            };
            _context.MenuFoodItems.AddRange(menuFoodItems);
            _context.SaveChanges();

            // Seed the FoodBookings table with test data
            var foodBookings = new List<FoodBooking>
            {
                new FoodBooking { FoodBookingId = "FB_001", FoodItemId = "FI_Pizza_001", Quantity = 2, BookingDate = DateTime.Now },
                new FoodBooking { FoodBookingId = "FB_002", FoodItemId = "FI_Burger_001", Quantity = 1, BookingDate = DateTime.Now },
                new FoodBooking { FoodBookingId = "FB_003", FoodItemId = "FI_Salad_001", Quantity = 3, BookingDate = DateTime.Now }
            };
            _context.FoodBookings.AddRange(foodBookings);
            _context.SaveChanges();
        }
    }
}
