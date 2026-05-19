FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["src/Shared/TANDJLibrary.Shared.Exceptions/TANDJLibrary.Shared.Exceptions.csproj", "src/Shared/TANDJLibrary.Shared.Exceptions/"]
COPY ["src/ApiGateway/TANDJLibrary.ApiGateway/TANDJLibrary.ApiGateway.csproj", "src/ApiGateway/TANDJLibrary.ApiGateway/"]
RUN dotnet restore "src/ApiGateway/TANDJLibrary.ApiGateway/TANDJLibrary.ApiGateway.csproj"
COPY . .
RUN dotnet publish "src/ApiGateway/TANDJLibrary.ApiGateway/TANDJLibrary.ApiGateway.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TANDJLibrary.ApiGateway.dll"]
