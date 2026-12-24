# ======================
# Stage 1: Build
# ======================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

ARG PROJECT
ARG ASSEMBLY

WORKDIR /build

# Copying project files for better restoration (cache layer)
COPY ["src/Services/${PROJECT}/Api/${ASSEMBLY}.csproj", "src/Services/${PROJECT}/Api/"]
COPY ["src/BuildingBlocks/Application/Application.csproj", "src/BuildingBlocks/Application/"]
COPY ["src/BuildingBlocks/AspNet/AspNet.csproj", "src/BuildingBlocks/AspNet/"]
COPY ["src/BuildingBlocks/Persistence/Persistence.csproj", "src/BuildingBlocks/Persistence/"]

# Copying related projects. There is no problem if project not exists
COPY ["src/Services/${PROJECT}/Application/${PROJECT}.Application.csproj", "src/Services/${PROJECT}/Application/"]
COPY ["src/Services/${PROJECT}/Domain/${PROJECT}.Domain.csproj", "src/Services/${PROJECT}/Domain/"]
COPY ["src/Services/${PROJECT}/Infrastructure/${PROJECT}.Infrastructure.csproj", "src/Services/${PROJECT}/Infrastructure/"]

RUN dotnet restore "src/Services/${PROJECT}/Api/${ASSEMBLY}.csproj"

# Copy other sources
COPY . .

WORKDIR /build/src/Services/${PROJECT}/Api
RUN dotnet build "${ASSEMBLY}.csproj" -c Release -o /app/build

# ======================
# Stage 2: Publish
# ======================
FROM build AS publish
ARG ASSEMBLY
RUN dotnet publish "${ASSEMBLY}.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ======================
# Stage 3: Runtime
# ======================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

ARG ASSEMBLY
ENV ASSEMBLY=${ASSEMBLY}

WORKDIR /app

COPY --from=publish /app/publish .

ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_HTTP_PORTS=80
EXPOSE 80

ENTRYPOINT ["dotnet", "$ASSEMBLY.dll"]
