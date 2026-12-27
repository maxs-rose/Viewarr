#!/bin/sh
# Runs as root to set up the user for PUID and PGID, then starts Viewarr as that user.
set -eu

# Started with `docker run --user`, so there is no other user to switch to.
if [ "$(id -u)" -ne 0 ]; then
    exec dotnet /app/Viewarr.dll
fi

# The fallbacks are those of appsettings.json, relative to /app.
state="${Downloads__DhtStatePath:-data/dht}"
downloads="${Downloads__DefaultPath:-downloads}"

mkdir -p "$state"
state="$(realpath "$state")"

# IDs that the image already has keep their names.
if ! getent group "$PGID" >/dev/null; then
    groupadd --gid "$PGID" viewarr
fi
if ! getent passwd "$PUID" >/dev/null; then
    useradd --uid "$PUID" --gid "$PGID" --home-dir "$state" --no-create-home --shell /usr/sbin/nologin viewarr
fi

# Not recursive, in case the state shares a directory with other files.
chown "$PUID:$PGID" "$state"
for file in "$state/dht.dat" "$state/dht6.dat"; do
    if [ -e "$file" ]; then chown "$PUID:$PGID" "$file"; fi
done

# An existing download directory belongs to whoever mounted it, so its owner is left alone.
if [ ! -e "$downloads" ]; then
    mkdir -p "$downloads"
    chown "$PUID:$PGID" "$downloads"
elif ! gosu "$PUID:$PGID" test -w "$downloads"; then
    echo "WARNING: $PUID:$PGID cannot write to $downloads, so downloads will fail. Check its owner, and that it is the path you mounted." >&2
fi

exec gosu "$PUID:$PGID" dotnet /app/Viewarr.dll
