# ======================
# Stage 1: Build
# ======================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /build

# Copying project files for better restoration (cache layer)
COPY ["src/Services/Orders/Api/Orders.Api.csproj", "src/Services/Orders/Api/"]
COPY ["src/Services/Orders/Application/Orders.Application.csproj", "src/Services/Orders/Application/"]
COPY ["src/Services/Orders/Domain/Orders.Domain.csproj", "src/Services/Orders/Domain/"]
COPY ["src/Services/Orders/Infrastructure/Orders.Infrastructure.csproj", "src/Services/Orders/Infrastructure/"]

RUN dotnet restore "src/Services/Orders/Api/Orders.Api.csproj"

# Copy other sources
COPY . .

WORKDIR /build/src/Services/Orders/Api
RUN dotnet build "Orders.Api.csproj" -c Release -o /app/build

# ======================
# Stage 2: Publish
# ======================
FROM build AS publish
RUN dotnet publish "Orders.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ======================
# Stage 3: Runtime
# ======================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=publish /app/publish .

ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_HTTP_PORTS=80
EXPOSE 80

ENTRYPOINT ["dotnet", "Orders.Api.dll"]
