using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Data
{
    /// <summary>
    /// Represents the Entity Framework Core database context for event management data.
    /// </summary>
    /// <remarks>Uses SQLite for persistence and configures entities, composite keys, and relationships for
    /// events, guests, staff, bookings, and staffing assignments.</remarks>
    public class EventsDbContext : DbContext
    {
        // Notes
        // - DbSet defines the database table.
        // - the class name is defined as part of the data model
        // - the instance/object name is normally plural
        // - by default, the instance name will become the table name

        public DbSet<Event> Events { get; set; } = null!;
        public DbSet<Guest> Guests { get; set; } = null!;
        public DbSet<GuestBooking> GuestBookings { get; set; } = null!;
        public DbSet<Staff> Staff { get; set; } = null!;
        public DbSet<Staffing> Staffings { get; set; } = null!;

        // Database path
        public string DbPath { get; } = string.Empty;

        // Constructor to set-up the database path & name
        public EventsDbContext()
        {
            var folder = Environment.SpecialFolder.MyDocuments;
            var path = Environment.GetFolderPath(folder);
            DbPath = System.IO.Path.Join(path, "[E4491341-Rob-Hickling]ICA-WebApps-EventsDB.db");
        }

        // OnConfiguring to specify that the SQLite database engine will be used
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlite($"Data Source={DbPath}");
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Composite (Compound) key for Staffing table
            builder.Entity<Staffing>()
                .HasKey(s => new { s.EventId, s.StaffId });

            // Composite (Compound) key for GuestBooking table
            builder.Entity<GuestBooking>()
                .HasKey(gb => new { gb.EventId, gb.GuestId });

            // Setup Staff Relationship to Staffing
            builder.Entity<Staffing>()
                .HasOne(s => s.Staff)
                .WithMany(st => st.Staffings)
                .HasForeignKey(s => s.StaffId);

            // Setup Event Relationship to Staffing
            builder.Entity<Staffing>()
                .HasOne(s => s.Event)
                .WithMany(e => e.Staffings)
                .HasForeignKey(s => s.EventId);

            // Setup Guest Relationship to GuestBooking
            builder.Entity<GuestBooking>()
                .HasOne(gb => gb.Guest)
                .WithMany(g => g.GuestBookings)
                .HasForeignKey(gb => gb.GuestId);

            // Setup Event Relationship to GuestBooking
            builder.Entity<GuestBooking>()
                .HasOne(gb => gb.Event)
                .WithMany(e => e.GuestBookings)
                .HasForeignKey(gb => gb.EventId);
        }
    }
}
