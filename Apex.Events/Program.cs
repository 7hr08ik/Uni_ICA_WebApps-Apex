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
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseHsts();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Events.Api v1");
    });
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    AddTestData(app);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();
app.MapControllers();

app.Run();

// Helper function to run the seeding (Synchronous)
void AddTestData(IHost app)
{
    // We must create a new scope to retrieve scoped services
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        // Get the DbTestDataInitializer service
        var initializer = services.GetRequiredService<DbTestDataInitializer>();
        // Run the initialization logic (Synchronous)
        initializer.Initialize();
    }
}