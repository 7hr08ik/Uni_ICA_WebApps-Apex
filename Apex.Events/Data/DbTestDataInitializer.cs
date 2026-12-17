namespace Apex.Events.Data
{
    /// <summary>
    /// Initializes the events database with test data.
    /// </summary>
    /// <remarks>Creates the database if necessary and populates it with events, guests, bookings, staff, and
    /// staffing assignments when no events exist. The guest and staff lists are plain test data; the same guests
    /// and staff are reused across events, as in a real company (Apex emails every guest to register attendance,
    /// so it holds full details for all registered guests).</remarks>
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

            // Venue codes and event types must stay valid against the Venues service
            var events = new List<Event>
            {
                new Event { EventId = 1, Title = "Hawthorne & Ellis Wedding", EventDate = new DateTime(2027, 2, 18), EventTypeId = "WED", ReservationReference = "CRKHL20270218", VenueCode = "CRKHL", IsCancelled = false },
                new Event { EventId = 2, Title = "Summer Sounds Festival", EventDate = new DateTime(2027, 3, 1), EventTypeId = "CON", ReservationReference = "CRKHL20270301", VenueCode = "CRKHL", IsCancelled = false },
                new Event { EventId = 3, Title = "Mia's 30th Birthday", EventDate = new DateTime(2027, 2, 12), EventTypeId = "PTY", ReservationReference = "FDLCK20270212", VenueCode = "FDLCK", IsCancelled = false },
                new Event { EventId = 4, Title = "Apex Partners Breakfast", EventDate = new DateTime(2027, 2, 20), EventTypeId = "MET", ReservationReference = "TNDMR20270220", VenueCode = "TNDMR", IsCancelled = false },
                new Event { EventId = 5, Title = "Autumn Charity Gala", EventDate = new DateTime(2027, 3, 13), EventTypeId = "PTY", ReservationReference = "FDLCK20270313", VenueCode = "FDLCK", IsCancelled = false },
                new Event { EventId = 6, Title = "Winter Makers Market", EventDate = new DateTime(2027, 4, 8), EventTypeId = "CON", ReservationReference = "TNDMR20270408", VenueCode = "TNDMR", IsCancelled = true },
                new Event { EventId = 7, Title = "Harper Family Reunion", EventDate = new DateTime(2027, 4, 12), EventTypeId = "PTY", ReservationReference = "FDLCK20270412", VenueCode = "FDLCK", IsCancelled = false },
                new Event { EventId = 8, Title = "Christmas Craft Workshop", EventDate = new DateTime(2027, 12, 4), EventTypeId = "MET", ReservationReference = null, VenueCode = "TNDMR", IsCancelled = false }
            };
            _context.Events.AddRange(events);
            _context.SaveChanges();

            // 200 guests with mixed contact details: some have no email, some no phone, and a few are
            // anonymised (privacy/GDPR test data).
            var guests = new List<Guest>
            {
                new Guest { GuestId = 1, FirstName = "Ava", LastName = "Ward", Email = "ava.ward@example.com", Phone = "07100000001", IsAnonymised = false },
                new Guest { GuestId = 2, FirstName = "Leo", LastName = "Davies", Email = "leo.davies@example.com", Phone = "07100000002", IsAnonymised = false },
                new Guest { GuestId = 3, FirstName = "Freddie", LastName = "Foster", Email = "freddie.foster@example.com", Phone = "07100000003", IsAnonymised = false },
                new Guest { GuestId = 4, FirstName = "Daisy", LastName = "Wood", Email = "daisy.wood@example.com", Phone = "07100000004", IsAnonymised = false },
                new Guest { GuestId = 5, FirstName = "Mia", LastName = "Hall", Email = "mia.hall@example.com", Phone = "07100000005", IsAnonymised = false },
                new Guest { GuestId = 6, FirstName = "Grace", LastName = "Reed", Email = "grace.reed@example.com", Phone = "07100000006", IsAnonymised = false },
                new Guest { GuestId = 7, FirstName = "Henry", LastName = "Adams", Email = "henry.adams@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 8, FirstName = "Theo", LastName = "Ellis", Email = "theo.ellis@example.com", Phone = "07100000008", IsAnonymised = false },
                new Guest { GuestId = 9, FirstName = "Oliver", LastName = "Murphy", Email = "oliver.murphy@example.com", Phone = "07100000009", IsAnonymised = false },
                new Guest { GuestId = 10, FirstName = "Arthur", LastName = "Edwards", Email = "arthur.edwards@example.com", Phone = "07100000010", IsAnonymised = false },
                new Guest { GuestId = 11, FirstName = "Poppy", LastName = "Morgan", Email = null, Phone = "07100000011", IsAnonymised = false },
                new Guest { GuestId = 12, FirstName = "Isabella", LastName = "Hill", Email = "isabella.hill@example.com", Phone = "07100000012", IsAnonymised = false },
                new Guest { GuestId = 13, FirstName = "Alice", LastName = "Harris", Email = "alice.harris@example.com", Phone = "07100000013", IsAnonymised = false },
                new Guest { GuestId = 14, FirstName = "Isla", LastName = "Bailey", Email = "isla.bailey@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 15, FirstName = "Jack", LastName = "Baker", Email = "jack.baker@example.com", Phone = "07100000015", IsAnonymised = false },
                new Guest { GuestId = 16, FirstName = "Lily", LastName = "Bennett", Email = "lily.bennett@example.com", Phone = "07100000016", IsAnonymised = false },
                new Guest { GuestId = 17, FirstName = "Rosie", LastName = "Price", Email = "rosie.price@example.com", Phone = "07100000017", IsAnonymised = false },
                new Guest { GuestId = 18, FirstName = "Sofia", LastName = "Fisher", Email = "sofia.fisher@example.com", Phone = "07100000018", IsAnonymised = false },
                new Guest { GuestId = 19, FirstName = "Emily", LastName = "Turner", Email = "emily.turner@example.com", Phone = "07100000019", IsAnonymised = false },
                new Guest { GuestId = 20, FirstName = "Charlie", LastName = "Watson", Email = "charlie.watson@example.com", Phone = "07100000020", IsAnonymised = false },
                new Guest { GuestId = 21, FirstName = "Archie", LastName = "Jackson", Email = "archie.jackson@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 22, FirstName = "Mary", LastName = "Cooper", Email = null, Phone = "07100000022", IsAnonymised = false },
                new Guest { GuestId = 23, FirstName = "George", LastName = "Clark", Email = "george.clark@example.com", Phone = "07100000023", IsAnonymised = false },
                new Guest { GuestId = 24, FirstName = "Evie", LastName = "Carter", Email = "evie.carter@example.com", Phone = "07100000024", IsAnonymised = false },
                new Guest { GuestId = 25, FirstName = "Oscar", LastName = "Bell", Email = "oscar.bell@example.com", Phone = "07100000025", IsAnonymised = false },
                new Guest { GuestId = 26, FirstName = "Teddy", LastName = "Green", Email = "teddy.green@example.com", Phone = "07100000026", IsAnonymised = false },
                new Guest { GuestId = 27, FirstName = "Noah", LastName = "Collins", Email = "noah.collins@example.com", Phone = "07100000027", IsAnonymised = false },
                new Guest { GuestId = 28, FirstName = "Harry", LastName = "Gray", Email = "harry.gray@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 29, FirstName = "Ella", LastName = "Hawthorne", Email = "ella.hawthorne@example.com", Phone = "07100000029", IsAnonymised = false },
                new Guest { GuestId = 30, FirstName = "Florence", LastName = "Ward", Email = "florence.ward@example.com", Phone = "07100000030", IsAnonymised = false },
                new Guest { GuestId = 31, FirstName = "Amelia", LastName = "Davies", Email = "amelia.davies@example.com", Phone = "07100000031", IsAnonymised = false },
                new Guest { GuestId = 32, FirstName = "Ava", LastName = "Foster", Email = "ava.foster@example.com", Phone = "07100000032", IsAnonymised = false },
                new Guest { GuestId = 33, FirstName = "Leo", LastName = "Wood", Email = null, Phone = "07100000033", IsAnonymised = false },
                new Guest { GuestId = 34, FirstName = "Freddie", LastName = "Hall", Email = "freddie.hall@example.com", Phone = "07100000034", IsAnonymised = false },
                new Guest { GuestId = 35, FirstName = "Daisy", LastName = "Reed", Email = "daisy.reed@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 36, FirstName = "Mia", LastName = "Adams", Email = "mia.adams@example.com", Phone = "07100000036", IsAnonymised = false },
                new Guest { GuestId = 37, FirstName = "Grace", LastName = "Ellis", Email = "grace.ellis@example.com", Phone = "07100000037", IsAnonymised = false },
                new Guest { GuestId = 38, FirstName = "Henry", LastName = "Murphy", Email = "henry.murphy@example.com", Phone = "07100000038", IsAnonymised = false },
                new Guest { GuestId = 39, FirstName = "Theo", LastName = "Edwards", Email = "theo.edwards@example.com", Phone = "07100000039", IsAnonymised = false },
                new Guest { GuestId = 40, FirstName = "Anonymised", LastName = "Guest 40", Email = null, Phone = null, IsAnonymised = true },
                new Guest { GuestId = 41, FirstName = "Arthur", LastName = "Hill", Email = "arthur.hill@example.com", Phone = "07100000041", IsAnonymised = false },
                new Guest { GuestId = 42, FirstName = "Poppy", LastName = "Harris", Email = "poppy.harris@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 43, FirstName = "Isabella", LastName = "Bailey", Email = "isabella.bailey@example.com", Phone = "07100000043", IsAnonymised = false },
                new Guest { GuestId = 44, FirstName = "Alice", LastName = "Baker", Email = null, Phone = "07100000044", IsAnonymised = false },
                new Guest { GuestId = 45, FirstName = "Isla", LastName = "Bennett", Email = "isla.bennett@example.com", Phone = "07100000045", IsAnonymised = false },
                new Guest { GuestId = 46, FirstName = "Jack", LastName = "Price", Email = "jack.price@example.com", Phone = "07100000046", IsAnonymised = false },
                new Guest { GuestId = 47, FirstName = "Lily", LastName = "Fisher", Email = "lily.fisher@example.com", Phone = "07100000047", IsAnonymised = false },
                new Guest { GuestId = 48, FirstName = "Rosie", LastName = "Turner", Email = "rosie.turner@example.com", Phone = "07100000048", IsAnonymised = false },
                new Guest { GuestId = 49, FirstName = "Sofia", LastName = "Watson", Email = "sofia.watson@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 50, FirstName = "Emily", LastName = "Jackson", Email = "emily.jackson@example.com", Phone = "07100000050", IsAnonymised = false },
                new Guest { GuestId = 51, FirstName = "Charlie", LastName = "Cooper", Email = "charlie.cooper@example.com", Phone = "07100000051", IsAnonymised = false },
                new Guest { GuestId = 52, FirstName = "Archie", LastName = "Clark", Email = "archie.clark@example.com", Phone = "07100000052", IsAnonymised = false },
                new Guest { GuestId = 53, FirstName = "Mary", LastName = "Carter", Email = "mary.carter@example.com", Phone = "07100000053", IsAnonymised = false },
                new Guest { GuestId = 54, FirstName = "George", LastName = "Bell", Email = "george.bell@example.com", Phone = "07100000054", IsAnonymised = false },
                new Guest { GuestId = 55, FirstName = "Evie", LastName = "Green", Email = null, Phone = "07100000055", IsAnonymised = false },
                new Guest { GuestId = 56, FirstName = "Oscar", LastName = "Collins", Email = "oscar.collins@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 57, FirstName = "Teddy", LastName = "Gray", Email = "teddy.gray@example.com", Phone = "07100000057", IsAnonymised = false },
                new Guest { GuestId = 58, FirstName = "Noah", LastName = "Hawthorne", Email = "noah.hawthorne@example.com", Phone = "07100000058", IsAnonymised = false },
                new Guest { GuestId = 59, FirstName = "Harry", LastName = "Ward", Email = "harry.ward@example.com", Phone = "07100000059", IsAnonymised = false },
                new Guest { GuestId = 60, FirstName = "Ella", LastName = "Davies", Email = "ella.davies@example.com", Phone = "07100000060", IsAnonymised = false },
                new Guest { GuestId = 61, FirstName = "Florence", LastName = "Foster", Email = "florence.foster@example.com", Phone = "07100000061", IsAnonymised = false },
                new Guest { GuestId = 62, FirstName = "Amelia", LastName = "Wood", Email = "amelia.wood@example.com", Phone = "07100000062", IsAnonymised = false },
                new Guest { GuestId = 63, FirstName = "Ava", LastName = "Hall", Email = "ava.hall@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 64, FirstName = "Leo", LastName = "Reed", Email = "leo.reed@example.com", Phone = "07100000064", IsAnonymised = false },
                new Guest { GuestId = 65, FirstName = "Freddie", LastName = "Adams", Email = "freddie.adams@example.com", Phone = "07100000065", IsAnonymised = false },
                new Guest { GuestId = 66, FirstName = "Daisy", LastName = "Ellis", Email = null, Phone = "07100000066", IsAnonymised = false },
                new Guest { GuestId = 67, FirstName = "Mia", LastName = "Murphy", Email = "mia.murphy@example.com", Phone = "07100000067", IsAnonymised = false },
                new Guest { GuestId = 68, FirstName = "Grace", LastName = "Edwards", Email = "grace.edwards@example.com", Phone = "07100000068", IsAnonymised = false },
                new Guest { GuestId = 69, FirstName = "Henry", LastName = "Morgan", Email = "henry.morgan@example.com", Phone = "07100000069", IsAnonymised = false },
                new Guest { GuestId = 70, FirstName = "Theo", LastName = "Hill", Email = "theo.hill@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 71, FirstName = "Oliver", LastName = "Harris", Email = "oliver.harris@example.com", Phone = "07100000071", IsAnonymised = false },
                new Guest { GuestId = 72, FirstName = "Arthur", LastName = "Bailey", Email = "arthur.bailey@example.com", Phone = "07100000072", IsAnonymised = false },
                new Guest { GuestId = 73, FirstName = "Poppy", LastName = "Baker", Email = "poppy.baker@example.com", Phone = "07100000073", IsAnonymised = false },
                new Guest { GuestId = 74, FirstName = "Isabella", LastName = "Bennett", Email = "isabella.bennett@example.com", Phone = "07100000074", IsAnonymised = false },
                new Guest { GuestId = 75, FirstName = "Alice", LastName = "Price", Email = "alice.price@example.com", Phone = "07100000075", IsAnonymised = false },
                new Guest { GuestId = 76, FirstName = "Isla", LastName = "Fisher", Email = "isla.fisher@example.com", Phone = "07100000076", IsAnonymised = false },
                new Guest { GuestId = 77, FirstName = "Jack", LastName = "Turner", Email = null, Phone = null, IsAnonymised = false },
                new Guest { GuestId = 78, FirstName = "Lily", LastName = "Watson", Email = "lily.watson@example.com", Phone = "07100000078", IsAnonymised = false },
                new Guest { GuestId = 79, FirstName = "Rosie", LastName = "Jackson", Email = "rosie.jackson@example.com", Phone = "07100000079", IsAnonymised = false },
                new Guest { GuestId = 80, FirstName = "Anonymised", LastName = "Guest 80", Email = null, Phone = null, IsAnonymised = true },
                new Guest { GuestId = 81, FirstName = "Emily", LastName = "Clark", Email = "emily.clark@example.com", Phone = "07100000081", IsAnonymised = false },
                new Guest { GuestId = 82, FirstName = "Charlie", LastName = "Carter", Email = "charlie.carter@example.com", Phone = "07100000082", IsAnonymised = false },
                new Guest { GuestId = 83, FirstName = "Archie", LastName = "Bell", Email = "archie.bell@example.com", Phone = "07100000083", IsAnonymised = false },
                new Guest { GuestId = 84, FirstName = "Mary", LastName = "Green", Email = "mary.green@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 85, FirstName = "George", LastName = "Collins", Email = "george.collins@example.com", Phone = "07100000085", IsAnonymised = false },
                new Guest { GuestId = 86, FirstName = "Evie", LastName = "Gray", Email = "evie.gray@example.com", Phone = "07100000086", IsAnonymised = false },
                new Guest { GuestId = 87, FirstName = "Oscar", LastName = "Hawthorne", Email = "oscar.hawthorne@example.com", Phone = "07100000087", IsAnonymised = false },
                new Guest { GuestId = 88, FirstName = "Teddy", LastName = "Ward", Email = null, Phone = "07100000088", IsAnonymised = false },
                new Guest { GuestId = 89, FirstName = "Noah", LastName = "Davies", Email = "noah.davies@example.com", Phone = "07100000089", IsAnonymised = false },
                new Guest { GuestId = 90, FirstName = "Harry", LastName = "Foster", Email = "harry.foster@example.com", Phone = "07100000090", IsAnonymised = false },
                new Guest { GuestId = 91, FirstName = "Ella", LastName = "Wood", Email = "ella.wood@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 92, FirstName = "Florence", LastName = "Hall", Email = "florence.hall@example.com", Phone = "07100000092", IsAnonymised = false },
                new Guest { GuestId = 93, FirstName = "Amelia", LastName = "Reed", Email = "amelia.reed@example.com", Phone = "07100000093", IsAnonymised = false },
                new Guest { GuestId = 94, FirstName = "Ava", LastName = "Adams", Email = "ava.adams@example.com", Phone = "07100000094", IsAnonymised = false },
                new Guest { GuestId = 95, FirstName = "Leo", LastName = "Ellis", Email = "leo.ellis@example.com", Phone = "07100000095", IsAnonymised = false },
                new Guest { GuestId = 96, FirstName = "Freddie", LastName = "Murphy", Email = "freddie.murphy@example.com", Phone = "07100000096", IsAnonymised = false },
                new Guest { GuestId = 97, FirstName = "Daisy", LastName = "Edwards", Email = "daisy.edwards@example.com", Phone = "07100000097", IsAnonymised = false },
                new Guest { GuestId = 98, FirstName = "Mia", LastName = "Morgan", Email = "mia.morgan@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 99, FirstName = "Grace", LastName = "Hill", Email = null, Phone = "07100000099", IsAnonymised = false },
                new Guest { GuestId = 100, FirstName = "Henry", LastName = "Harris", Email = "henry.harris@example.com", Phone = "07100000100", IsAnonymised = false },
                new Guest { GuestId = 101, FirstName = "Theo", LastName = "Bailey", Email = "theo.bailey@example.com", Phone = "07100000101", IsAnonymised = false },
                new Guest { GuestId = 102, FirstName = "Oliver", LastName = "Baker", Email = "oliver.baker@example.com", Phone = "07100000102", IsAnonymised = false },
                new Guest { GuestId = 103, FirstName = "Arthur", LastName = "Bennett", Email = "arthur.bennett@example.com", Phone = "07100000103", IsAnonymised = false },
                new Guest { GuestId = 104, FirstName = "Poppy", LastName = "Price", Email = "poppy.price@example.com", Phone = "07100000104", IsAnonymised = false },
                new Guest { GuestId = 105, FirstName = "Isabella", LastName = "Fisher", Email = "isabella.fisher@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 106, FirstName = "Alice", LastName = "Turner", Email = "alice.turner@example.com", Phone = "07100000106", IsAnonymised = false },
                new Guest { GuestId = 107, FirstName = "Isla", LastName = "Watson", Email = "isla.watson@example.com", Phone = "07100000107", IsAnonymised = false },
                new Guest { GuestId = 108, FirstName = "Jack", LastName = "Jackson", Email = "jack.jackson@example.com", Phone = "07100000108", IsAnonymised = false },
                new Guest { GuestId = 109, FirstName = "Lily", LastName = "Cooper", Email = "lily.cooper@example.com", Phone = "07100000109", IsAnonymised = false },
                new Guest { GuestId = 110, FirstName = "Rosie", LastName = "Clark", Email = null, Phone = "07100000110", IsAnonymised = false },
                new Guest { GuestId = 111, FirstName = "Sofia", LastName = "Carter", Email = "sofia.carter@example.com", Phone = "07100000111", IsAnonymised = false },
                new Guest { GuestId = 112, FirstName = "Emily", LastName = "Bell", Email = "emily.bell@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 113, FirstName = "Charlie", LastName = "Green", Email = "charlie.green@example.com", Phone = "07100000113", IsAnonymised = false },
                new Guest { GuestId = 114, FirstName = "Archie", LastName = "Collins", Email = "archie.collins@example.com", Phone = "07100000114", IsAnonymised = false },
                new Guest { GuestId = 115, FirstName = "Mary", LastName = "Gray", Email = "mary.gray@example.com", Phone = "07100000115", IsAnonymised = false },
                new Guest { GuestId = 116, FirstName = "George", LastName = "Hawthorne", Email = "george.hawthorne@example.com", Phone = "07100000116", IsAnonymised = false },
                new Guest { GuestId = 117, FirstName = "Evie", LastName = "Ward", Email = "evie.ward@example.com", Phone = "07100000117", IsAnonymised = false },
                new Guest { GuestId = 118, FirstName = "Oscar", LastName = "Davies", Email = "oscar.davies@example.com", Phone = "07100000118", IsAnonymised = false },
                new Guest { GuestId = 119, FirstName = "Teddy", LastName = "Foster", Email = "teddy.foster@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 120, FirstName = "Anonymised", LastName = "Guest 120", Email = null, Phone = null, IsAnonymised = true },
                new Guest { GuestId = 121, FirstName = "Harry", LastName = "Hall", Email = null, Phone = "07100000121", IsAnonymised = false },
                new Guest { GuestId = 122, FirstName = "Ella", LastName = "Reed", Email = "ella.reed@example.com", Phone = "07100000122", IsAnonymised = false },
                new Guest { GuestId = 123, FirstName = "Florence", LastName = "Adams", Email = "florence.adams@example.com", Phone = "07100000123", IsAnonymised = false },
                new Guest { GuestId = 124, FirstName = "Amelia", LastName = "Ellis", Email = "amelia.ellis@example.com", Phone = "07100000124", IsAnonymised = false },
                new Guest { GuestId = 125, FirstName = "Ava", LastName = "Murphy", Email = "ava.murphy@example.com", Phone = "07100000125", IsAnonymised = false },
                new Guest { GuestId = 126, FirstName = "Leo", LastName = "Edwards", Email = "leo.edwards@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 127, FirstName = "Freddie", LastName = "Morgan", Email = "freddie.morgan@example.com", Phone = "07100000127", IsAnonymised = false },
                new Guest { GuestId = 128, FirstName = "Daisy", LastName = "Hill", Email = "daisy.hill@example.com", Phone = "07100000128", IsAnonymised = false },
                new Guest { GuestId = 129, FirstName = "Mia", LastName = "Harris", Email = "mia.harris@example.com", Phone = "07100000129", IsAnonymised = false },
                new Guest { GuestId = 130, FirstName = "Grace", LastName = "Bailey", Email = "grace.bailey@example.com", Phone = "07100000130", IsAnonymised = false },
                new Guest { GuestId = 131, FirstName = "Henry", LastName = "Baker", Email = "henry.baker@example.com", Phone = "07100000131", IsAnonymised = false },
                new Guest { GuestId = 132, FirstName = "Theo", LastName = "Bennett", Email = null, Phone = "07100000132", IsAnonymised = false },
                new Guest { GuestId = 133, FirstName = "Oliver", LastName = "Price", Email = "oliver.price@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 134, FirstName = "Arthur", LastName = "Fisher", Email = "arthur.fisher@example.com", Phone = "07100000134", IsAnonymised = false },
                new Guest { GuestId = 135, FirstName = "Poppy", LastName = "Turner", Email = "poppy.turner@example.com", Phone = "07100000135", IsAnonymised = false },
                new Guest { GuestId = 136, FirstName = "Isabella", LastName = "Watson", Email = "isabella.watson@example.com", Phone = "07100000136", IsAnonymised = false },
                new Guest { GuestId = 137, FirstName = "Alice", LastName = "Jackson", Email = "alice.jackson@example.com", Phone = "07100000137", IsAnonymised = false },
                new Guest { GuestId = 138, FirstName = "Isla", LastName = "Cooper", Email = "isla.cooper@example.com", Phone = "07100000138", IsAnonymised = false },
                new Guest { GuestId = 139, FirstName = "Jack", LastName = "Clark", Email = "jack.clark@example.com", Phone = "07100000139", IsAnonymised = false },
                new Guest { GuestId = 140, FirstName = "Lily", LastName = "Carter", Email = "lily.carter@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 141, FirstName = "Rosie", LastName = "Bell", Email = "rosie.bell@example.com", Phone = "07100000141", IsAnonymised = false },
                new Guest { GuestId = 142, FirstName = "Sofia", LastName = "Green", Email = "sofia.green@example.com", Phone = "07100000142", IsAnonymised = false },
                new Guest { GuestId = 143, FirstName = "Emily", LastName = "Collins", Email = null, Phone = "07100000143", IsAnonymised = false },
                new Guest { GuestId = 144, FirstName = "Charlie", LastName = "Gray", Email = "charlie.gray@example.com", Phone = "07100000144", IsAnonymised = false },
                new Guest { GuestId = 145, FirstName = "Archie", LastName = "Hawthorne", Email = "archie.hawthorne@example.com", Phone = "07100000145", IsAnonymised = false },
                new Guest { GuestId = 146, FirstName = "Mary", LastName = "Ward", Email = "mary.ward@example.com", Phone = "07100000146", IsAnonymised = false },
                new Guest { GuestId = 147, FirstName = "George", LastName = "Davies", Email = "george.davies@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 148, FirstName = "Evie", LastName = "Foster", Email = "evie.foster@example.com", Phone = "07100000148", IsAnonymised = false },
                new Guest { GuestId = 149, FirstName = "Oscar", LastName = "Wood", Email = "oscar.wood@example.com", Phone = "07100000149", IsAnonymised = false },
                new Guest { GuestId = 150, FirstName = "Teddy", LastName = "Hall", Email = "teddy.hall@example.com", Phone = "07100000150", IsAnonymised = false },
                new Guest { GuestId = 151, FirstName = "Noah", LastName = "Reed", Email = "noah.reed@example.com", Phone = "07100000151", IsAnonymised = false },
                new Guest { GuestId = 152, FirstName = "Harry", LastName = "Adams", Email = "harry.adams@example.com", Phone = "07100000152", IsAnonymised = false },
                new Guest { GuestId = 153, FirstName = "Ella", LastName = "Ellis", Email = "ella.ellis@example.com", Phone = "07100000153", IsAnonymised = false },
                new Guest { GuestId = 154, FirstName = "Florence", LastName = "Murphy", Email = null, Phone = null, IsAnonymised = false },
                new Guest { GuestId = 155, FirstName = "Amelia", LastName = "Edwards", Email = "amelia.edwards@example.com", Phone = "07100000155", IsAnonymised = false },
                new Guest { GuestId = 156, FirstName = "Ava", LastName = "Morgan", Email = "ava.morgan@example.com", Phone = "07100000156", IsAnonymised = false },
                new Guest { GuestId = 157, FirstName = "Leo", LastName = "Hill", Email = "leo.hill@example.com", Phone = "07100000157", IsAnonymised = false },
                new Guest { GuestId = 158, FirstName = "Freddie", LastName = "Harris", Email = "freddie.harris@example.com", Phone = "07100000158", IsAnonymised = false },
                new Guest { GuestId = 159, FirstName = "Daisy", LastName = "Bailey", Email = "daisy.bailey@example.com", Phone = "07100000159", IsAnonymised = false },
                new Guest { GuestId = 160, FirstName = "Anonymised", LastName = "Guest 160", Email = null, Phone = null, IsAnonymised = true },
                new Guest { GuestId = 161, FirstName = "Grace", LastName = "Bennett", Email = "grace.bennett@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 162, FirstName = "Henry", LastName = "Price", Email = "henry.price@example.com", Phone = "07100000162", IsAnonymised = false },
                new Guest { GuestId = 163, FirstName = "Theo", LastName = "Fisher", Email = "theo.fisher@example.com", Phone = "07100000163", IsAnonymised = false },
                new Guest { GuestId = 164, FirstName = "Oliver", LastName = "Turner", Email = "oliver.turner@example.com", Phone = "07100000164", IsAnonymised = false },
                new Guest { GuestId = 165, FirstName = "Arthur", LastName = "Watson", Email = null, Phone = "07100000165", IsAnonymised = false },
                new Guest { GuestId = 166, FirstName = "Poppy", LastName = "Jackson", Email = "poppy.jackson@example.com", Phone = "07100000166", IsAnonymised = false },
                new Guest { GuestId = 167, FirstName = "Isabella", LastName = "Cooper", Email = "isabella.cooper@example.com", Phone = "07100000167", IsAnonymised = false },
                new Guest { GuestId = 168, FirstName = "Alice", LastName = "Clark", Email = "alice.clark@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 169, FirstName = "Isla", LastName = "Carter", Email = "isla.carter@example.com", Phone = "07100000169", IsAnonymised = false },
                new Guest { GuestId = 170, FirstName = "Jack", LastName = "Bell", Email = "jack.bell@example.com", Phone = "07100000170", IsAnonymised = false },
                new Guest { GuestId = 171, FirstName = "Lily", LastName = "Green", Email = "lily.green@example.com", Phone = "07100000171", IsAnonymised = false },
                new Guest { GuestId = 172, FirstName = "Rosie", LastName = "Collins", Email = "rosie.collins@example.com", Phone = "07100000172", IsAnonymised = false },
                new Guest { GuestId = 173, FirstName = "Sofia", LastName = "Gray", Email = "sofia.gray@example.com", Phone = "07100000173", IsAnonymised = false },
                new Guest { GuestId = 174, FirstName = "Emily", LastName = "Hawthorne", Email = "emily.hawthorne@example.com", Phone = "07100000174", IsAnonymised = false },
                new Guest { GuestId = 175, FirstName = "Charlie", LastName = "Ward", Email = "charlie.ward@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 176, FirstName = "Archie", LastName = "Davies", Email = null, Phone = "07100000176", IsAnonymised = false },
                new Guest { GuestId = 177, FirstName = "Mary", LastName = "Foster", Email = "mary.foster@example.com", Phone = "07100000177", IsAnonymised = false },
                new Guest { GuestId = 178, FirstName = "George", LastName = "Wood", Email = "george.wood@example.com", Phone = "07100000178", IsAnonymised = false },
                new Guest { GuestId = 179, FirstName = "Evie", LastName = "Hall", Email = "evie.hall@example.com", Phone = "07100000179", IsAnonymised = false },
                new Guest { GuestId = 180, FirstName = "Oscar", LastName = "Reed", Email = "oscar.reed@example.com", Phone = "07100000180", IsAnonymised = false },
                new Guest { GuestId = 181, FirstName = "Teddy", LastName = "Adams", Email = "teddy.adams@example.com", Phone = "07100000181", IsAnonymised = false },
                new Guest { GuestId = 182, FirstName = "Noah", LastName = "Ellis", Email = "noah.ellis@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 183, FirstName = "Harry", LastName = "Murphy", Email = "harry.murphy@example.com", Phone = "07100000183", IsAnonymised = false },
                new Guest { GuestId = 184, FirstName = "Ella", LastName = "Edwards", Email = "ella.edwards@example.com", Phone = "07100000184", IsAnonymised = false },
                new Guest { GuestId = 185, FirstName = "Florence", LastName = "Morgan", Email = "florence.morgan@example.com", Phone = "07100000185", IsAnonymised = false },
                new Guest { GuestId = 186, FirstName = "Amelia", LastName = "Hill", Email = "amelia.hill@example.com", Phone = "07100000186", IsAnonymised = false },
                new Guest { GuestId = 187, FirstName = "Ava", LastName = "Harris", Email = null, Phone = "07100000187", IsAnonymised = false },
                new Guest { GuestId = 188, FirstName = "Leo", LastName = "Bailey", Email = "leo.bailey@example.com", Phone = "07100000188", IsAnonymised = false },
                new Guest { GuestId = 189, FirstName = "Freddie", LastName = "Baker", Email = "freddie.baker@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 190, FirstName = "Daisy", LastName = "Bennett", Email = "daisy.bennett@example.com", Phone = "07100000190", IsAnonymised = false },
                new Guest { GuestId = 191, FirstName = "Mia", LastName = "Price", Email = "mia.price@example.com", Phone = "07100000191", IsAnonymised = false },
                new Guest { GuestId = 192, FirstName = "Grace", LastName = "Fisher", Email = "grace.fisher@example.com", Phone = "07100000192", IsAnonymised = false },
                new Guest { GuestId = 193, FirstName = "Henry", LastName = "Turner", Email = "henry.turner@example.com", Phone = "07100000193", IsAnonymised = false },
                new Guest { GuestId = 194, FirstName = "Theo", LastName = "Watson", Email = "theo.watson@example.com", Phone = "07100000194", IsAnonymised = false },
                new Guest { GuestId = 195, FirstName = "Oliver", LastName = "Jackson", Email = "oliver.jackson@example.com", Phone = "07100000195", IsAnonymised = false },
                new Guest { GuestId = 196, FirstName = "Arthur", LastName = "Cooper", Email = "arthur.cooper@example.com", Phone = null, IsAnonymised = false },
                new Guest { GuestId = 197, FirstName = "Poppy", LastName = "Clark", Email = "poppy.clark@example.com", Phone = "07100000197", IsAnonymised = false },
                new Guest { GuestId = 198, FirstName = "Isabella", LastName = "Carter", Email = null, Phone = "07100000198", IsAnonymised = false },
                new Guest { GuestId = 199, FirstName = "Alice", LastName = "Bell", Email = "alice.bell@example.com", Phone = "07100000199", IsAnonymised = false },
                new Guest { GuestId = 200, FirstName = "Anonymised", LastName = "Guest 200", Email = null, Phone = null, IsAnonymised = true },
            };
            _context.Guests.AddRange(guests);
            _context.SaveChanges();

            // Guest Bookings:
            // A loop to generate Guest bookings for each event.
            // Create a dict list of event IDs and the number of guests required.
            // Then loop through the dict and assign X no. guests
            var guestCounts = new Dictionary<int, int> { [1] = 120, [2] = 140, [3] = 70, [4] = 25, [5] = 80, [6] = 60, [7] = 85, [8] = 40 };

            // For each pair in the dict
            var guestBookings = new List<GuestBooking>();
            int guestNum = 1;
            foreach (var (eventId, count) in guestCounts)
            {
                // Go through the list of guests
                for (int i = 0; i < count; i++)
                {
                    // Start again if the current index reaches the end
                    if (guestNum > guests.Count)
                    {
                        guestNum = 1;
                    }

                    // Assign current guest to the event.
                    guestBookings.Add(new GuestBooking
                    {
                        EventId = eventId,
                        GuestId = guestNum,
                        IsAttending = i % 10 != 7 // Mark attending, unless contains 7. For variety in the testing data.
                    });

                    guestNum++; // Increment to the next guestNum
                }
            }
            _context.GuestBookings.AddRange(guestBookings);
            _context.SaveChanges();

            // 40 staff members, reused across events. About half are first aiders; a few are marked
            // unavailable (holiday etc.) so availability filtering has something to filter.
            var staffMembers = new List<Staff>
            {
                new Staff { StaffId = 1, FirstName = "Mia", LastName = "Gray", Email = "mia.gray@apexevents.example.com", Phone = "07200000001", Role = "Event Coordinator", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 2, FirstName = "Ava", LastName = "Bennett", Email = "ava.bennett@apexevents.example.com", Phone = "07200000002", Role = "Catering Lead", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 3, FirstName = "Harry", LastName = "Wood", Email = "harry.wood@apexevents.example.com", Phone = "07200000003", Role = "Catering Assistant", IsFirstAider = false, IsUnavailable = true },
                new Staff { StaffId = 4, FirstName = "Evie", LastName = "Jackson", Email = "evie.jackson@apexevents.example.com", Phone = "07200000004", Role = "Security Lead", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 5, FirstName = "Charlie", LastName = "Murphy", Email = "charlie.murphy@apexevents.example.com", Phone = "07200000005", Role = "Security Officer", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 6, FirstName = "Lily", LastName = "Green", Email = "lily.green@apexevents.example.com", Phone = "07200000006", Role = "Front of House", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 7, FirstName = "Isabella", LastName = "Bailey", Email = "isabella.bailey@apexevents.example.com", Phone = "07200000007", Role = "Technician", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 8, FirstName = "Theo", LastName = "Davies", Email = "theo.davies@apexevents.example.com", Phone = "07200000008", Role = "Event Manager", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 9, FirstName = "Daisy", LastName = "Turner", Email = "daisy.turner@apexevents.example.com", Phone = "07200000009", Role = "Event Coordinator", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 10, FirstName = "Amelia", LastName = "Adams", Email = "amelia.adams@apexevents.example.com", Phone = "07200000010", Role = "Catering Lead", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 11, FirstName = "Noah", LastName = "Carter", Email = "noah.carter@apexevents.example.com", Phone = "07200000011", Role = "Catering Assistant", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 12, FirstName = "George", LastName = "Hill", Email = "george.hill@apexevents.example.com", Phone = "07200000012", Role = "Security Lead", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 13, FirstName = "Emily", LastName = "Hawthorne", Email = "emily.hawthorne@apexevents.example.com", Phone = "07200000013", Role = "Security Officer", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 14, FirstName = "Jack", LastName = "Price", Email = "jack.price@apexevents.example.com", Phone = "07200000014", Role = "Front of House", IsFirstAider = true, IsUnavailable = true },
                new Staff { StaffId = 15, FirstName = "Poppy", LastName = "Hall", Email = "poppy.hall@apexevents.example.com", Phone = "07200000015", Role = "Technician", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 16, FirstName = "Henry", LastName = "Cooper", Email = "henry.cooper@apexevents.example.com", Phone = "07200000016", Role = "Event Manager", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 17, FirstName = "Freddie", LastName = "Edwards", Email = "freddie.edwards@apexevents.example.com", Phone = "07200000017", Role = "Event Coordinator", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 18, FirstName = "Florence", LastName = "Collins", Email = "florence.collins@apexevents.example.com", Phone = "07200000018", Role = "Catering Lead", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 19, FirstName = "Teddy", LastName = "Baker", Email = "teddy.baker@apexevents.example.com", Phone = "07200000019", Role = "Catering Assistant", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 20, FirstName = "Mary", LastName = "Foster", Email = "mary.foster@apexevents.example.com", Phone = "07200000020", Role = "Security Lead", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 21, FirstName = "Sofia", LastName = "Watson", Email = "sofia.watson@apexevents.example.com", Phone = "07200000021", Role = "Security Officer", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 22, FirstName = "Isla", LastName = "Ellis", Email = "isla.ellis@apexevents.example.com", Phone = "07200000022", Role = "Front of House", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 23, FirstName = "Arthur", LastName = "Bell", Email = "arthur.bell@apexevents.example.com", Phone = "07200000023", Role = "Technician", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 24, FirstName = "Grace", LastName = "Harris", Email = "grace.harris@apexevents.example.com", Phone = "07200000024", Role = "Event Manager", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 25, FirstName = "Leo", LastName = "Ward", Email = "leo.ward@apexevents.example.com", Phone = "07200000025", Role = "Event Coordinator", IsFirstAider = false, IsUnavailable = true },
                new Staff { StaffId = 26, FirstName = "Ella", LastName = "Fisher", Email = "ella.fisher@apexevents.example.com", Phone = "07200000026", Role = "Catering Lead", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 27, FirstName = "Oscar", LastName = "Reed", Email = "oscar.reed@apexevents.example.com", Phone = "07200000027", Role = "Catering Assistant", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 28, FirstName = "Archie", LastName = "Clark", Email = "archie.clark@apexevents.example.com", Phone = "07200000028", Role = "Security Lead", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 29, FirstName = "Rosie", LastName = "Morgan", Email = "rosie.morgan@apexevents.example.com", Phone = "07200000029", Role = "Security Officer", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 30, FirstName = "Alice", LastName = "Gray", Email = "alice.gray@apexevents.example.com", Phone = "07200000030", Role = "Front of House", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 31, FirstName = "Oliver", LastName = "Bennett", Email = "oliver.bennett@apexevents.example.com", Phone = "07200000031", Role = "Technician", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 32, FirstName = "Mia", LastName = "Wood", Email = "mia.wood@apexevents.example.com", Phone = "07200000032", Role = "Event Manager", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 33, FirstName = "Ava", LastName = "Jackson", Email = "ava.jackson@apexevents.example.com", Phone = "07200000033", Role = "Event Coordinator", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 34, FirstName = "Harry", LastName = "Murphy", Email = "harry.murphy@apexevents.example.com", Phone = "07200000034", Role = "Catering Lead", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 35, FirstName = "Evie", LastName = "Green", Email = "evie.green@apexevents.example.com", Phone = "07200000035", Role = "Catering Assistant", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 36, FirstName = "Charlie", LastName = "Bailey", Email = "charlie.bailey@apexevents.example.com", Phone = "07200000036", Role = "Security Lead", IsFirstAider = true, IsUnavailable = true },
                new Staff { StaffId = 37, FirstName = "Lily", LastName = "Davies", Email = "lily.davies@apexevents.example.com", Phone = "07200000037", Role = "Security Officer", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 38, FirstName = "Isabella", LastName = "Turner", Email = "isabella.turner@apexevents.example.com", Phone = "07200000038", Role = "Front of House", IsFirstAider = true, IsUnavailable = false },
                new Staff { StaffId = 39, FirstName = "Theo", LastName = "Adams", Email = "theo.adams@apexevents.example.com", Phone = "07200000039", Role = "Technician", IsFirstAider = false, IsUnavailable = false },
                new Staff { StaffId = 40, FirstName = "Daisy", LastName = "Carter", Email = "daisy.carter@apexevents.example.com", Phone = "07200000040", Role = "Event Manager", IsFirstAider = true, IsUnavailable = false },
            };
            _context.Staff.AddRange(staffMembers);
            _context.SaveChanges();

            // Staffing per event (See README "Test data"):
            // A loop to generate staffing assignments for each event.
            // Create a dict list of event IDs and the number of staff to assign to each event.
            // Then loop through the dict and assign staff to each event.
            var staffingCounts = new Dictionary<int, int> { [1] = 16, [2] = 16, [3] = 8, [4] = 5, [5] = 5, [6] = 7, [7] = 10, [8] = 5 };
            var availableStaff = staffMembers.Where(s => !s.IsUnavailable).Select(s => s.StaffId).ToList();

            // Workaround: Event 3 (Birthday) - Used to create a failing event in testing.
            var nonFirstAiders = staffMembers.Where(s => !s.IsFirstAider && !s.IsUnavailable).Select(s => s.StaffId).ToList();

            // For each pair in the dict
            var staffing = new List<Staffing>();
            foreach (var (eventId, count) in staffingCounts)
            {
                // Workaround: Event 3 (Birthday) - Used to create a failing event in testing.
                // In the pool, if the event is 3, use non-first aiders only; otherwise, use all available staff.
                var pool = eventId == 3 ? nonFirstAiders : availableStaff;

                // Go through the list of staff
                int staffNum = eventId;
                for (int i = 0; i < count; i++)
                {
                    // Start again if the current index reaches the end
                    if (staffNum >= pool.Count)
                    {
                        staffNum = 0;
                    }

                    // Assign current staff member to the event
                    staffing.Add(new Staffing
                    {
                        EventId = eventId,
                        StaffId = pool[staffNum]
                    });

                    staffNum++; // Increment to the next staffNum
                }
            }
            _context.Staffings.AddRange(staffing);
            _context.SaveChanges();
        }
    }
}
