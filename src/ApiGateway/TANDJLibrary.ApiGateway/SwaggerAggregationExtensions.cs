using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.OpenApi.Writers;
using Swashbuckle.AspNetCore.Swagger;

namespace TANDJLibrary.ApiGateway;

public static class SwaggerAggregationExtensions
{
    private static readonly (string Name, string ClusterId, string Title)[] Services =
    [
        ("catalog", "catalog-cluster", "Catalog: Books"),
        ("ordering", "ordering-cluster", "Ordering: Orders and Cart"),
        ("identity", "identity-cluster", "Identity: Auth")
    ];

    public static WebApplication MapAggregatedSwagger(this WebApplication app)
    {
        app.MapGet("/", () => Results.Redirect("/swagger"));

        app.MapGet("/swagger/v1/swagger.json", async (HttpContext ctx, IHttpClientFactory httpClientFactory, IConfiguration config) =>
        {
            try
            {
                var documents = new List<(JsonObject Doc, bool IsGateway)>();
                var warnings = new List<string>();

                var gatewayDoc = GetGatewaySwaggerDocument(ctx.RequestServices);
                if (gatewayDoc is not null)
                    documents.Add((gatewayDoc, true));
                else
                    warnings.Add("Gateway swagger was not generated");

                foreach (var (_, clusterId, title) in Services)
                {
                    var json = await FetchSwaggerJsonAsync(httpClientFactory, config, clusterId);
                    if (json is null)
                    {
                        warnings.Add($"{title} is unavailable");
                        continue;
                    }

                    if (JsonNode.Parse(json) is JsonObject doc)
                        documents.Add((doc, false));
                }

                if (documents.Count == 0)
                {
                    return Results.Problem(
                        detail: "No swagger documents loaded. Start all services: docker compose up -d",
                        statusCode: StatusCodes.Status503ServiceUnavailable);
                }

                var description = "Catalog, Ordering, Identity and health checks";
                if (warnings.Count > 0)
                    description += ". Warnings: " + string.Join("; ", warnings);

                return Results.Content(MergeOpenApiDocuments(documents, description), "application/json");
            }
            catch (Exception ex)
            {
                return Results.Problem(
                    detail: $"Failed to build swagger.json: {ex.Message}",
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        });

        foreach (var (name, clusterId, _) in Services)
        {
            app.MapGet($"/swagger/{name}/v1/swagger.json", async (IHttpClientFactory httpClientFactory, IConfiguration config) =>
            {
                var json = await FetchSwaggerJsonAsync(httpClientFactory, config, clusterId);
                return json is null
                    ? Results.Problem($"Cannot load Swagger for cluster '{clusterId}'.")
                    : Results.Content(json, "application/json");
            });
        }

        return app;
    }

    public static void UseAggregatedSwaggerUi(this WebApplication app)
    {
        app.UseSwaggerUI(options =>
        {
            options.DocumentTitle = "TANDJLibrary API Gateway";
            options.RoutePrefix = "swagger";
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "All services (Catalog, Ordering, Identity, Health)");
            foreach (var (name, _, title) in Services)
                options.SwaggerEndpoint($"/swagger/{name}/v1/swagger.json", title);
            options.DisplayRequestDuration();
            options.EnableTryItOutByDefault();
            options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
        });
    }

    public static IServiceCollection AddSwaggerProxyHttpClient(this IServiceCollection services)
    {
        services.AddHttpClient("SwaggerProxy", client => client.Timeout = TimeSpan.FromSeconds(30));
        return services;
    }

    private static JsonObject? GetGatewaySwaggerDocument(IServiceProvider services)
    {
        try
        {
            var provider = services.GetService<ISwaggerProvider>();
            if (provider is null) return null;

            var document = provider.GetSwagger("v1");
            using var stream = new MemoryStream();
            using (var textWriter = new StreamWriter(stream, Encoding.UTF8, leaveOpen: true))
            {
                var jsonWriter = new OpenApiJsonWriter(textWriter);
                document.SerializeAsV3(jsonWriter);
                textWriter.Flush();
            }

            stream.Position = 0;
            using var reader = new StreamReader(stream, Encoding.UTF8);
            var json = reader.ReadToEnd();
            if (string.IsNullOrWhiteSpace(json)) return null;

            return JsonNode.Parse(json) as JsonObject;
        }
        catch
        {
            return null;
        }
    }

    private static async Task<string?> FetchSwaggerJsonAsync(
        IHttpClientFactory httpClientFactory,
        IConfiguration config,
        string clusterId)
    {
        var baseAddress = GetClusterAddress(config, clusterId);
        if (baseAddress is null) return null;

        try
        {
            var client = httpClientFactory.CreateClient("SwaggerProxy");
            var json = await client.GetStringAsync($"{baseAddress.TrimEnd('/')}/swagger/v1/swagger.json");
            return RewriteServersForGateway(json);
        }
        catch
        {
            return null;
        }
    }

    private static string MergeOpenApiDocuments(
        IReadOnlyList<(JsonObject Doc, bool IsGateway)> sources,
        string description)
    {
        var merged = new JsonObject
        {
            ["openapi"] = sources.FirstOrDefault().Doc?["openapi"]?.GetValue<string>() ?? "3.0.1",
            ["info"] = new JsonObject
            {
                ["title"] = "TANDJLibrary API Gateway",
                ["version"] = "v1",
                ["description"] = description
            },
            ["servers"] = new JsonArray { new JsonObject { ["url"] = "/" } },
            ["paths"] = new JsonObject(),
            ["components"] = new JsonObject
            {
                ["schemas"] = new JsonObject(),
                ["securitySchemes"] = new JsonObject()
            },
            ["tags"] = new JsonArray()
        };

        var paths = merged["paths"]!.AsObject();
        var components = merged["components"]!.AsObject();
        var schemas = components["schemas"]!.AsObject();
        var securitySchemes = components["securitySchemes"]!.AsObject();
        var tags = merged["tags"]!.AsArray();

        foreach (var (doc, isGatewayDoc) in sources)
        {
            if (doc["paths"] is JsonObject docPaths)
            {
                foreach (var path in docPaths)
                {
                    if (!ShouldIncludeMergedPath(path.Key, isGatewayDoc))
                        continue;

                    paths[path.Key] = path.Value?.DeepClone();
                }
            }

            if (doc["components"]?["schemas"] is JsonObject docSchemas)
            {
                foreach (var schema in docSchemas)
                {
                    var key = schemas.ContainsKey(schema.Key) ? $"{schema.Key}_2" : schema.Key;
                    schemas[key] = schema.Value?.DeepClone();
                }
            }

            if (doc["components"]?["securitySchemes"] is JsonObject docSecurity)
            {
                foreach (var scheme in docSecurity)
                    securitySchemes[scheme.Key] = scheme.Value?.DeepClone();
            }

            if (doc["tags"] is JsonArray docTags)
            {
                foreach (var tag in docTags)
                {
                    if (tag is not null)
                        tags.Add(tag.DeepClone());
                }
            }
        }

        securitySchemes["Bearer"] = new JsonObject
        {
            ["type"] = "http",
            ["scheme"] = "bearer",
            ["bearerFormat"] = "JWT",
            ["description"] = "Paste accessToken from POST /api/auth/login"
        };

        merged["security"] = new JsonArray { new JsonObject { ["Bearer"] = new JsonArray() } };
        ApplyPublicEndpointSecurity(paths);

        return merged.ToJsonString();
    }

    private static bool ShouldIncludeMergedPath(string path, bool fromGateway)
    {
        if (path is "/" || path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase))
            return false;

        if (!fromGateway && path.Equals("/health", StringComparison.OrdinalIgnoreCase))
            return false;

        return true;
    }

    private static void ApplyPublicEndpointSecurity(JsonObject paths)
    {
        foreach (var pathEntry in paths)
        {
            if (pathEntry.Value is not JsonObject pathItem) continue;

            var isPublic = pathEntry.Key.StartsWith("/health", StringComparison.OrdinalIgnoreCase)
                || pathEntry.Key.Equals("/api/books", StringComparison.OrdinalIgnoreCase)
                || pathEntry.Key.StartsWith("/api/books/", StringComparison.OrdinalIgnoreCase)
                || pathEntry.Key.Equals("/api/auth/register", StringComparison.OrdinalIgnoreCase)
                || pathEntry.Key.Equals("/api/auth/login", StringComparison.OrdinalIgnoreCase);

            foreach (var operation in pathItem)
            {
                if (operation.Value is not JsonObject operationObject) continue;
                if (operation.Key is not ("get" or "post" or "put" or "delete" or "patch" or "head" or "options"))
                    continue;

                if (isPublic)
                {
                    operationObject["security"] = new JsonArray();
                    continue;
                }

                if (pathEntry.Key.StartsWith("/api/orders", StringComparison.OrdinalIgnoreCase)
                    || pathEntry.Key.StartsWith("/api/cart", StringComparison.OrdinalIgnoreCase)
                    || operation.Key is "post" or "put" or "delete")
                {
                    operationObject["security"] = new JsonArray
                    {
                        new JsonObject { ["Bearer"] = new JsonArray() }
                    };
                }
            }
        }
    }

    private static string? GetClusterAddress(IConfiguration config, string clusterId)
    {
        foreach (var child in config.GetSection($"ReverseProxy:Clusters:{clusterId}:Destinations").GetChildren())
        {
            var address = child["Address"];
            if (!string.IsNullOrWhiteSpace(address))
                return address;
        }
        return null;
    }

    private static string RewriteServersForGateway(string openApiJson)
    {
        var node = JsonNode.Parse(openApiJson);
        if (node is null) return openApiJson;
        node["servers"] = new JsonArray { new JsonObject { ["url"] = "/" } };
        return node.ToJsonString();
    }
}
