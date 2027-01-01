# The API (research.md R7). Build it from the repo root: docker build -f src/Orah.Api/Dockerfile .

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
COPY src/Orah.Infrastructure/Orah.Infrastructure.csproj src/Orah.Infrastructure/
COPY src/Orah.Api/Orah.Api.csproj src/Orah.Api/
RUN dotnet restore src/Orah.Api -a "$TARGETARCH"

COPY src/Orah.Core/ src/Orah.Core/
COPY src/Orah.Infrastructure/ src/Orah.Infrastructure/
COPY src/Orah.Api/ src/Orah.Api/

# OpenApiGenerateDocuments=false: the OpenAPI file is written by normal builds and committed.
# Writing it here would mean running the app on the build machine, which can't run a build for
# another architecture.
RUN dotnet publish src/Orah.Api --no-restore -a "$TARGETARCH" -c Release -o /out \
      -p:OpenApiGenerateDocuments=false

# Runtime stage: no shell, no package manager, a non-root user (research.md R7).
FROM mcr.microsoft.com/dotnet/aspnet:10.0.16-noble-chiseled
WORKDIR /app
COPY --from=build /out .
USER $APP_UID
# The image's default port for ASP.NET Core. compose.yaml maps it to 127.0.0.1:5080.
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Orah.Api.dll"]
