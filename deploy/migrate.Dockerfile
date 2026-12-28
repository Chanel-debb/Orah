# The migration step (research.md R6, ADR 0024). It applies the EF Core migrations once, then
# exits. The API and Worker start only after it succeeds, and they never migrate themselves.
# Build it from the repo root: docker build -f deploy/migrate.Dockerfile .

# Build stage: runs on the machine's own architecture, and builds the bundle for the target one.
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0.405 AS build
ARG TARGETARCH
WORKDIR /src

# The files that decide the SDK, the tools, the package versions and the build rules.
# .editorconfig matters too: the build enforces code style.
COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY .config/dotnet-tools.json .config/
RUN dotnet tool restore

# Restore first, from the project files only, so Docker can reuse this layer
# until a package changes.
COPY src/Orah.Core/Orah.Core.csproj src/Orah.Core/
COPY src/Orah.Infrastructure/Orah.Infrastructure.csproj src/Orah.Infrastructure/
RUN dotnet restore src/Orah.Infrastructure

COPY src/Orah.Core/ src/Orah.Core/
COPY src/Orah.Infrastructure/ src/Orah.Infrastructure/

# Docker names architectures amd64 and arm64; .NET names them x64 and arm64.
# EF creates the context while it builds the bundle, so the design-time factory needs a
# connection string. It never connects, so a placeholder is enough, and it is set for this
# command only: the real one comes from the environment when the bundle runs.
RUN case "$TARGETARCH" in \
      amd64) rid=linux-x64 ;; \
      arm64) rid=linux-arm64 ;; \
      *) echo "Unsupported architecture: $TARGETARCH" >&2; exit 1 ;; \
    esac \
    && ConnectionStrings__Orah="Host=placeholder" dotnet ef migrations bundle \
      --project src/Orah.Infrastructure \
      --configuration Release \
      --target-runtime "$rid" \
      --output /out/efbundle

# Runtime stage: no shell, no package manager (research.md R7).
FROM mcr.microsoft.com/dotnet/runtime:10.0.16-noble-chiseled
WORKDIR /app
COPY --from=build /out/efbundle .
# The non-root user that the chiseled images provide.
USER $APP_UID
# The bundle reads ConnectionStrings__Orah through the design-time factory.
ENTRYPOINT ["./efbundle"]
