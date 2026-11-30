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
                new FoodItem { FoodItemId = 00000001, Description = "Delicious cheese pizza", UnitPrice = (float)9.99m },
                new FoodItem { FoodItemId = 00000002, Description = "Juicy beef burger", UnitPrice = (float)7.99m },
                new FoodItem { FoodItemId = 00000003, Description = "Fresh garden salad", UnitPrice = (float)5.99m },
                new FoodItem { FoodItemId = 00000004, Description = "Warm and comforting soup", UnitPrice = (float)4.99m },
                new FoodItem { FoodItemId = 00000005, Description = "Tasty sandwich", UnitPrice = (float)6.99m },
                new FoodItem { FoodItemId = 00000006, Description = "Classic spaghetti pasta", UnitPrice = (float)8.99m },
                new FoodItem { FoodItemId = 00000007, Description = "Grilled steak", UnitPrice = (float)14.99m },
                new FoodItem { FoodItemId = 00000008, Description = "Freshly caught fish", UnitPrice = (float)12.99m },
                new FoodItem { FoodItemId = 00000009, Description = "Decadent chocolate cake", UnitPrice = (float)4.99m },
                new FoodItem { FoodItemId = 00000010, Description = "Refreshing soft drink", UnitPrice = (float)1.99m }
            };
            _context.FoodItems.AddRange(foodItems);
            _context.SaveChanges();

            // Seed the Menus table with test data
            var menus = new List<Menu>
            {
                new Menu { MenuId = 00000001, MenuName = "Pizza" },
                new Menu { MenuId = 00000002, MenuName = "Burgers" },
                new Menu { MenuId = 00000003, MenuName = "Salads" },
                new Menu { MenuId = 00000004, MenuName = "Soups" },
                new Menu { MenuId = 00000005, MenuName = "Sandwiches" },
                new Menu { MenuId = 00000006, MenuName = "Pastas" },
                new Menu { MenuId = 00000007, MenuName = "Steaks" },
                new Menu { MenuId = 00000008, MenuName = "Fishes" },
                new Menu { MenuId = 00000009, MenuName = "Desserts" },
                new Menu { MenuId = 00000010, MenuName = "Drinks" }
            };
            _context.Menus.AddRange(menus);
            _context.SaveChanges();

            // Seed the MenuFoodItems table with test data
            var menuFoodItems = new List<MenuFoodItem>
            {
                new MenuFoodItem { MenuId = 00000001, FoodItemId = 00000001 },
                new MenuFoodItem { MenuId = 00000002, FoodItemId = 00000002 },
                new MenuFoodItem { MenuId = 00000003, FoodItemId = 00000003 },
                new MenuFoodItem { MenuId = 00000004, FoodItemId = 00000004 },
                new MenuFoodItem { MenuId = 00000005, FoodItemId = 00000005 },
                new MenuFoodItem { MenuId = 00000006, FoodItemId = 00000006 },
                new MenuFoodItem { MenuId = 00000007, FoodItemId = 00000007 },
                new MenuFoodItem { MenuId = 00000008, FoodItemId = 00000008 },
                new MenuFoodItem { MenuId = 00000009, FoodItemId = 00000009 },
                new MenuFoodItem { MenuId = 00000010, FoodItemId = 00000010 }
            };
            _context.MenuFoodItems.AddRange(menuFoodItems);
            _context.SaveChanges();

            // Seed the FoodBookings table with test data
            var foodBookings = new List<FoodBooking>
            {
                new FoodBooking { FoodBookingId = 00000001, ClientReferenceId = 00000001, NumberOfGuests = 2, MenuId = 00000001 },
                new FoodBooking { FoodBookingId = 00000002, ClientReferenceId = 00000002, NumberOfGuests = 3, MenuId = 00000002 },
                new FoodBooking { FoodBookingId = 00000003, ClientReferenceId = 00000003, NumberOfGuests = 4, MenuId = 00000003 },
                new FoodBooking { FoodBookingId = 00000004, ClientReferenceId = 00000004, NumberOfGuests = 5, MenuId = 00000004 },
                new FoodBooking { FoodBookingId = 00000005, ClientReferenceId = 00000005, NumberOfGuests = 6, MenuId = 00000005 },
                new FoodBooking { FoodBookingId = 00000006, ClientReferenceId = 00000006, NumberOfGuests = 7, MenuId = 00000006 },
                new FoodBooking { FoodBookingId = 00000007, ClientReferenceId = 00000007, NumberOfGuests = 8, MenuId = 00000007 },
                new FoodBooking { FoodBookingId = 00000008, ClientReferenceId = 00000008, NumberOfGuests = 9, MenuId = 00000008 },
            };
            _context.FoodBookings.AddRange(foodBookings);
            _context.SaveChanges();
        }
    }
}
