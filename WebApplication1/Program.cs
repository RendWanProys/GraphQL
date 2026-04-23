using Microsoft.EntityFrameworkCore;
using Transport.DataAccess.DAO;
using Transport.DataAccess.Data;
using Transport.DataAccess.Entity;
using GraphQLAPI.DataAccess.Data;

var builder = WebApplication.CreateBuilder(args);

// DB
builder.Services.AddDbContext<TransportDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

//builder.Services.AddDbContext<TransportDbContext>(options =>
//options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));


// GraphQL / API
builder.Services.AddScoped<ClientRepository>();
builder.Services.AddScoped<DriverRepository>();
builder.Services.AddScoped<VehicleRepository>();
builder.Services.AddScoped<WaylistRepository>();
builder.Services.AddScoped<WorkLogRepository>();


builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddSubscriptionType<Subscription>()
    .AddInMemorySubscriptions();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseRouting();              
app.UseCors("AllowAll");       
app.UseWebSockets();

app.MapGraphQL();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<TransportDbContext>();
    db.Database.EnsureCreated();
    DataSeeder.SeedData(db);
}

app.Run();