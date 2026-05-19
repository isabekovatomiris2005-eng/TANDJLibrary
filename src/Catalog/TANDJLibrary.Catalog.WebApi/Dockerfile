FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["TANDJLibrary.sln", "."]
COPY ["src/Shared/TANDJLibrary.Shared.Contracts/TANDJLibrary.Shared.Contracts.csproj", "src/Shared/TANDJLibrary.Shared.Contracts/"]
COPY ["src/Shared/TANDJLibrary.Shared.Exceptions/TANDJLibrary.Shared.Exceptions.csproj", "src/Shared/TANDJLibrary.Shared.Exceptions/"]
COPY ["src/Catalog/TANDJLibrary.Catalog.Domain/TANDJLibrary.Catalog.Domain.csproj", "src/Catalog/TANDJLibrary.Catalog.Domain/"]
COPY ["src/Catalog/TANDJLibrary.Catalog.Application/TANDJLibrary.Catalog.Application.csproj", "src/Catalog/TANDJLibrary.Catalog.Application/"]
COPY ["src/Catalog/TANDJLibrary.Catalog.Infrastructure/TANDJLibrary.Catalog.Infrastructure.csproj", "src/Catalog/TANDJLibrary.Catalog.Infrastructure/"]
COPY ["src/Catalog/TANDJLibrary.Catalog.WebApi/TANDJLibrary.Catalog.WebApi.csproj", "src/Catalog/TANDJLibrary.Catalog.WebApi/"]
RUN dotnet restore "src/Catalog/TANDJLibrary.Catalog.WebApi/TANDJLibrary.Catalog.WebApi.csproj"
COPY . .
RUN dotnet publish "src/Catalog/TANDJLibrary.Catalog.WebApi/TANDJLibrary.Catalog.WebApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 5001
ENV ASPNETCORE_URLS=http://+:5001
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TANDJLibrary.Catalog.WebApi.dll"]
