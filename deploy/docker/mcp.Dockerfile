ARG DOTNET_SDK_IMAGE=mcr.microsoft.com/dotnet/sdk:10.0.405-noble
ARG DOTNET_RUNTIME_IMAGE=mcr.microsoft.com/dotnet/aspnet:10.0.16-noble-chiseled-extra

FROM ${DOTNET_SDK_IMAGE} AS build
WORKDIR /src
COPY Directory.Build.props ./
COPY src/ src/
RUN --mount=type=cache,id=nuget,target=/root/.nuget/packages \
    dotnet restore src/Host/Matrimony.Mcp/Matrimony.Mcp.csproj
RUN --mount=type=cache,id=nuget,target=/root/.nuget/packages \
    dotnet publish src/Host/Matrimony.Mcp/Matrimony.Mcp.csproj \
      --configuration Release --no-restore --output /app /p:UseAppHost=false \
 && rm -f /app/appsettings.Development.json \
 && mkdir -p /app-data/files

FROM ${DOTNET_RUNTIME_IMAGE} AS runtime
LABEL org.opencontainers.image.title="matrimony-mcp" \
      org.opencontainers.image.description="Matrimony MCP host (Streamable HTTP at /mcp)" \
      org.opencontainers.image.source="https://github.com/Abhishek-Katta-Official/Start-2"
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_FORWARDEDHEADERS_ENABLED=true \
    DOTNET_NOLOGO=true \
    DOTNET_CLI_TELEMETRY_OPTOUT=true
COPY --from=build --chown=root:root --chmod=0755 /app ./
COPY --from=build --chown=1654:1654 /app-data /app/App_Data
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Matrimony.Mcp.dll"]
