---
title: "Setting up Watchtower safely on a Synology NAS"
description: "How I add nickfedor/watchtower to the DS218+ compose stack: the real Docker socket, no published ports, and updates only for the containers I label."
pubDate: 2026-10-18
tags:
  - Watchtower
  - Docker
  - Synology
  - homelab
  - automation
draft: false
---

The Discord URL below is a placeholder. Do not paste a real webhook into a file you might copy around.

This is the DS218+ on DSM 7.2. Docker runs in Container Manager, and the stack is a Project. The compose file is `/volume1/docker/appdata/docker-compose.yml`. `.env` sets `DOCKERCONFDIR=/volume1/docker/appdata`, `PUID=1027`, `PGID=65536`, and `TZ=America/Chicago`. Files on those shares are `dockerlimited:dockergroup`.

The Docker write-up is [Docker on my Synology DS218+, the way I actually run it](/blog/transform-your-synology-nas-with-docker-the-ultimate-guide/). This note is only Watchtower, and only the way I am willing to run it.

## Why it lives in the same compose file

Watchtower is not a second stack I start by hand. It has to see the same Docker engine as Sonarr and the rest, and I want it recreated with the project when I change the file. So it is one more service in `/volume1/docker/appdata/docker-compose.yml`, next to the apps it is allowed to touch.

The image is `nickfedor/watchtower`. `containrrr/watchtower` is archived. I do not pull that one.

Env names below are the ones in the [nickfedor Watchtower arguments](https://watchtower.nickfedor.com/v1.19.0/configuration/arguments/) as of this draft. If a name disappears in a later release, the docs win over this post.

## It needs the real socket

Watchtower does not get a read-only view of Docker. It pulls images, stops containers, and creates new ones. That is a write on the Docker API, which means the real socket:

```yaml
volumes:
  - /var/run/docker.sock:/var/run/docker.sock
```

No `:ro`. A read-only mount will not let it do the job.

Homepage on this NAS does not get that socket. It talks to a proxy, `lscr.io/linuxserver/socket-proxy`, with:

```yaml
  dockerproxy:
    image: lscr.io/linuxserver/socket-proxy:latest
    container_name: dockerproxy
    environment:
      - CONTAINERS=1
      - INFO=1
      - POST=0
    volumes:
      - /var/run/docker.sock:/var/run/docker.sock:ro
    read_only: true
    tmpfs:
      - /run
    logging:
      driver: json-file
      options:
        max-file: ${DOCKERLOGGING_MAXFILE}
        max-size: ${DOCKERLOGGING_MAXSIZE}
    restart: unless-stopped
```

`POST=0` is the point. Homepage can list containers. It cannot create or delete them. Watchtower cannot sit behind that proxy. The calls it makes are the ones the proxy is there to refuse.

A container with a writable `/var/run/docker.sock` is effectively root on the host. Anyone who gets a shell in Watchtower can drive the engine. So this service publishes nothing. No `ports:` block. I do not put it on a Cloudflare hostname. I do not give it a web UI. If I need to see what it did, I read the log over SSH.

## Opt in, or it will touch everything

With no filter, Watchtower monitors every container on the daemon. I do not want that. `WATCHTOWER_LABEL_ENABLE=true` flips the default: a container is included only when it carries

```yaml
labels:
  - com.centurylinklabs.watchtower.enable=true
```

That label goes on the container being updated, not on Watchtower. From the [container selection docs](https://watchtower.nickfedor.com/dev/getting-started/container-selection/): with label-enable set, missing the label means "leave it alone." Setting the label to `false` also leaves it alone. I use the opt-in form so a new service I add later is not updated until I say so.

I put the label on:

- radarr
- sonarr
- bazarr
- prowlarr
- seerr
- tautulli
- unpackerr
- dockerproxy
- homepage
- audiobookshelf
- dozzle

I leave it off:

- **Plex.** A recreate drops whatever is playing. I update that image when I mean to.
- **SABnzbd and qBittorrent.** Those are the download path. I don't want either of them replaced in the middle of a transfer.
- **Watchtower itself.** Self-update is a separate mechanism, and the docs are picky about cleanup while it replaces its own image. I update Watchtower on purpose, not on the 4 AM pass.

## The service

Schedule is a cron expression in `WATCHTOWER_SCHEDULE`. Six fields, seconds first. `0 0 4 * * *` is 04:00:00. `TZ` has to be set or that cron is UTC. Mine is `America/Chicago`, same as the rest of the stack.

The schedule cannot be combined with the interval option. I set one, not both.

The nickfedor scheduling page also notes that the shared GHCR bucket used by `lscr.io/linuxserver/*` can be empty for the first minute or two of each hour. `0 0 4 * * *` lands on `:00`. If a LinuxServer image never shows an update at 4:00, I move the minute, for example `0 17 4 * * *`, and I leave the seconds field at `0`.

```yaml
  watchtower:
    image: nickfedor/watchtower:latest
    container_name: watchtower
    environment:
      - TZ=${TZ}
      - "WATCHTOWER_SCHEDULE=0 0 4 * * *"
      - WATCHTOWER_CLEANUP=true
      - WATCHTOWER_LABEL_ENABLE=true
      - WATCHTOWER_INCLUDE_RESTARTING=true
    volumes:
      - /var/run/docker.sock:/var/run/docker.sock
    logging:
      driver: json-file
      options:
        max-file: ${DOCKERLOGGING_MAXFILE}
        max-size: ${DOCKERLOGGING_MAXSIZE}
    restart: unless-stopped
```

Quote the schedule line if your compose parser splits on the spaces:

```yaml
      - "WATCHTOWER_SCHEDULE=0 0 4 * * *"
```

What those do, per the current arguments page:

- `WATCHTOWER_CLEANUP=true` removes the old image after a container is updated. Named volumes are not what this flag deletes. There is a separate `WATCHTOWER_REMOVE_VOLUMES` and I am not turning that on.
- `WATCHTOWER_LABEL_ENABLE=true` is the opt-in switch above.
- `WATCHTOWER_INCLUDE_RESTARTING=true` includes containers stuck in `restarting`. Default is to skip them.

No published ports. `restart: unless-stopped` so a NAS reboot brings it back. It still only acts on the schedule.

An opted-in service looks like this. Seerr is the hotio image, same IDs as the rest of the file, config at `/volume1/docker/appdata/seerr`.

```yaml
  seerr:
    image: ghcr.io/hotio/seerr
    container_name: seerr
    restart: unless-stopped
    network_mode: ${NETWORK_MODE}
    logging:
      driver: json-file
      options:
        max-file: ${DOCKERLOGGING_MAXFILE}
        max-size: ${DOCKERLOGGING_MAXSIZE}
    ports:
      - 5055:5055
    environment:
      - PUID=${PUID}
      - PGID=${PGID}
      - TZ=${TZ}
      - UMASK=002
      - WEBUI_PORTS=5055/tcp
    volumes:
      - ${DOCKERCONFDIR}/seerr:/config
    labels:
      - com.centurylinklabs.watchtower.enable=true
```

Radarr, Sonarr, Bazarr, Prowlarr, Seerr, Tautulli, Unpackerr, dockerproxy, and Homepage get the same label. Plex, SABnzbd, and qBittorrent do not.

## Testing it before I trust the schedule

From the directory that holds the compose file:

```bash
cd /volume1/docker/appdata
sudo docker compose up -d watchtower
sudo docker logs -f watchtower
```

The log should say it is only considering labeled containers, and the next run should be 04:00 Chicago time. If it lists Plex, the label filter is not on.

A one-shot, without leaving a second Watchtower running, matches the docs' `--run-once` form. `--label-enable` is the same switch as `WATCHTOWER_LABEL_ENABLE`.

```bash
sudo docker run --rm \
  -v /var/run/docker.sock:/var/run/docker.sock \
  -e TZ=America/Chicago \
  nickfedor/watchtower \
  --run-once \
  --label-enable
```

`--rm` removes that temporary container when it exits. I do this once, read the output, and only then leave the compose service in place. I do not keep both.

## Monitor-only, if I want a warning instead of a recreate

`WATCHTOWER_MONITOR_ONLY=true` still checks for new images and can notify. It does not recreate the container. The docs note that Docker's API can still pull an image while it compares digests. Monitor-only is not "don't touch the registry." It is "don't replace the running container."

That is the mode I would run first. Add it next to the other variables:

```yaml
      - WATCHTOWER_MONITOR_ONLY=true
      - WATCHTOWER_NOTIFICATION_URL=discord://TOKEN@WEBHOOK_ID
```

`discord://TOKEN@WEBHOOK_ID` is the Shoutrrr shape from the notification docs. `TOKEN` and `WEBHOOK_ID` are placeholders. The arguments page also says `WATCHTOWER_NOTIFICATION_URL` can point at a file, which is where a real webhook belongs, not in a compose file I might commit or paste.

Per container, the same idea is the label `com.centurylinklabs.watchtower.monitor-only=true`. I would use the global switch until I have seen a few mornings of "update available" and nothing restarted.

When I turn monitor-only off, the labeled services start getting recreated at 04:00. Plex, SABnzbd, qBittorrent, and Watchtower stay out of that list.
