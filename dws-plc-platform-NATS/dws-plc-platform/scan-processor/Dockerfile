FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ScanProcessor.csproj", "."]
RUN dotnet restore "./ScanProcessor.csproj"
COPY . .
WORKDIR "/src/"
RUN dotnet build "ScanProcessor.csproj" -c Release -o /app/build
FROM build AS publish
RUN dotnet publish "ScanProcessor.csproj" -c Release -o /app/publish
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ScanProcessor.dll"]
