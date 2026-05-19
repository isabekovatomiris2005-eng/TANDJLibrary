FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["TANDJLibrary.sln", "."]
COPY ["src/Shared/TANDJLibrary.Shared.Exceptions/TANDJLibrary.Shared.Exceptions.csproj", "src/Shared/TANDJLibrary.Shared.Exceptions/"]
COPY ["src/Identity/TANDJLibrary.Identity.Domain/TANDJLibrary.Identity.Domain.csproj", "src/Identity/TANDJLibrary.Identity.Domain/"]
COPY ["src/Identity/TANDJLibrary.Identity.Application/TANDJLibrary.Identity.Application.csproj", "src/Identity/TANDJLibrary.Identity.Application/"]
COPY ["src/Identity/TANDJLibrary.Identity.Infrastructure/TANDJLibrary.Identity.Infrastructure.csproj", "src/Identity/TANDJLibrary.Identity.Infrastructure/"]
COPY ["src/Identity/TANDJLibrary.Identity.WebApi/TANDJLibrary.Identity.WebApi.csproj", "src/Identity/TANDJLibrary.Identity.WebApi/"]
RUN dotnet restore "src/Identity/TANDJLibrary.Identity.WebApi/TANDJLibrary.Identity.WebApi.csproj"
COPY . .
RUN dotnet publish "src/Identity/TANDJLibrary.Identity.WebApi/TANDJLibrary.Identity.WebApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 5003
ENV ASPNETCORE_URLS=http://+:5003
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TANDJLibrary.Identity.WebApi.dll"]
