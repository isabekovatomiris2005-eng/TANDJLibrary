FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["TANDJLibrary.sln", "."]
COPY ["src/Shared/TANDJLibrary.Shared.Contracts/TANDJLibrary.Shared.Contracts.csproj", "src/Shared/TANDJLibrary.Shared.Contracts/"]
COPY ["src/Shared/TANDJLibrary.Shared.Exceptions/TANDJLibrary.Shared.Exceptions.csproj", "src/Shared/TANDJLibrary.Shared.Exceptions/"]
COPY ["src/Ordering/TANDJLibrary.Ordering.Domain/TANDJLibrary.Ordering.Domain.csproj", "src/Ordering/TANDJLibrary.Ordering.Domain/"]
COPY ["src/Ordering/TANDJLibrary.Ordering.Application/TANDJLibrary.Ordering.Application.csproj", "src/Ordering/TANDJLibrary.Ordering.Application/"]
COPY ["src/Ordering/TANDJLibrary.Ordering.Infrastructure/TANDJLibrary.Ordering.Infrastructure.csproj", "src/Ordering/TANDJLibrary.Ordering.Infrastructure/"]
COPY ["src/Ordering/TANDJLibrary.Ordering.WebApi/TANDJLibrary.Ordering.WebApi.csproj", "src/Ordering/TANDJLibrary.Ordering.WebApi/"]
RUN dotnet restore "src/Ordering/TANDJLibrary.Ordering.WebApi/TANDJLibrary.Ordering.WebApi.csproj"
COPY . .
RUN dotnet publish "src/Ordering/TANDJLibrary.Ordering.WebApi/TANDJLibrary.Ordering.WebApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 5002
ENV ASPNETCORE_URLS=http://+:5002
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TANDJLibrary.Ordering.WebApi.dll"]
