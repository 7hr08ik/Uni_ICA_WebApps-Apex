using Apex.Events.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("EventsDbContext") ?? throw new InvalidOperationException("Connection string 'EventsDbContext' not found.");

// Register database context with the framework
builder.Services.AddDbContext<EventsDbContext>();

// Add the DbInitializer as a scoped service
builder.Services.AddScoped<DbTestDataInitializer>();

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllers();

// HTTP clients for the Venues and Catering APIs
var venuesBaseUrl = builder.Configuration["Services:VenuesApi"] ?? throw new InvalidOperationException("Services:VenuesApi not found.");
var cateringBaseUrl = builder.Configuration["Services:CateringApi"] ?? throw new InvalidOperationException("Services:CateringApi not found.");
builder.Services.AddHttpClient<Apex.Events.Services.VenuesService>(client => client.BaseAddress = new Uri(venuesBaseUrl));
builder.Services.AddHttpClient<Apex.Events.Services.CateringService>(client => client.BaseAddress = new Uri(cateringBaseUrl));

// Add new services for business logic
builder.Services.AddScoped<Apex.Events.Services.EventService>();
builder.Services.AddScoped<Apex.Events.Services.GuestService>();
builder.Services.AddScoped<Apex.Events.Services.StaffService>();

// Default from the scaffold
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline. (Copied from Catering)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    AddTestData(app); // Add test data to the database (Synchronous)
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Events.Api v1");
    });
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages();
app.MapControllers();

app.Run();

// Helper function to run the seeding (Synchronous)
void AddTestData(IHost app)
{
    // We must create a new scope to retrieve scoped services
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        // Create the SQLite database and apply all pending EF Core migrations
        // before the initializer queries or inserts any data.
        var context = services.GetRequiredService<EventsDbContext>();
        context.Database.Migrate();
        // Get the DbTestDataInitializer service
        var initializer = services.GetRequiredService<DbTestDataInitializer>();
        // Run the initialization logic (Synchronous)
        initializer.Initialize();
    }
}