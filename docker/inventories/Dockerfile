# ======================
# Stage 1: Build
# ======================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /build

# Copying project files for better restoration (cache layer)
COPY ["src/Services/Inventories/Api/Inventories.Api.csproj", "src/Services/Inventories/Api/"]

RUN dotnet restore "src/Services/Inventories/Api/Inventories.Api.csproj"

# Copy other sources
COPY . .

WORKDIR /build/src/Services/Inventories/Api
RUN dotnet build "Inventories.Api.csproj" -c Release -o /app/build

# ======================
# Stage 2: Publish
# ======================
FROM build AS publish
RUN dotnet publish "Inventories.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ======================
# Stage 3: Runtime
# ======================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=publish /app/publish .

ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_HTTP_PORTS=80
EXPOSE 80

ENTRYPOINT ["dotnet", "Inventories.Api.dll"]
