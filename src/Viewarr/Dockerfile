# Build from the repository root: docker build -f src/Viewarr/Dockerfile -t viewarr .

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
RUN apt-get update \
    && apt-get install -y --no-install-recommends gosu \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# The .NET SDK plus what src/Aria2/Native needs: zig, and the OpenSSL headers that aria2 links against.
# The matching libssl runtime library already ships in the aspnet image.
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS toolchain
ARG TARGETARCH
# Keep in step with minimum_zig_version in src/Aria2/Native/build.zig.zon.
# The checksums come from https://ziglang.org/download/index.json
ARG ZIG_VERSION=0.15.2
ARG ZIG_SHA256_AMD64=02aa270f183da276e5b5920b1dac44a63f1a49e55050ebde3aecc9eb82f93239
ARG ZIG_SHA256_ARM64=958ed7d1e00d0ea76590d27666efbf7a932281b3d7ba0c6b01b0ff26498f667f
RUN apt-get update \
    && apt-get install -y --no-install-recommends libssl-dev xz-utils \
    && rm -rf /var/lib/apt/lists/*
RUN set -eu; \
    case "${TARGETARCH:-$(dpkg --print-architecture)}" in \
        amd64) arch=x86_64; sha="$ZIG_SHA256_AMD64" ;; \
        arm64) arch=aarch64; sha="$ZIG_SHA256_ARM64" ;; \
        *) echo "Unsupported architecture: $TARGETARCH" >&2; exit 1 ;; \
    esac; \
    curl -fsSL --retry 3 -o /tmp/zig.tar.xz "https://ziglang.org/download/${ZIG_VERSION}/zig-${arch}-linux-${ZIG_VERSION}.tar.xz"; \
    echo "${sha}  /tmp/zig.tar.xz" | sha256sum -c -; \
    mkdir /opt/zig; \
    tar -xJf /tmp/zig.tar.xz -C /opt/zig --strip-components=1; \
    ln -s /opt/zig/zig /usr/local/bin/zig; \
    rm /tmp/zig.tar.xz; \
    zig version
# Zig does not search the system directories once the target names a glibc version (see ZigArgs below), so collect
# OpenSSL in a prefix of its own. That also keeps the system glibc headers away from the ones that zig brings.
RUN mkdir -p /opt/openssl/include /opt/openssl/lib \
    && cp -r /usr/include/openssl /opt/openssl/include/ \
    && cp -r /usr/include/*-linux-gnu/openssl /opt/openssl/include/ \
    && ln -s /usr/lib/*-linux-gnu/libssl.so /usr/lib/*-linux-gnu/libcrypto.so /opt/openssl/lib/

FROM toolchain AS build
ARG BUILD_CONFIGURATION=Release
# Read by Aria2.csproj.
# -Dcpu: without it zig targets the CPU of the build machine, and the image could crash elsewhere.
# -Dtarget: 2.42 is the newest glibc that zig 0.15.2 knows. The image has a newer one, which runs such binaries fine,
#           but zig warns when it has to fall back by itself.
ENV ZigArgs="-Dcpu=baseline -Dtarget=native-native-gnu.2.42 --search-prefix /opt/openssl"
WORKDIR /repo
COPY ["Directory.Build.props", "./"]
# The native library is slow to compile, so it gets its own layer that only changes with its sources.
COPY ["src/Aria2/Aria2.csproj", "src/Aria2/"]
COPY ["src/Aria2/Native/", "src/Aria2/Native/"]
# A shared library links even when symbols are missing, and would only fail once loaded, so ldd checks for that here.
RUN --mount=type=cache,target=/root/.cache/zig \
    --mount=type=cache,target=/repo/src/Aria2/Native/.zig-cache \
    dotnet msbuild "src/Aria2/Aria2.csproj" -t:BuildZig -p:Configuration=$BUILD_CONFIGURATION \
    && ldd -r src/Aria2/Native/zig-out/*/lib/libaria2.so > /tmp/ldd.txt 2>&1 \
    && ! grep -E "undefined symbol|not found" /tmp/ldd.txt
COPY ["src/Viewarr/Viewarr.csproj", "src/Viewarr/"]
RUN dotnet restore "src/Viewarr/Viewarr.csproj"
# Only what the API needs, so that frontend changes don't rebuild it.
COPY ["src/Aria2/", "src/Aria2/"]
COPY ["src/Viewarr/", "src/Viewarr/"]
WORKDIR "/repo/src/Viewarr"
RUN dotnet build "./Viewarr.csproj" -c $BUILD_CONFIGURATION -o /app/build
# The frontend generates its API client from this spec. OpenApiExportPath in Viewarr.csproj decides where it goes.
RUN mkdir -p ../Viewarr.Web \
    && dotnet /app/build/Viewarr.dll --export-openapi-docs true \
    && test -s ../Viewarr.Web/viewarr.json

FROM node:24-slim AS frontend
RUN npm install -g pnpm@11.9.0
WORKDIR /web
COPY ["src/Viewarr.Web/package.json", "src/Viewarr.Web/pnpm-lock.yaml", "src/Viewarr.Web/pnpm-workspace.yaml", "./"]
RUN pnpm install --frozen-lockfile
COPY ["src/Viewarr.Web/", "./"]
COPY --from=build /repo/src/Viewarr.Web/viewarr.json ./
RUN pnpm build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Viewarr.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
COPY --from=frontend /web/dist ./wwwroot
# Starts as root, and switches to PUID and PGID before running the app.
COPY --chmod=755 ["src/Viewarr/entrypoint.sh", "/entrypoint.sh"]
ENV PUID=1000 PGID=1000
ENTRYPOINT ["/entrypoint.sh"]
