ARG DOTNET_SDK_IMAGE=mcr.microsoft.com/dotnet/sdk:10.0.405-noble
ARG DOTNET_RUNTIME_IMAGE=mcr.microsoft.com/dotnet/aspnet:10.0.16-noble
ARG DOTNET_EF_VERSION=10.0.15

FROM ${DOTNET_SDK_IMAGE} AS build
ARG DOTNET_EF_VERSION
ENV PATH="${PATH}:/root/.dotnet/tools" \
    DOTNET_NOLOGO=true \
    DOTNET_CLI_TELEMETRY_OPTOUT=true
RUN dotnet tool install --global dotnet-ef --version ${DOTNET_EF_VERSION}
WORKDIR /src
COPY Directory.Build.props ./
COPY src/ src/
COPY deploy/docker/migrator/build-bundles.sh /usr/local/bin/build-bundles.sh
RUN --mount=type=cache,id=nuget,target=/root/.nuget/packages \
    dotnet restore src/Host/Matrimony.Api/Matrimony.Api.csproj \
 && dotnet restore src/Systems/01.MemberOnboarding/Matrimony.MemberOnboarding.Infrastructure/Matrimony.MemberOnboarding.Infrastructure.csproj \
 && sed -i 's/\r$//' /usr/local/bin/build-bundles.sh \
 && bash /usr/local/bin/build-bundles.sh /src /migrations

FROM ${DOTNET_RUNTIME_IMAGE} AS runtime
LABEL org.opencontainers.image.title="matrimony-migrator" \
      org.opencontainers.image.description="Applies the EF Core migrations of every brick and system, then exits" \
      org.opencontainers.image.source="https://github.com/Abhishek-Katta-Official/Start-2"
ENV BUNDLE_ROOT=/migrations \
    DOTNET_NOLOGO=true \
    DOTNET_CLI_TELEMETRY_OPTOUT=true
COPY --from=build --chown=root:root --chmod=0755 /migrations /migrations
COPY --chown=root:root --chmod=0755 deploy/docker/migrator/run-migrations.sh /usr/local/bin/run-migrations
RUN sed -i 's/\r$//' /usr/local/bin/run-migrations
USER $APP_UID
ENTRYPOINT ["/usr/local/bin/run-migrations"]
