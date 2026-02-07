# Use the official .NET SDK image for build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["DwsSystem.sln", "."]
COPY ["Dws.Core/Dws.Core.csproj", "Dws.Core/"]
COPY ["Dws.Api/Dws.Api.csproj", "Dws.Api/"]

# Restore dependencies
RUN dotnet restore "Dws.Api/Dws.Api.csproj"

# Copy full source
COPY . .

# Build and publish
WORKDIR "/src/Dws.Api"
RUN dotnet publish "Dws.Api.csproj" -c Release -o /app/publish

# Use the official ASP.NET runtime image for the final stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
# Install postgresql-client for pg_isready
RUN apt-get update && apt-get install -y postgresql-client && rm -rf /var/lib/apt/lists/*
COPY --from=build /app/publish .
COPY Dws.Api/wait-for-postgres.sh /wait-for-postgres.sh
RUN chmod +x /wait-for-postgres.sh

ENTRYPOINT ["dotnet", "Dws.Api.dll"]
