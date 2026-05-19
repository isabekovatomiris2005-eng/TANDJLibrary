using Microsoft.AspNetCore.Mvc;

namespace TANDJLibrary.ApiGateway.Controllers;

[ApiController]
[Tags("Health")]
[Produces("application/json")]
public class HealthController(IHttpClientFactory httpClientFactory, IConfiguration configuration) : ControllerBase
{
    /// <summary>Returns API gateway health status</summary>
    [HttpGet("/health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetGateway() =>
        Ok(new { status = "healthy", service = "gateway" });

    /// <summary>Returns catalog microservice health status</summary>
    [HttpGet("/health/catalog")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public Task<IActionResult> GetCatalog() =>
        ProxyHealthAsync("catalog-cluster");

    /// <summary>Returns ordering microservice health status</summary>
    [HttpGet("/health/ordering")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public Task<IActionResult> GetOrdering() =>
        ProxyHealthAsync("ordering-cluster");

    /// <summary>Returns identity microservice health status</summary>
    [HttpGet("/health/identity")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public Task<IActionResult> GetIdentity() =>
        ProxyHealthAsync("identity-cluster");

    private async Task<IActionResult> ProxyHealthAsync(string clusterId)
    {
        var address = GetClusterAddress(clusterId);
        if (address is null)
            return StatusCode(503, new { status = "unhealthy", error = "Cluster not configured" });

        try
        {
            var client = httpClientFactory.CreateClient();
            var response = await client.GetAsync($"{address.TrimEnd('/')}/health");
            var body = await response.Content.ReadAsStringAsync();
            return new ContentResult
            {
                Content = body,
                ContentType = "application/json",
                StatusCode = (int)response.StatusCode
            };
        }
        catch
        {
            return StatusCode(503, new { status = "unhealthy", service = clusterId });
        }
    }

    private string? GetClusterAddress(string clusterId)
    {
        var destinations = configuration.GetSection($"ReverseProxy:Clusters:{clusterId}:Destinations");
        foreach (var child in destinations.GetChildren())
        {
            var address = child["Address"];
            if (!string.IsNullOrWhiteSpace(address))
                return address;
        }
        return null;
    }
}
