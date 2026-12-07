using Microsoft.EntityFrameworkCore;
using PasswordManager.Api;
using PasswordManager.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    await SeedDemoUserAsync(app);
}

app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();

static async Task SeedDemoUserAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    var exists = await db.Users.AnyAsync(u => u.Email == DevDefaults.DemoUserEmail);
    if (exists)
    {
        return;
    }

    db.Users.Add(new User
    {
        Id = Guid.NewGuid(),
        Email = DevDefaults.DemoUserEmail,
        MasterPasswordHash = "DEV_ONLY_NOT_A_REAL_HASH",
        CreatedAt = DateTime.UtcNow
    });

    await db.SaveChangesAsync();
}
