# ── Stage 1: Build ───────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore first (layer cache — only re-runs when deps change)
COPY HotelBooking.Api.csproj .
RUN dotnet restore --locked-mode

# Copy everything else and publish
COPY . .
RUN dotnet publish HotelBooking.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# ── Stage 2: Runtime ──────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Non-root user for security
RUN addgroup --system appgroup && adduser --system --ingroup appgroup appuser
USER appuser

COPY --from=build /app/publish .

# Render injects PORT at runtime — default to 8080 for local docker run
ENV PORT=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "HotelBooking.Api.dll"]
