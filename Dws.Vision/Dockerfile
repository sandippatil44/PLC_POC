FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["DwsSystem.sln", "."]
COPY ["Dws.Core/Dws.Core.csproj", "Dws.Core/"]
COPY ["Dws.Vision/Dws.Vision.csproj", "Dws.Vision/"]

# Restore dependencies
RUN dotnet restore "Dws.Vision/Dws.Vision.csproj"

# Copy full source
COPY . .

# Build and publish
WORKDIR "/src/Dws.Vision"
RUN dotnet publish "Dws.Vision.csproj" -c Release -o /app/publish

# Final runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# No longer needed as we removed System.Drawing.Common
# RUN apt-get update && apt-get install -y libgdiplus && rm -rf /var/lib/apt/lists/*

ENTRYPOINT ["dotnet", "Dws.Vision.dll"]
