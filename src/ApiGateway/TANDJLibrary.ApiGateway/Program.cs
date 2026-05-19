using Microsoft.OpenApi.Models;
using TANDJLibrary.ApiGateway;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TANDJLibrary Gateway",
        Version = "v1"
    });
});

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddSwaggerProxyHttpClient();

var app = builder.Build();

app.MapAggregatedSwagger();
app.UseAggregatedSwaggerUi();
app.MapControllers();
app.MapReverseProxy();

app.Run();
