using Bookea.Api.Extensions;
using Bookea.Api.Middleware;
using Bookea.Infrastructure.Data;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog
builder.Host.UseSerilog((ctx, cfg) =>
    cfg.ReadFrom.Configuration(ctx.Configuration).Enrich.FromLogContext());

// Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddBookeaSwagger();

builder.Services.AddBookeaIdentity(builder.Configuration);
builder.Services.AddBookeaJwt(builder.Configuration);
builder.Services.AddBookeaInfrastructure(builder.Configuration);
builder.Services.AddBookeaApplication();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
        policy.WithOrigins(builder.Configuration["Cors:AllowedOrigin"] ?? "http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials());
});

var app = builder.Build();

// Run EF migrations (Identity tables)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BookeaIdentityDbContext>();
    db.Database.EnsureCreated();
}

// Run DbUp migrations (application tables)
var migrator = new DatabaseMigrator(builder.Configuration.GetConnectionString("Bookea")!);
migrator.MigrateUp();

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Bookea API v1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();
app.UseCors("Angular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
