namespace Apex.Events.Data
{
    /// <summary>
    /// Initializes the events database with test data.
    /// </summary>
    /// <remarks>Creates the database if necessary and populates it with events, guests, bookings, staff, and
    /// staffing assignments when no events exist.</remarks>
    public class DbTestDataInitializer
    {
        private readonly EventsDbContext _context;

        public DbTestDataInitializer(EventsDbContext context)
        {
            _context = context;
        }

        public void Initialize()
        {
            // Ensure the database is created
            if (_context.Events.Any())
            {
                return;
            }

            // Add test data for events, guests, guest bookings, staff, and staffings
            var events = new List<Event>
            {
                new Event { EventId = 1, Title = "Hawthorne & Ellis Wedding", EventDate = new DateTime(2027, 2, 18), EventTypeId = "WED", ReservationReference = "CRKHL20270218", VenueCode = "CRKHL", IsCancelled = false },
                new Event { EventId = 2, Title = "Northern Lights Conference", EventDate = new DateTime(2027, 2, 17), EventTypeId = "CON", ReservationReference = "TNDMR20270217", VenueCode = "TNDMR", IsCancelled = false },
                new Event { EventId = 3, Title = "Summer Sounds Festival", EventDate = new DateTime(2027, 3, 1), EventTypeId = "CON", ReservationReference = "CRKHL20270301", VenueCode = "CRKHL", IsCancelled = false },
                new Event { EventId = 4, Title = "Mia's 30th Birthday", EventDate = new DateTime(2027, 2, 12), EventTypeId = "PTY", ReservationReference = "FDLCK20270212", VenueCode = "FDLCK", IsCancelled = false },
                new Event { EventId = 5, Title = "Apex Partners Breakfast", EventDate = new DateTime(2027, 2, 20), EventTypeId = "MET", ReservationReference = "TNDMR20270220", VenueCode = "TNDMR", IsCancelled = false },
                new Event { EventId = 6, Title = "Autumn Charity Gala", EventDate = new DateTime(2027, 3, 13), EventTypeId = "PTY", ReservationReference = "FDLCK20270313", VenueCode = "FDLCK", IsCancelled = false },
                new Event { EventId = 7, Title = "Winter Makers Market", EventDate = new DateTime(2027, 4, 8), EventTypeId = "CON", ReservationReference = "TNDMR20270408", VenueCode = "TNDMR", IsCancelled = false },
                new Event { EventId = 8, Title = "Harper Family Reunion", EventDate = new DateTime(2027, 4, 12), EventTypeId = "PTY", ReservationReference = "FDLCK20270412", VenueCode = "FDLCK", IsCancelled = false },
                new Event { EventId = 9, Title = "Tech Leaders Summit", EventDate = new DateTime(2027, 5, 6), EventTypeId = "CON", ReservationReference = "TNDMR20270506", VenueCode = "TNDMR", IsCancelled = false },
                new Event { EventId = 10, Title = "Christmas Craft Workshop", EventDate = new DateTime(2027, 5, 11), EventTypeId = "WED", ReservationReference = "CRKHL20270511", VenueCode = "CRKHL", IsCancelled = false }
            };
            _context.Events.AddRange(events);
            _context.SaveChanges();

            var guests = new List<Guest>
            {
                new Guest { GuestId = 1, FirstName = "Amelia", LastName = "Hawthorne", Email = "amelia.hawthorne@example.com", Phone = "07123456001", IsAnonymised = false },
                new Guest { GuestId = 2, FirstName = "Oliver", LastName = "Ellis", Email = "oliver.ellis@example.com", Phone = "07123456002", IsAnonymised = false },
                new Guest { GuestId = 3, FirstName = "Sofia", LastName = "Bennett", Email = "sofia.bennett@example.com", Phone = "07123456003", IsAnonymised = false },
                new Guest { GuestId = 4, FirstName = "Noah", LastName = "Carter", Email = "noah.carter@example.com", Phone = "07123456004", IsAnonymised = false },
                new Guest { GuestId = 5, FirstName = "Mia", LastName = "Foster", Email = "mia.foster@example.com", Phone = "07123456005", IsAnonymised = false },
                new Guest { GuestId = 6, FirstName = "Isla", LastName = "Morgan", Email = "isla.morgan@example.com", Phone = "07123456006", IsAnonymised = false },
                new Guest { GuestId = 7, FirstName = "George", LastName = "Turner", Email = "george.turner@example.com", Phone = "07123456007", IsAnonymised = false },
                new Guest { GuestId = 8, FirstName = "Ava", LastName = "Collins", Email = "ava.collins@example.com", Phone = "07123456008", IsAnonymised = false },
                new Guest { GuestId = 9, FirstName = "Arthur", LastName = "Reed", Email = "arthur.reed@example.com", Phone = "07123456009", IsAnonymised = false },
                new Guest { GuestId = 10, FirstName = "Emily", LastName = "Bailey", Email = "emily.bailey@example.com", Phone = "07123456010", IsAnonymised = false },
                new Guest { GuestId = 11, FirstName = "Harry", LastName = "Cooper", Email = "harry.cooper@example.com", Phone = "07123456011", IsAnonymised = false },
                new Guest { GuestId = 12, FirstName = "Grace", LastName = "Ward", Email = "grace.ward@example.com", Phone = "07123456012", IsAnonymised = false },
                new Guest { GuestId = 13, FirstName = "Jack", LastName = "Murphy", Email = "jack.murphy@example.com", Phone = "07123456013", IsAnonymised = false },
                new Guest { GuestId = 14, FirstName = "Evie", LastName = "Price", Email = "evie.price@example.com", Phone = "07123456014", IsAnonymised = false },
                new Guest { GuestId = 15, FirstName = "Leo", LastName = "Bell", Email = "leo.bell@example.com", Phone = "07123456015", IsAnonymised = false },
                new Guest { GuestId = 16, FirstName = "Poppy", LastName = "Wood", Email = "poppy.wood@example.com", Phone = "07123456016", IsAnonymised = false },
                new Guest { GuestId = 17, FirstName = "Charlie", LastName = "Hill", Email = "charlie.hill@example.com", Phone = "07123456017", IsAnonymised = false },
                new Guest { GuestId = 18, FirstName = "Ella", LastName = "Watson", Email = "ella.watson@example.com", Phone = "07123456018", IsAnonymised = false },
                new Guest { GuestId = 19, FirstName = "Henry", LastName = "Gray", Email = "henry.gray@example.com", Phone = "07123456019", IsAnonymised = false },
                new Guest { GuestId = 20, FirstName = "Lily", LastName = "Adams", Email = "lily.adams@example.com", Phone = "07123456020", IsAnonymised = false },
                new Guest { GuestId = 21, FirstName = "Oscar", LastName = "Baker", Email = "oscar.baker@example.com", Phone = "07123456021", IsAnonymised = false },
                new Guest { GuestId = 22, FirstName = "Freddie", LastName = "Clark", Email = "freddie.clark@example.com", Phone = "07123456022", IsAnonymised = false },
                new Guest { GuestId = 23, FirstName = "Isabella", LastName = "Davies", Email = "isabella.davies@example.com", Phone = "07123456023", IsAnonymised = false },
                new Guest { GuestId = 24, FirstName = "Archie", LastName = "Edwards", Email = "archie.edwards@example.com", Phone = "07123456024", IsAnonymised = false },
                new Guest { GuestId = 25, FirstName = "Florence", LastName = "Fisher", Email = "florence.fisher@example.com", Phone = "07123456025", IsAnonymised = false },
                new Guest { GuestId = 26, FirstName = "Theo", LastName = "Green", Email = "theo.green@example.com", Phone = "07123456026", IsAnonymised = false },
                new Guest { GuestId = 27, FirstName = "Rosie", LastName = "Hall", Email = "rosie.hall@example.com", Phone = "07123456027", IsAnonymised = false },
                new Guest { GuestId = 28, FirstName = "Teddy", LastName = "Harris", Email = "teddy.harris@example.com", Phone = "07123456028", IsAnonymised = false },
                new Guest { GuestId = 29, FirstName = "Daisy", LastName = "Jackson", Email = "daisy.jackson@example.com", Phone = "07123456029", IsAnonymised = false },
                new Guest { GuestId = 30, FirstName = "Arthur", LastName = "King", Email = "arthur.king@example.com", Phone = "07123456030", IsAnonymised = false },
                new Guest { GuestId = 31, FirstName = "Alice", LastName = "Lewis", Email = "alice.lewis@example.com", Phone = "07123456031", IsAnonymised = false },
                new Guest { GuestId = 32, FirstName = "Henry", LastName = "Martin", Email = "henry.martin@example.com", Phone = "07123456032", IsAnonymised = false },
                new Guest { GuestId = 33, FirstName = "Mary", LastName = "Nelson", Email = "mary.nelson@example.com", Phone = "07123456033", IsAnonymised = false },
                new Guest { GuestId = 34, FirstName = "William", LastName = "Owen", Email = "william.owen@example.com", Phone = "07123456034", IsAnonymised = false },
                new Guest { GuestId = 35, FirstName = "Esme", LastName = "Parker", Email = "esme.parker@example.com", Phone = "07123456035", IsAnonymised = false },
                new Guest { GuestId = 36, FirstName = "James", LastName = "Quinn", Email = "james.quinn@example.com", Phone = "07123456036", IsAnonymised = false },
                new Guest { GuestId = 37, FirstName = "Matilda", LastName = "Roberts", Email = "matilda.roberts@example.com", Phone = "07123456037", IsAnonymised = false },
                new Guest { GuestId = 38, FirstName = "Thomas", LastName = "Scott", Email = "thomas.scott@example.com", Phone = "07123456038", IsAnonymised = false },
                new Guest { GuestId = 39, FirstName = "Sophie", LastName = "Taylor", Email = "sophie.taylor@example.com", Phone = "07123456039", IsAnonymised = false },
                new Guest { GuestId = 40, FirstName = "Edward", LastName = "Thomas", Email = "edward.thomas@example.com", Phone = "07123456040", IsAnonymised = false },
                new Guest { GuestId = 41, FirstName = "Chloe", LastName = "Thompson", Email = "chloe.thompson@example.com", Phone = "07123456041", IsAnonymised = false },
                new Guest { GuestId = 42, FirstName = "James", LastName = "Walker", Email = "james.walker@example.com", Phone = "07123456042", IsAnonymised = false },
                new Guest { GuestId = 43, FirstName = "Freya", LastName = "White", Email = "freya.white@example.com", Phone = "07123456043", IsAnonymised = false },
                new Guest { GuestId = 44, FirstName = "William", LastName = "Wilkinson", Email = "william.wilkinson@example.com", Phone = "07123456044", IsAnonymised = false },
                new Guest { GuestId = 45, FirstName = "Evelyn", LastName = "Wilson", Email = "evelyn.wilson@example.com", Phone = "07123456045", IsAnonymised = false },
                new Guest { GuestId = 46, FirstName = "Daniel", LastName = "Young", Email = "daniel.young@example.com", Phone = "07123456046", IsAnonymised = false },
                new Guest { GuestId = 47, FirstName = "Jane", LastName = "Doe_", Email = null, Phone = null, IsAnonymised = true },
                new Guest { GuestId = 48, FirstName = "John", LastName = "Smith_", Email = null, Phone = null, IsAnonymised = true },
                new Guest { GuestId = 49, FirstName = "Alice", LastName = "Johnson_", Email = null, Phone = null, IsAnonymised = true },
                new Guest { GuestId = 50, FirstName = "Robert", LastName = "Brown_", Email = null, Phone = null, IsAnonymised = true }
            };
            _context.Guests.AddRange(guests);
            _context.SaveChanges();

            var guestBookings = new List<GuestBooking>
            {
                new GuestBooking { EventId = 1, GuestId = 1, IsAttending = true },
                new GuestBooking { EventId = 1, GuestId = 2, IsAttending = true },
                new GuestBooking { EventId = 1, GuestId = 3, IsAttending = false },
                new GuestBooking { EventId = 1, GuestId = 4, IsAttending = true },
                new GuestBooking { EventId = 1, GuestId = 5, IsAttending = true },
                new GuestBooking { EventId = 2, GuestId = 6, IsAttending = true },
                new GuestBooking { EventId = 2, GuestId = 7, IsAttending = false },
                new GuestBooking { EventId = 2, GuestId = 8, IsAttending = true },
                new GuestBooking { EventId = 2, GuestId = 9, IsAttending = true },
                new GuestBooking { EventId = 2, GuestId = 10, IsAttending = true },
                new GuestBooking { EventId = 3, GuestId = 11, IsAttending = true },
                new GuestBooking { EventId = 3, GuestId = 12, IsAttending = true },
                new GuestBooking { EventId = 3, GuestId = 13, IsAttending = false },
                new GuestBooking { EventId = 3, GuestId = 14, IsAttending = true },
                new GuestBooking { EventId = 3, GuestId = 15, IsAttending = true },
                new GuestBooking { EventId = 4, GuestId = 16, IsAttending = true },
                new GuestBooking { EventId = 4, GuestId = 17, IsAttending = true },
                new GuestBooking { EventId = 4, GuestId = 18, IsAttending = false },
                new GuestBooking { EventId = 4, GuestId = 19, IsAttending = true },
                new GuestBooking { EventId = 4, GuestId = 20, IsAttending = true },
                new GuestBooking { EventId = 5, GuestId = 21, IsAttending = true },
                new GuestBooking { EventId = 5, GuestId = 22, IsAttending = false },
                new GuestBooking { EventId = 5, GuestId = 23, IsAttending = true },
                new GuestBooking { EventId = 5, GuestId = 24, IsAttending = true },
                new GuestBooking { EventId = 5, GuestId = 25, IsAttending = true },
                new GuestBooking { EventId = 6, GuestId = 26, IsAttending = true },
                new GuestBooking { EventId = 6, GuestId = 27, IsAttending = true },
                new GuestBooking { EventId = 6, GuestId = 28, IsAttending = false },
                new GuestBooking { EventId = 6, GuestId = 29, IsAttending = true },
                new GuestBooking { EventId = 6, GuestId = 30, IsAttending = true },
                new GuestBooking { EventId = 7, GuestId = 31, IsAttending = true },
                new GuestBooking { EventId = 7, GuestId = 32, IsAttending = true },
                new GuestBooking { EventId = 7, GuestId = 33, IsAttending = false },
                new GuestBooking { EventId = 7, GuestId = 34, IsAttending = true },
                new GuestBooking { EventId = 7, GuestId = 35, IsAttending = true },
                new GuestBooking { EventId = 8, GuestId = 36, IsAttending = true },
                new GuestBooking { EventId = 8, GuestId = 37, IsAttending = true },
                new GuestBooking { EventId = 8, GuestId = 38, IsAttending = false },
                new GuestBooking { EventId = 8, GuestId = 39, IsAttending = true },
                new GuestBooking { EventId = 8, GuestId = 40, IsAttending = true },
                new GuestBooking { EventId = 9, GuestId = 41, IsAttending = true },
                new GuestBooking { EventId = 9, GuestId = 42, IsAttending = true },
                new GuestBooking { EventId = 9, GuestId = 43, IsAttending = false },
                new GuestBooking { EventId = 9, GuestId = 44, IsAttending = true },
                new GuestBooking { EventId = 9, GuestId = 45, IsAttending = true },
                new GuestBooking { EventId = 10, GuestId = 46, IsAttending = true },
                new GuestBooking { EventId = 10, GuestId = 47, IsAttending = false },
                new GuestBooking { EventId = 10, GuestId = 48, IsAttending = true },
                new GuestBooking { EventId = 10, GuestId = 49, IsAttending = true },
                new GuestBooking { EventId = 10, GuestId = 50, IsAttending = true }
            };
            _context.GuestBookings.AddRange(guestBookings);
            _context.SaveChanges();

            var staffMembers = new List<Staff>
            {
                new Staff { StaffId = 1, FirstName = "Daniel", LastName = "Brooks", Email = "daniel.brooks@apexevents.example.com", Phone = "07234567001", Role = "Event Manager", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 2, FirstName = "Hannah", LastName = "Cole", Email = "hannah.cole@apexevents.example.com", Phone = "07234567002", Role = "Event Manager", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 3, FirstName = "Sam", LastName = "Dawson", Email = "sam.dawson@apexevents.example.com", Phone = "07234567003", Role = "Catering Lead", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 4, FirstName = "Ruby", LastName = "Evans", Email = "ruby.evans@apexevents.example.com", Phone = "07234567004", Role = "Catering Assistant", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 5, FirstName = "Theo", LastName = "Fisher", Email = "theo.fisher@apexevents.example.com", Phone = "07234567005", Role = "Security Lead", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 6, FirstName = "Chloe", LastName = "Grant", Email = "chloe.grant@apexevents.example.com", Phone = "07234567006", Role = "Front of House", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 7, FirstName = "Ben", LastName = "Hughes", Email = "ben.hughes@apexevents.example.com", Phone = "07234567007", Role = "Technician", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 8, FirstName = "Freya", LastName = "Irwin", Email = "freya.irwin@apexevents.example.com", Phone = "07234567008", Role = "Front of House", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 9, FirstName = "Adam", LastName = "Jones", Email = "adam.jones@apexevents.example.com", Phone = "07234567009", Role = "Technician", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 10, FirstName = "Lucy", LastName = "King", Email = "lucy.king@apexevents.example.com", Phone = "07234567010", Role = "Event Coordinator", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 11, FirstName = "Oliver", LastName = "Lane", Email = "oliver.lane@apexevents.example.com", Phone = "07234567011", Role = "Event Manager", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 12, FirstName = "Emily", LastName = "Mason", Email = "emily.mason@apexevents.example.com", Phone = "07234567012", Role = "Catering Lead", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 13, FirstName = "Jack", LastName = "Nash", Email = "jack.nash@apexevents.example.com", Phone = "07234567013", Role = "Security Officer", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 14, FirstName = "Sophie", LastName = "Osborne", Email = "sophie.osborne@apexevents.example.com", Phone = "07234567014", Role = "Front of House", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 15, FirstName = "Harry", LastName = "Palmer", Email = "harry.palmer@apexevents.example.com", Phone = "07234567015", Role = "Technician", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 16, FirstName = "Grace", LastName = "Reid", Email = "grace.reid@apexevents.example.com", Phone = "07234567016", Role = "Event Coordinator", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 17, FirstName = "George", LastName = "Simpson", Email = "george.simpson@apexevents.example.com", Phone = "07234567017", Role = "Catering Assistant", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 18, FirstName = "Ella", LastName = "Taylor", Email = "ella.taylor@apexevents.example.com", Phone = "07234567018", Role = "Security Officer", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 19, FirstName = "Charlie", LastName = "Usher", Email = "charlie.usher@apexevents.example.com", Phone = "07234567019", Role = "Front of House", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 20, FirstName = "Isla", LastName = "Vaughan", Email = "isla.vaughan@apexevents.example.com", Phone = "07234567020", Role = "Technician", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 21, FirstName = "Arthur", LastName = "Watts", Email = "arthur.watts@apexevents.example.com", Phone = "07234567021", Role = "Event Manager", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 22, FirstName = "Ava", LastName = "Yates", Email = "ava.yates@apexevents.example.com", Phone = "07234567022", Role = "Catering Lead", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 23, FirstName = "Leo", LastName = "Adams", Email = "leo.adams@apexevents.example.com", Phone = "07234567023", Role = "Security Officer", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 24, FirstName = "Poppy", LastName = "Baker", Email = "poppy.baker@apexevents.example.com", Phone = "07234567024", Role = "Front of House", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 25, FirstName = "Henry", LastName = "Clark", Email = "henry.clark@apexevents.example.com", Phone = "07234567025", Role = "Technician", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 26, FirstName = "Evie", LastName = "Davies", Email = "evie.davies@apexevents.example.com", Phone = "07234567026", Role = "Event Coordinator", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 27, FirstName = "Oscar", LastName = "Evans", Email = "oscar.evans@apexevents.example.com", Phone = "07234567027", Role = "Catering Assistant", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 28, FirstName = "Lily", LastName = "Foster", Email = "lily.foster@apexevents.example.com", Phone = "07234567028", Role = "Security Officer", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 29, FirstName = "Freddie", LastName = "Green", Email = "freddie.green@apexevents.example.com", Phone = "07234567029", Role = "Front of House", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 30, FirstName = "Daisy", LastName = "Harris", Email = "daisy.harris@apexevents.example.com", Phone = "07234567030", Role = "Technician", IsFirstAider = true, IsUnavailable = false }
            };
            _context.Staff.AddRange(staffMembers);
            _context.SaveChanges();

            // Add staffing assignments for events and staff members
            var staffing = new List<Staffing>
            {
                new Staffing { EventId = 1, StaffId = 1 },
                new Staffing { EventId = 1, StaffId = 3 },
                new Staffing { EventId = 1, StaffId = 6 },
                new Staffing { EventId = 1, StaffId = 10 },
                new Staffing { EventId = 1, StaffId = 14 },
                new Staffing { EventId = 2, StaffId = 2 },
                new Staffing { EventId = 2, StaffId = 5 },
                new Staffing { EventId = 2, StaffId = 7 },
                new Staffing { EventId = 2, StaffId = 11 },
                new Staffing { EventId = 2, StaffId = 15 },
                new Staffing { EventId = 3, StaffId = 1 },
                new Staffing { EventId = 3, StaffId = 7 },
                new Staffing { EventId = 3, StaffId = 9 },
                new Staffing { EventId = 3, StaffId = 13 },
                new Staffing { EventId = 3, StaffId = 20 },
                new Staffing { EventId = 4, StaffId = 4 },
                new Staffing { EventId = 4, StaffId = 8 },
                new Staffing { EventId = 4, StaffId = 10 },
                new Staffing { EventId = 4, StaffId = 16 },
                new Staffing { EventId = 4, StaffId = 19 },
                new Staffing { EventId = 5, StaffId = 2 },
                new Staffing { EventId = 5, StaffId = 6 },
                new Staffing { EventId = 5, StaffId = 12 },
                new Staffing { EventId = 5, StaffId = 17 },
                new Staffing { EventId = 5, StaffId = 22 },
                new Staffing { EventId = 6, StaffId = 3 },
                new Staffing { EventId = 6, StaffId = 5 },
                new Staffing { EventId = 6, StaffId = 18 },
                new Staffing { EventId = 6, StaffId = 21 },
                new Staffing { EventId = 6, StaffId = 28 },
                new Staffing { EventId = 7, StaffId = 4 },
                new Staffing { EventId = 7, StaffId = 8 },
                new Staffing { EventId = 7, StaffId = 15 },
                new Staffing { EventId = 7, StaffId = 24 },
                new Staffing { EventId = 7, StaffId = 29 },
                new Staffing { EventId = 8, StaffId = 6 },
                new Staffing { EventId = 8, StaffId = 10 },
                new Staffing { EventId = 8, StaffId = 14 },
                new Staffing { EventId = 8, StaffId = 20 },
                new Staffing { EventId = 8, StaffId = 26 },
                new Staffing { EventId = 9, StaffId = 1 },
                new Staffing { EventId = 9, StaffId = 5 },
                new Staffing { EventId = 9, StaffId = 9 },
                new Staffing { EventId = 9, StaffId = 23 },
                new Staffing { EventId = 9, StaffId = 25 },
                new Staffing { EventId = 10, StaffId = 7 },
                new Staffing { EventId = 10, StaffId = 11 },
                new Staffing { EventId = 10, StaffId = 16 },
                new Staffing { EventId = 10, StaffId = 27 },
                new Staffing { EventId = 10, StaffId = 30 }
            };
            _context.Staffings.AddRange(staffing);
            _context.SaveChanges();
        }
    }
}
