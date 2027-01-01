# The Worker (research.md R7). Build it from the repo root: docker build -f src/Orah.Worker/Dockerfile .

# Build stage: runs on the machine's own architecture, and builds for the target one.
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0.405 AS build
ARG TARGETARCH
WORKDIR /src

# The files that decide the SDK, the package versions and the build rules.
# .editorconfig matters too: the build enforces code style.
COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./

# Restore first, from the project files only, so Docker can reuse this layer
# until a package changes. -a takes Docker's architecture names (amd64, arm64).
COPY src/Orah.Core/Orah.Core.csproj src/Orah.Core/
COPY src/Orah.Worker/Orah.Worker.csproj src/Orah.Worker/
RUN dotnet restore src/Orah.Worker -a "$TARGETARCH"

COPY src/Orah.Core/ src/Orah.Core/
COPY src/Orah.Worker/ src/Orah.Worker/

RUN dotnet publish src/Orah.Worker --no-restore -a "$TARGETARCH" -c Release -o /out

# Runtime stage: no shell, no package manager, a non-root user (research.md R7).
FROM mcr.microsoft.com/dotnet/runtime:10.0.16-noble-chiseled
WORKDIR /app
COPY --from=build /out .
USER $APP_UID
ENTRYPOINT ["dotnet", "Orah.Worker.dll"]
