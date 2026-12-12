using Apex.Catering.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("MenuDbContext") ?? throw new InvalidOperationException("Connection string 'MenuDbContext' not found.");

// Configure OpenAPI JSON options for .NET 10
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
});

// Add services to the container.
builder.Services.AddControllers();  // Register controllers with the framework
builder.Services.AddOpenApi();      // Register OpenAPI/Swagger services - Original

// Register the MenuDbContext.
builder.Services.AddDbContext<MenuDbContext>();

// Add the DbInitializer as a scoped service
builder.Services.AddScoped<DbTestDataInitializer>();

// This variable MUST stay here. Needs to be AFTER builder services
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    AddTestData(app); // Call the helper function to seed test data
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Catering.Api v1"); // <== Fixed typo. Catering instead of Caterting
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

// Helper function to run the seeding of test data
void AddTestData(IHost app)
{
    // Create a scope to get the DbTestDataInitializer service
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;

        // Create the SQLite database and apply all pending EF Core migrations
        // before the initializer queries or inserts any data.
        var context = services.GetRequiredService<MenuDbContext>();
        context.Database.Migrate();

        var initializer = services.GetRequiredService<DbTestDataInitializer>();
        initializer.Initialize();
    }
}