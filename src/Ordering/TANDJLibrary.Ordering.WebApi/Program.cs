using Microsoft.EntityFrameworkCore;
using Serilog;
using TANDJLibrary.Ordering.Infrastructure;
using TANDJLibrary.Ordering.Infrastructure.Persistence;
using TANDJLibrary.Shared.Exceptions;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();
builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGenWithJwt();

builder.Services.AddTandjJwtAuth(builder.Configuration);
builder.Services.AddOrderingInfrastructure(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderingDbContext>();
    await db.Database.MigrateAsync();
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "ordering" }))
    .ExcludeFromDescription();

app.Run();
