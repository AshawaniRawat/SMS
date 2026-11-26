# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS restore
WORKDIR /src
COPY backend/Directory.Build.props backend/
COPY backend/src/SchoolERP.Api/SchoolERP.Api.csproj backend/src/SchoolERP.Api/
COPY backend/src/SchoolERP.Application/SchoolERP.Application.csproj backend/src/SchoolERP.Application/
COPY backend/src/SchoolERP.Domain/SchoolERP.Domain.csproj backend/src/SchoolERP.Domain/
COPY backend/src/SchoolERP.Infrastructure/SchoolERP.Infrastructure.csproj backend/src/SchoolERP.Infrastructure/
COPY backend/src/SchoolERP.Shared/SchoolERP.Shared.csproj backend/src/SchoolERP.Shared/
RUN dotnet restore backend/src/SchoolERP.Api/SchoolERP.Api.csproj

FROM restore AS publish
ARG APP_VERSION=local
COPY backend/src backend/src
RUN dotnet publish backend/src/SchoolERP.Api/SchoolERP.Api.csproj -c Release --no-restore -o /app/publish \
    /p:UseAppHost=false /p:SourceRevisionId=${APP_VERSION}

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_HTTP_PORTS=8080 \
    DOTNET_EnableDiagnostics=0
ARG APP_VERSION=local
ENV APP_VERSION=${APP_VERSION}
LABEL org.opencontainers.image.title="SchoolERP API"
COPY --from=publish --chown=$APP_UID:$APP_UID /app/publish .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["sh", "-c", "exec dotnet SchoolERP.Api.dll --urls http://0.0.0.0:${PORT:-8080}"]
