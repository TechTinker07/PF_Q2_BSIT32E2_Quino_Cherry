using Microsoft.EntityFrameworkCore;
using my_pokemon_web_api.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services BEFORE building the app

// Add Controllers
builder.Services.AddControllers();

// Add DbContext for SQLite
builder.Services.AddDbContext<PokemonDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add CORS policy (para sa React fetch)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

// Add OpenAPI / Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure middleware AFTER building the app
app.UseCors("AllowAll");          // <-- important for React
app.UseHttpsRedirection();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Create Database if not exists
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<PokemonDbContext>();
    dbContext.Database.EnsureCreated();
}

// Map controllers
app.MapControllers();

app.Run();