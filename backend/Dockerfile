# Multi-stage Dockerfile for .NET 8 Web API
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and csproj files
COPY QRMenu.sln ./
COPY src/API/API.csproj src/API/
COPY src/Application/Application.csproj src/Application/
COPY src/Core/Core.csproj src/Core/
COPY src/Infrastructure/Infrastructure.csproj src/Infrastructure/

# Restore NuGet packages
RUN dotnet restore

# Copy all source code
COPY . .

# Build and publish release binaries
WORKDIR /src/src/API
RUN dotnet publish -c Release -o /app/publish

# Runtime Image Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "API.dll"]
