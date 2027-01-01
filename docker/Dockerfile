# ======================
# Stage 1: Build
# ======================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

ARG PROJECT
ARG ASSEMBLY

WORKDIR /build

# TargetFramework فقط در این فایل است؛ بدون آن restore شکست می‌خورد
COPY Directory.Build.props ./

# The entire BuildingBlocks and the entire service folder (it works regardless of how many projects each service contains)
COPY src/BuildingBlocks/ src/BuildingBlocks/
COPY src/Services/${PROJECT}/ src/Services/${PROJECT}/

RUN dotnet restore "src/Services/${PROJECT}/Api/${ASSEMBLY}.csproj"

WORKDIR /build/src/Services/${PROJECT}/Api
RUN dotnet build "${ASSEMBLY}.csproj" -c Release -o /app/build --no-restore

# ======================
# Stage 2: Publish
# ======================
FROM build AS publish
ARG ASSEMBLY
RUN dotnet publish "${ASSEMBLY}.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ======================
# Stage 3: Runtime
# ======================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

ARG ASSEMBLY
ENV ASSEMBLY=${ASSEMBLY}

# curl for healthcheck (no base image)
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=publish /app/publish .

# .NET 8 default port 8080, no root required
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

# Non-root user in the official .NET 8 image
USER app

# Shell + exec form: Variables are expanded, and `dotnet` remains PID 1 (it receives SIGTERM)
ENTRYPOINT ["sh", "-c", "exec dotnet \"${ASSEMBLY}.dll\""]