# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/VolcanionHRM.WebApi/VolcanionHRM.WebApi.csproj", "src/VolcanionHRM.WebApi/"]
COPY ["src/VolcanionHRM.Application/VolcanionHRM.Application.csproj", "src/VolcanionHRM.Application/"]
COPY ["src/VolcanionHRM.Domain/VolcanionHRM.Domain.csproj", "src/VolcanionHRM.Domain/"]
COPY ["src/VolcanionHRM.Infrastructure/VolcanionHRM.Infrastructure.csproj", "src/VolcanionHRM.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "src/VolcanionHRM.WebApi/VolcanionHRM.WebApi.csproj"

# Copy source code
COPY . .

# Build
WORKDIR "/src/src/VolcanionHRM.WebApi"
RUN dotnet build "VolcanionHRM.WebApi.csproj" -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish "VolcanionHRM.WebApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "VolcanionHRM.WebApi.dll"]
