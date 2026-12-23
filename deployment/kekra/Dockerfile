# Layers the patched server over the official image, keeping its jellyfin-ffmpeg.
# Pushing the same tag, e.g. 12.4.0-kekra5, to kramerc/jellyfin-web and then to kramerc/jellyfin publishes ghcr.io/kramerc/jellyfin.
# The web client comes from a sibling checkout of kramerc/jellyfin-web, built with: npm ci && npm run build:production
# To build locally from the repository root:
#   docker build -f deployment/kekra/Dockerfile --build-context web=../jellyfin-web/dist -t jellyfin-kekra:12.4.0-kekra2 .
# The base must be the same Jellyfin version as this branch.
ARG BASE=jellyfin/jellyfin@sha256:fea863d0cd9ec445985d9c75fc6ed64e38a1d2766cf0c250a33d553f4fc1b771

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS source
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1
WORKDIR /src
COPY . .

FROM source AS test
RUN dotnet test tests/Jellyfin.Api.Tests/Jellyfin.Api.Tests.csproj
RUN dotnet test tests/Jellyfin.Controller.Tests/Jellyfin.Controller.Tests.csproj

FROM source AS publish
RUN dotnet publish Jellyfin.Server --configuration Release --self-contained --runtime linux-x64 --output /out -p:DebugSymbols=false -p:DebugType=none

FROM ${BASE}
RUN rm -rf /jellyfin/jellyfin-web
COPY --from=publish /out/ /jellyfin/
COPY --from=web / /jellyfin/jellyfin-web/
