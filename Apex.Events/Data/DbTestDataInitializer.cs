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
            _context.Database.EnsureCreated();

            if (_context.Events.Any())
            {
                return;
            }

            var events = new List<Event>
            {
                new Event { EventId = 1, Title = "Hawthorne & Ellis Wedding", EventDate = DateTime.Today.AddDays(14), EventTypeId = "WED", ReservationReference = "RSV-2026-0001", VenueCode = "CRK", IsCancelled = false },
                new Event { EventId = 2, Title = "Northern Lights Conference", EventDate = DateTime.Today.AddDays(21), EventTypeId = "CON", ReservationReference = "RSV-2026-0002", VenueCode = "TND", IsCancelled = false },
                new Event { EventId = 3, Title = "Summer Sounds Festival", EventDate = DateTime.Today.AddDays(35), EventTypeId = "CON", ReservationReference = "RSV-2026-0003", VenueCode = "FDL", IsCancelled = false },
                new Event { EventId = 4, Title = "Mia's 30th Birthday", EventDate = DateTime.Today.AddDays(42), EventTypeId = "PTY", ReservationReference = "RSV-2026-0004", VenueCode = "CRK", IsCancelled = false },
                new Event { EventId = 5, Title = "Apex Partners Breakfast", EventDate = DateTime.Today.AddDays(49), EventTypeId = "MET", ReservationReference = "RSV-2026-0005", VenueCode = "TND", IsCancelled = false },
                new Event { EventId = 6, Title = "Autumn Charity Gala", EventDate = DateTime.Today.AddDays(63), EventTypeId = "PTY", ReservationReference = "RSV-2026-0006", VenueCode = "CRK", IsCancelled = false },
                new Event { EventId = 7, Title = "Winter Makers Market", EventDate = DateTime.Today.AddDays(77), EventTypeId = "CON", ReservationReference = "RSV-2026-0007", VenueCode = "FDL", IsCancelled = false },
                new Event { EventId = 8, Title = "Harper Family Reunion", EventDate = DateTime.Today.AddDays(91), EventTypeId = "PTY", ReservationReference = "RSV-2026-0008", VenueCode = "CRK", IsCancelled = false },
                new Event { EventId = 9, Title = "Tech Leaders Summit", EventDate = DateTime.Today.AddDays(105), EventTypeId = "CON", ReservationReference = "RSV-2026-0009", VenueCode = "TND", IsCancelled = false },
                new Event { EventId = 10, Title = "Christmas Craft Workshop", EventDate = DateTime.Today.AddDays(119), EventTypeId = "CON", ReservationReference = "RSV-2026-0010", VenueCode = "FDL", IsCancelled = false },
                new Event { EventId = 11, Title = "New Year Celebration", EventDate = DateTime.Today.AddDays(133), EventTypeId = "PTY", ReservationReference = "RSV-2026-0011", VenueCode = "TND", IsCancelled = false },
                new Event { EventId = 12, Title = "Riverside Engagement Party", EventDate = DateTime.Today.AddDays(147), EventTypeId = "PTY", ReservationReference = "RSV-2026-0012", VenueCode = "CRK", IsCancelled = false },
                new Event { EventId = 13, Title = "Community Volunteer Day", EventDate = DateTime.Today.AddDays(161), EventTypeId = "CON", ReservationReference = "RSV-2026-0013", VenueCode = "FDL", IsCancelled = false },
                new Event { EventId = 14, Title = "Spring Fashion Showcase", EventDate = DateTime.Today.AddDays(175), EventTypeId = "CON", ReservationReference = "RSV-2026-0014", VenueCode = "TND", IsCancelled = false },
                new Event { EventId = 15, Title = "Cancelled Garden Party", EventDate = DateTime.Today.AddDays(189), EventTypeId = "PTY", ReservationReference = "RSV-2026-0015", VenueCode = "CRK", IsCancelled = true }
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
                new Guest { GuestId = 20, FirstName = "Jane", LastName = "Doe_", Email = null, Phone = null, IsAnonymised = true }
            };
            _context.Guests.AddRange(guests);
            _context.SaveChanges();

            var guestBookings = new List<GuestBooking>
            {
                new GuestBooking { EventId = 1, GuestId = 1, IsAttending = true }, new GuestBooking { EventId = 1, GuestId = 2, IsAttending = true }, new GuestBooking { EventId = 1, GuestId = 3, IsAttending = true },
                new GuestBooking { EventId = 1, GuestId = 4, IsAttending = false }, new GuestBooking { EventId = 2, GuestId = 3, IsAttending = true }, new GuestBooking { EventId = 2, GuestId = 5, IsAttending = true },
                new GuestBooking { EventId = 2, GuestId = 6, IsAttending = true }, new GuestBooking { EventId = 2, GuestId = 7, IsAttending = false }, new GuestBooking { EventId = 3, GuestId = 8, IsAttending = true },
                new GuestBooking { EventId = 3, GuestId = 9, IsAttending = true }, new GuestBooking { EventId = 3, GuestId = 10, IsAttending = false }, new GuestBooking { EventId = 4, GuestId = 5, IsAttending = true },
                new GuestBooking { EventId = 4, GuestId = 11, IsAttending = true }, new GuestBooking { EventId = 4, GuestId = 12, IsAttending = true }, new GuestBooking { EventId = 5, GuestId = 2, IsAttending = true },
                new GuestBooking { EventId = 5, GuestId = 7, IsAttending = true }, new GuestBooking { EventId = 5, GuestId = 13, IsAttending = false }, new GuestBooking { EventId = 6, GuestId = 1, IsAttending = true },
                new GuestBooking { EventId = 6, GuestId = 4, IsAttending = true }, new GuestBooking { EventId = 6, GuestId = 14, IsAttending = true }, new GuestBooking { EventId = 6, GuestId = 15, IsAttending = false },
                new GuestBooking { EventId = 7, GuestId = 6, IsAttending = true }, new GuestBooking { EventId = 7, GuestId = 9, IsAttending = true }, new GuestBooking { EventId = 7, GuestId = 16, IsAttending = true },
                new GuestBooking { EventId = 8, GuestId = 3, IsAttending = true }, new GuestBooking { EventId = 8, GuestId = 10, IsAttending = true }, new GuestBooking { EventId = 8, GuestId = 17, IsAttending = true },
                new GuestBooking { EventId = 8, GuestId = 18, IsAttending = false }, new GuestBooking { EventId = 9, GuestId = 7, IsAttending = true }, new GuestBooking { EventId = 9, GuestId = 11, IsAttending = true },
                new GuestBooking { EventId = 9, GuestId = 19, IsAttending = true }, new GuestBooking { EventId = 10, GuestId = 4, IsAttending = true }, new GuestBooking { EventId = 10, GuestId = 12, IsAttending = false },
                new GuestBooking { EventId = 10, GuestId = 20, IsAttending = true }, new GuestBooking { EventId = 11, GuestId = 2, IsAttending = true }, new GuestBooking { EventId = 11, GuestId = 8, IsAttending = true },
                new GuestBooking { EventId = 11, GuestId = 13, IsAttending = true }, new GuestBooking { EventId = 12, GuestId = 5, IsAttending = true }, new GuestBooking { EventId = 12, GuestId = 14, IsAttending = true },
                new GuestBooking { EventId = 12, GuestId = 18, IsAttending = false }, new GuestBooking { EventId = 13, GuestId = 6, IsAttending = true }, new GuestBooking { EventId = 13, GuestId = 15, IsAttending = true },
                new GuestBooking { EventId = 13, GuestId = 17, IsAttending = true }, new GuestBooking { EventId = 14, GuestId = 9, IsAttending = true }, new GuestBooking { EventId = 14, GuestId = 16, IsAttending = true },
                new GuestBooking { EventId = 14, GuestId = 19, IsAttending = false }, new GuestBooking { EventId = 15, GuestId = 1, IsAttending = false }, new GuestBooking { EventId = 15, GuestId = 2, IsAttending = false }
            };
            _context.GuestBookings.AddRange(guestBookings);
            _context.SaveChanges();

            var staffMembers = new List<Staff>
            {
                new Staff { StaffId = 1, FirstName = "Daniel", LastName = "Brooks", Email = "daniel.brooks@apexevents.example.com", Phone = "07234567001", Role = "Event Manager", IsFirstAider = true },
                new Staff { StaffId = 2, FirstName = "Hannah", LastName = "Cole", Email = "hannah.cole@apexevents.example.com", Phone = "07234567002", Role = "Event Manager", IsFirstAider = false },
                new Staff { StaffId = 3, FirstName = "Sam", LastName = "Dawson", Email = "sam.dawson@apexevents.example.com", Phone = "07234567003", Role = "Catering Lead", IsFirstAider = true },
                new Staff { StaffId = 4, FirstName = "Ruby", LastName = "Evans", Email = "ruby.evans@apexevents.example.com", Phone = "07234567004", Role = "Catering Assistant", IsFirstAider = false },
                new Staff { StaffId = 5, FirstName = "Theo", LastName = "Fisher", Email = "theo.fisher@apexevents.example.com", Phone = "07234567005", Role = "Security Lead", IsFirstAider = true },
                new Staff { StaffId = 6, FirstName = "Chloe", LastName = "Grant", Email = "chloe.grant@apexevents.example.com", Phone = "07234567006", Role = "Front of House", IsFirstAider = false },
                new Staff { StaffId = 7, FirstName = "Ben", LastName = "Hughes", Email = "ben.hughes@apexevents.example.com", Phone = "07234567007", Role = "Technician", IsFirstAider = false },
                new Staff { StaffId = 8, FirstName = "Freya", LastName = "Irwin", Email = "freya.irwin@apexevents.example.com", Phone = "07234567008", Role = "Front of House", IsFirstAider = true },
                new Staff { StaffId = 9, FirstName = "Adam", LastName = "Jones", Email = "adam.jones@apexevents.example.com", Phone = "07234567009", Role = "Technician", IsFirstAider = false },
                new Staff { StaffId = 10, FirstName = "Lucy", LastName = "King", Email = "lucy.king@apexevents.example.com", Phone = "07234567010", Role = "Event Coordinator", IsFirstAider = true }
            };
            _context.Staff.AddRange(staffMembers);
            _context.SaveChanges();

            var staffing = new List<Staffing>
            {
                new Staffing { EventId = 1, StaffId = 1 }, new Staffing { EventId = 1, StaffId = 3 }, new Staffing { EventId = 1, StaffId = 6 },
                new Staffing { EventId = 2, StaffId = 2 }, new Staffing { EventId = 2, StaffId = 5 }, new Staffing { EventId = 2, StaffId = 7 },
                new Staffing { EventId = 3, StaffId = 1 }, new Staffing { EventId = 3, StaffId = 7 }, new Staffing { EventId = 3, StaffId = 9 },
                new Staffing { EventId = 4, StaffId = 10 }, new Staffing { EventId = 4, StaffId = 4 }, new Staffing { EventId = 4, StaffId = 8 },
                new Staffing { EventId = 5, StaffId = 2 }, new Staffing { EventId = 5, StaffId = 6 }, new Staffing { EventId = 5, StaffId = 9 },
                new Staffing { EventId = 6, StaffId = 1 }, new Staffing { EventId = 6, StaffId = 3 }, new Staffing { EventId = 6, StaffId = 5 },
                new Staffing { EventId = 7, StaffId = 2 }, new Staffing { EventId = 7, StaffId = 4 }, new Staffing { EventId = 7, StaffId = 8 },
                new Staffing { EventId = 8, StaffId = 10 }, new Staffing { EventId = 8, StaffId = 6 }, new Staffing { EventId = 8, StaffId = 8 },
                new Staffing { EventId = 9, StaffId = 1 }, new Staffing { EventId = 9, StaffId = 5 }, new Staffing { EventId = 9, StaffId = 7 },
                new Staffing { EventId = 10, StaffId = 2 }, new Staffing { EventId = 10, StaffId = 3 }, new Staffing { EventId = 10, StaffId = 10 }
            };
            _context.Staffings.AddRange(staffing);
            _context.SaveChanges();
        }
    }
}
