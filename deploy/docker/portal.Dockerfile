ARG NODE_IMAGE=node:24.24.0-alpine3.24
ARG NGINX_IMAGE=nginxinc/nginx-unprivileged:1.31.7-alpine3.24-slim

FROM ${NODE_IMAGE} AS dependencies
WORKDIR /src
ENV CI=true \
    EXPO_NO_TELEMETRY=1 \
    PLAYWRIGHT_SKIP_BROWSER_DOWNLOAD=1 \
    npm_config_fund=false \
    npm_config_audit=false
COPY package.json package-lock.json ./
COPY apps/public-portal/package.json apps/public-portal/
COPY apps/data-entry-portal/package.json apps/data-entry-portal/
COPY apps/metadata-portal/package.json apps/metadata-portal/
COPY packages/api-client/package.json packages/api-client/
COPY packages/config/package.json packages/config/
COPY packages/ui/package.json packages/ui/
RUN --mount=type=cache,id=npm,target=/root/.npm npm ci --ignore-scripts

FROM dependencies AS build
ARG PORTAL
ARG EXPO_PUBLIC_API_URL=""
ENV EXPO_PUBLIC_API_URL=${EXPO_PUBLIC_API_URL} \
    NODE_ENV=production
RUN test -n "${PORTAL}" || (echo "PORTAL build argument is required" && exit 1)
COPY packages/ packages/
COPY apps/${PORTAL}/ apps/${PORTAL}/
WORKDIR /src/apps/${PORTAL}
RUN npx expo export --platform web --output-dir /out

FROM ${NGINX_IMAGE} AS runtime
ARG PORTAL
LABEL org.opencontainers.image.title="matrimony-${PORTAL}" \
      org.opencontainers.image.description="Matrimony ${PORTAL} web build served by unprivileged nginx" \
      org.opencontainers.image.source="https://github.com/Abhishek-Katta-Official/Start-2"
ENV NGINX_ENTRYPOINT_QUIET_LOGS=1
USER 0
RUN apk upgrade --no-cache
COPY --chown=root:root --chmod=0644 deploy/docker/nginx/portal.conf /etc/nginx/conf.d/default.conf
COPY --from=build --chown=root:root /out /usr/share/nginx/html
USER 101
EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=3s --retries=3 CMD wget -q -O /dev/null http://127.0.0.1:8080/healthz || exit 1
