namespace Apex.Catering.Data
{
    /// <summary>
    /// Provides test data initialization for the menu database.
    /// </summary>
    /// <remarks>Creates the database if necessary and seeds food items, menus, menu-to-food-item
    /// relationships, and food bookings when no food items exist.</remarks>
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
                // Canapes and starters
                new FoodItem { FoodItemId = 1, Description = "Ham and Cheese Sandwiches", UnitPrice = 5.99f },
                new FoodItem { FoodItemId = 2, Description = "Turkey and Cranberry Wraps", UnitPrice = 6.99f },
                new FoodItem { FoodItemId = 3, Description = "Seasonal Vegetable Tartlets", UnitPrice = 4.99f },
                new FoodItem { FoodItemId = 4, Description = "Smoked Salmon Blinis", UnitPrice = 7.99f },
                new FoodItem { FoodItemId = 5, Description = "Bruschetta Selection", UnitPrice = 5.49f },
                new FoodItem { FoodItemId = 6, Description = "Prawn Cocktail Cups", UnitPrice = 8.49f },

                // Main courses
                new FoodItem { FoodItemId = 7, Description = "Chicken Tikka Masala", UnitPrice = 10.99f },
                new FoodItem { FoodItemId = 8, Description = "Lamb Rogan Josh", UnitPrice = 11.99f },
                new FoodItem { FoodItemId = 9, Description = "Vegetable Biryani", UnitPrice = 9.49f },
                new FoodItem { FoodItemId = 10, Description = "Herb-Crusted Salmon", UnitPrice = 12.99f },
                new FoodItem { FoodItemId = 11, Description = "Roasted Chicken Breast", UnitPrice = 10.49f },
                new FoodItem { FoodItemId = 12, Description = "Slow-Cooked BBQ Pulled Pork", UnitPrice = 11.49f },
                new FoodItem { FoodItemId = 13, Description = "Beef Lasagne", UnitPrice = 9.99f },
                new FoodItem { FoodItemId = 14, Description = "Mushroom and Spinach Lasagne", UnitPrice = 8.99f },
                new FoodItem { FoodItemId = 15, Description = "Wild Mushroom Risotto", UnitPrice = 9.49f },
                new FoodItem { FoodItemId = 16, Description = "Vegetable Pasta Primavera", UnitPrice = 8.49f },

                // Side dishes
                new FoodItem { FoodItemId = 17, Description = "Rosemary Roast Potatoes", UnitPrice = 3.49f },
                new FoodItem { FoodItemId = 18, Description = "Seasonal Green Salad", UnitPrice = 3.99f },
                new FoodItem { FoodItemId = 19, Description = "Mediterranean Couscous", UnitPrice = 4.49f },
                new FoodItem { FoodItemId = 20, Description = "Buttered Seasonal Vegetables", UnitPrice = 3.99f },
                new FoodItem { FoodItemId = 21, Description = "Garlic and Herb Bread", UnitPrice = 2.99f },
                new FoodItem { FoodItemId = 22, Description = "Basmati Rice", UnitPrice = 2.99f },

                // Desserts
                new FoodItem { FoodItemId = 23, Description = "Chocolate Fudge Cake", UnitPrice = 4.99f },
                new FoodItem { FoodItemId = 24, Description = "New York Cheesecake", UnitPrice = 5.49f },
                new FoodItem { FoodItemId = 25, Description = "Seasonal Fruit Platter", UnitPrice = 4.49f },
                new FoodItem { FoodItemId = 26, Description = "Mini Lemon Tarts", UnitPrice = 4.49f },
                new FoodItem { FoodItemId = 27, Description = "Chocolate Brownie Bites", UnitPrice = 3.99f },
                new FoodItem { FoodItemId = 28, Description = "Fresh Berry Pavlova", UnitPrice = 5.99f },
                new FoodItem { FoodItemId = 29, Description = "Vanilla Ice Cream", UnitPrice = 3.49f },

                // Hot and cold drinks
                new FoodItem { FoodItemId = 30, Description = "Tea and Coffee Station", UnitPrice = 2.99f },
                new FoodItem { FoodItemId = 31, Description = "Fresh Orange Juice", UnitPrice = 2.49f },
                new FoodItem { FoodItemId = 32, Description = "Sparkling Water", UnitPrice = 1.99f },
                new FoodItem { FoodItemId = 33, Description = "Still Water", UnitPrice = 1.49f },
                new FoodItem { FoodItemId = 34, Description = "Homemade Lemonade", UnitPrice = 2.49f },
                new FoodItem { FoodItemId = 35, Description = "Elderflower Spritzer", UnitPrice = 3.49f },

                // Canape and dietary alternatives
                new FoodItem { FoodItemId = 36, Description = "Mini Vegetable Samosas", UnitPrice = 4.99f },
                new FoodItem { FoodItemId = 37, Description = "Gluten-Free Sandwich Platter", UnitPrice = 6.99f },
                new FoodItem { FoodItemId = 38, Description = "Vegan Falafel Platter", UnitPrice = 7.49f },
                new FoodItem { FoodItemId = 39, Description = "Vegan Coconut Curry", UnitPrice = 9.49f },
                new FoodItem { FoodItemId = 40, Description = "Vegan Chocolate Mousse", UnitPrice = 4.99f },

                // Additional event catering options
                new FoodItem { FoodItemId = 41, Description = "Roast Beef with Yorkshire Pudding", UnitPrice = 13.99f },
                new FoodItem { FoodItemId = 42, Description = "Traditional Sunday Roast Chicken", UnitPrice = 12.49f },
                new FoodItem { FoodItemId = 43, Description = "Homemade Gravy", UnitPrice = 1.99f },
                new FoodItem { FoodItemId = 44, Description = "Scones with Cream and Jam", UnitPrice = 5.49f },
                new FoodItem { FoodItemId = 45, Description = "Afternoon Tea Finger Sandwiches", UnitPrice = 6.99f },
                new FoodItem { FoodItemId = 46, Description = "Luxury Tea Selection", UnitPrice = 3.49f },
                new FoodItem { FoodItemId = 47, Description = "Continental Breakfast Pastries", UnitPrice = 4.99f },
                new FoodItem { FoodItemId = 48, Description = "Fresh Fruit and Yogurt", UnitPrice = 4.49f },
                new FoodItem { FoodItemId = 49, Description = "Mini Sausage Rolls", UnitPrice = 4.99f },
                new FoodItem { FoodItemId = 50, Description = "Assorted Reception Canapes", UnitPrice = 7.99f },
                };
            _context.FoodItems.AddRange(foodItems);
            _context.SaveChanges();

            // Seed the Menus table with test data
            var menus = new List<Menu>
            {
                new Menu { MenuId = 1, MenuName = "Classic Wedding Buffet" },
                new Menu { MenuId = 2, MenuName = "Corporate Conference Lunch" },
                new Menu { MenuId = 3, MenuName = "Informal Party Buffet" },
                new Menu { MenuId = 4, MenuName = "Indian Celebration Menu" },
                new Menu { MenuId = 5, MenuName = "Traditional Sunday Lunch" },
                new Menu { MenuId = 6, MenuName = "Afternoon Tea" },
                new Menu { MenuId = 7, MenuName = "Continental Breakfast" },
                new Menu { MenuId = 8, MenuName = "Vegan and Vegetarian Buffet" },
                new Menu { MenuId = 9, MenuName = "Drinks and Canapes Reception" },
                new Menu { MenuId = 10, MenuName = "Christmas Celebration Buffet" },
            };
            _context.Menus.AddRange(menus);
            _context.SaveChanges();

            // Seed the MenuFoodItems table with test data
            var menuFoodItems = new List<MenuFoodItem>
            {
                // Classic Wedding Buffet
                new MenuFoodItem { MenuId = 1, FoodItemId = 3 },
                new MenuFoodItem { MenuId = 1, FoodItemId = 10 },
                new MenuFoodItem { MenuId = 1, FoodItemId = 13 },
                new MenuFoodItem { MenuId = 1, FoodItemId = 23 },

                // Corporate Conference Lunch
                new MenuFoodItem { MenuId = 2, FoodItemId = 1 },
                new MenuFoodItem { MenuId = 2, FoodItemId = 2 },
                new MenuFoodItem { MenuId = 2, FoodItemId = 14 },
                new MenuFoodItem { MenuId = 2, FoodItemId = 24 },

                // Informal Party Buffet
                new MenuFoodItem { MenuId = 3, FoodItemId = 11 },
                new MenuFoodItem { MenuId = 3, FoodItemId = 12 },
                new MenuFoodItem { MenuId = 3, FoodItemId = 15 },
                new MenuFoodItem { MenuId = 3, FoodItemId = 25 },

                // Indian Celebration Menu
                new MenuFoodItem { MenuId = 4, FoodItemId = 7 },
                new MenuFoodItem { MenuId = 4, FoodItemId = 8 },
                new MenuFoodItem { MenuId = 4, FoodItemId = 9 },
                new MenuFoodItem { MenuId = 4, FoodItemId = 18 },

                // Traditional Sunday Lunch
                new MenuFoodItem { MenuId = 5, FoodItemId = 41 },
                new MenuFoodItem { MenuId = 5, FoodItemId = 42 },
                new MenuFoodItem { MenuId = 5, FoodItemId = 17 },
                new MenuFoodItem { MenuId = 5, FoodItemId = 20 },
                new MenuFoodItem { MenuId = 5, FoodItemId = 43 },

                // Afternoon Tea
                new MenuFoodItem { MenuId = 6, FoodItemId = 3 },
                new MenuFoodItem { MenuId = 6, FoodItemId = 44 },
                new MenuFoodItem { MenuId = 6, FoodItemId = 45 },
                new MenuFoodItem { MenuId = 6, FoodItemId = 46 },
                new MenuFoodItem { MenuId = 6, FoodItemId = 28 },

                // Continental Breakfast
                new MenuFoodItem { MenuId = 7, FoodItemId = 47 },
                new MenuFoodItem { MenuId = 7, FoodItemId = 48 },
                new MenuFoodItem { MenuId = 7, FoodItemId = 30 },
                new MenuFoodItem { MenuId = 7, FoodItemId = 31 },
                new MenuFoodItem { MenuId = 7, FoodItemId = 33 },

                // Vegan and Vegetarian Buffet
                new MenuFoodItem { MenuId = 8, FoodItemId = 9 },
                new MenuFoodItem { MenuId = 8, FoodItemId = 15 },
                new MenuFoodItem { MenuId = 8, FoodItemId = 19 },
                new MenuFoodItem { MenuId = 8, FoodItemId = 38 },
                new MenuFoodItem { MenuId = 8, FoodItemId = 39 },
                new MenuFoodItem { MenuId = 8, FoodItemId = 40 },

                // Drinks and Canapes Reception
                new MenuFoodItem { MenuId = 9, FoodItemId = 4 },
                new MenuFoodItem { MenuId = 9, FoodItemId = 49 },
                new MenuFoodItem { MenuId = 9, FoodItemId = 50 },
                new MenuFoodItem { MenuId = 9, FoodItemId = 34 },
                new MenuFoodItem { MenuId = 9, FoodItemId = 35 },

                // Christmas Celebration Buffet
                new MenuFoodItem { MenuId = 10, FoodItemId = 2 },
                new MenuFoodItem { MenuId = 10, FoodItemId = 41 },
                new MenuFoodItem { MenuId = 10, FoodItemId = 17 },
                new MenuFoodItem { MenuId = 10, FoodItemId = 23 },
                new MenuFoodItem { MenuId = 10, FoodItemId = 31 },
            };
            _context.MenuFoodItems.AddRange(menuFoodItems);
            _context.SaveChanges();

            // Seed the FoodBookings table with test data
            var foodBookings = new List<FoodBooking>
            {
                // ClientReferenceId values represent event IDs from the events service.
                new FoodBooking { FoodBookingId = 1, ClientReferenceId = 1001, NumberOfGuests = 120, MenuId = 1 },
                new FoodBooking { FoodBookingId = 2, ClientReferenceId = 1002, NumberOfGuests = 45, MenuId = 2 },
                new FoodBooking { FoodBookingId = 3, ClientReferenceId = 1003, NumberOfGuests = 80, MenuId = 3 },
                new FoodBooking { FoodBookingId = 4, ClientReferenceId = 1004, NumberOfGuests = 60, MenuId = 4 },
                new FoodBooking { FoodBookingId = 5, ClientReferenceId = 1005, NumberOfGuests = 30, MenuId = 2 },
                new FoodBooking { FoodBookingId = 6, ClientReferenceId = 1006, NumberOfGuests = 75, MenuId = 5 },
                new FoodBooking { FoodBookingId = 7, ClientReferenceId = 1007, NumberOfGuests = 24, MenuId = 6 },
                new FoodBooking { FoodBookingId = 8, ClientReferenceId = 1008, NumberOfGuests = 50, MenuId = 7 },
                new FoodBooking { FoodBookingId = 9, ClientReferenceId = 1009, NumberOfGuests = 90, MenuId = 8 },
                new FoodBooking { FoodBookingId = 10, ClientReferenceId = 1010, NumberOfGuests = 110, MenuId = 9 },
                new FoodBooking { FoodBookingId = 11, ClientReferenceId = 1011, NumberOfGuests = 85, MenuId = 10 },
            };
            _context.FoodBookings.AddRange(foodBookings);
            _context.SaveChanges();
        }
    }
}
