---
title: "Docker on my Synology DS218+, the way I actually run it"
description: "How I run Docker, compose, and the media stack on a DS218+, including permissions, updates, and the mistakes I had to catch."
pubDate: 2026-10-04
tags:
  - Synology
  - Docker
  - homelab
  - automation
draft: false
image: /images/blog/synology-docker-guide/hero.jpg
imageAlt: "Illustration of a Synology NAS with whale-and-container icons around it."
---

If you only use a Synology NAS for file storage or Plex, Docker is how you run the rest of the stack in a way you can reproduce. This is the setup I ended up with on a DS218+, in Container Manager, with a compose file and a .env.

## The project

Docker on this NAS is Container Manager, on DSM 7.2. The stack is one project, arr-compose. I don't build it with the create-container form.

The file is `docker-compose.yml`. A `.env` sits beside it. On the NAS that pair lives in `/volume1/docker/appdata/`. `DOCKERCONFDIR` is that directory, and each app's config is a folder under it. Media and downloads are `/volume1/data`. `DOCKERSTORAGEDIR` points there.

In the [homelab repo](https://github.com/theaielwaste/homelab) the file is `compose/docker-compose.yml`. `.env` is not committed. `.env.example` is the template.

## .env

```
COMPOSE_PROJECT_NAME=arr-compose
DOCKERCONFDIR=/volume1/docker/appdata
DOCKERSTORAGEDIR=/volume1/data
PUID=1027
PGID=65536
TZ=America/Chicago
NETWORK_MODE=bridge
DOCKERLOGGING_MAXFILE=10
DOCKERLOGGING_MAXSIZE=200k
PLEX_CLAIM_TOKEN=
PLEX_VERSION=docker
QBITTORRENT_WEBUI_PORT=8090
```

`1027` and `65536` are this box: user `dockerlimited`, group `dockergroup`, from `id`. `TZ` is `America/Chicago`. `PLEX_CLAIM_TOKEN` is only for the first start. After the server is claimed I leave it blank. The linuxserver Plex image reads that value as `PLEX_CLAIM`, and it reads `PLEX_VERSION` as `VERSION`. `HOMEPAGE_ALLOWED_HOSTS` is the NAS address on port 3000. That address stays in `.env`.

## What the file runs

Radarr, Sonarr, Bazarr, Prowlarr, SABnzbd, qBittorrent, Seerr, Tautulli, Unpackerr, Plex, dockerproxy, Homepage, Audiobookshelf, Dozzle, and Watchtower.

Pi-hole and cloudflared are on the NAS too. They're not in this file. Dozzle and Audiobookshelf are.

Radarr, Sonarr, Bazarr, Prowlarr, Seerr, Tautulli, and Unpackerr set `UMASK=002` along with `PUID`, `PGID`, and `TZ`. SABnzbd and qBittorrent set `PUID`, `PGID`, and `TZ`. Audiobookshelf uses `user: ${PUID}:${PGID}` instead of those env names. Its port is 13378. Books are `${DOCKERSTORAGEDIR}/media/audiobooks`. Podcasts are `${DOCKERSTORAGEDIR}/media/podcasts`.

Seerr is `ghcr.io/hotio/seerr` on port 5055. Unpackerr is `ghcr.io/hotio/unpackerr`. I don't run Readarr. It was retired in June 2025. I don't run Huntarr or Overseerr. Huntarr was pulled in February 2026 after an API-key leak. If you ran it, rotate the arr API keys it had.

`NETWORK_MODE=bridge` is Docker's default bridge. Those containers do not resolve each other by Compose service name. Sonarr and Radarr use the NAS address and the published port. qBittorrent's web UI is 8090. Its listen port is 9854, TCP and UDP. SABnzbd's host port is 8775.

dockerproxy and Homepage do not set `network_mode`. Homepage calls `dockerproxy:2375`. `depends_on` only orders the start. It does not wait until the proxy is ready. dockerproxy is `lscr.io/linuxserver/socket-proxy`. The socket is read-only, with `CONTAINERS=1`, `INFO=1`, and `POST=0`. It publishes no ports. Homepage does not mount `docker.sock`.

Dozzle is `amir20/dozzle` on host port 8892. Auth is off. The socket is read-only, and container actions are off.

Plex is `linuxserver/plex` with `network_mode: host` and no `ports:` block. Host mode ignores a ports list. It mounts `${DOCKERSTORAGEDIR}/media` at `/data/media`. Plex is not on the Cloudflare tunnel.

Every service uses the json-file log driver, capped by `DOCKERLOGGING_MAXFILE` and `DOCKERLOGGING_MAXSIZE`. Restart is `unless-stopped`, except SABnzbd and Plex, which are `always`.

Watchtower is `nickfedor/watchtower`. `containrrr/watchtower` is archived. I don't pull that image. Watchtower only updates a container labeled `com.centurylinklabs.watchtower.enable=true`. I leave that label off Plex, SABnzbd, qBittorrent, and Watchtower. The other services in the file have it, including Dozzle and Audiobookshelf.

## Paths

Sonarr, Radarr, SABnzbd, qBittorrent, and Unpackerr mount `/volume1/data` at `/data`. The download and the library are one filesystem, so the import is a hardlink or a move. I don't use remote path mappings.

SABnzbd writes `/data/usenet/incomplete-downloads` and `/data/usenet/downloads`. A category is a folder under the completed path. `tv` is `/data/usenet/downloads/tv`, not another mount.

qBittorrent saves to `/data/torrents`. Movies are `/data/torrents/movies`. TV is `/data/torrents/tv`.

Bazarr and Plex mount only `/volume1/data/media` at `/data/media`. They don't see the download folders.

This is the [TRaSH single-share layout](https://trash-guides.info/File-and-Folder-Structure/).

In qBittorrent the seeding limit action is Pause/Stop. It is not Remove. If the torrent is removed when it hits the ratio, the files can be gone before Sonarr or Radarr imports them. I don't set a post-import category that moves the download. The import hardlinks into the library. Moving the files breaks that.

## Permissions, and the mistakes

The containers run as `dockerlimited:dockergroup`. Files on those shares are owned by that user and group. I don't chmod 777 the share to clear an error.

SABnzbd hit permission denied on the old `/downloads` path. The fix was the mount above: the whole share at `/data`, and the category folders relative to that.

Radarr said the directory does not appear to exist inside the container. On the NAS, it does. Inside the container the share is `/data`, not `/volume1/data`. The download client had reported a host path. I fixed the category save path. I didn't add a remote path map over it.

qBittorrent was removing completed downloads. I set the seeding limit action to Pause/Stop. Then it moved everything into an `imported` folder and stopped seeding. That came from the post-import category. Set location, then Force recheck, put the files back where the import could see them.

Homepage had the Docker socket. It talks to dockerproxy now, and that proxy has writes turned off.

I also had to throw out corrections that weren't this machine. My `PUID` and `PGID` are 1027 and 65536, not 1026 and 100. qBittorrent is 8090 in `.env` and 8090 in the compose file. The Plex variables on the linuxserver image are `PLEX_CLAIM` and `VERSION`. The command is `docker compose`, not `docker-compose`.

That night is [I fixed my homelab with an AI assistant](/blog/i-fixed-my-homelab-with-an-ai-assistant/).

## Updates

From the directory that holds the compose file:

```bash
sudo docker compose pull
sudo docker compose up -d
```

The appdata folders stay. The data share stays. Pulling `:latest` again is not a rollback. The tag points at whatever was just published.

Watchtower runs at 04:00 America/Chicago. The cron is `0 0 4 * * *`, seconds first. `TZ` has to be set or that line is UTC. I update Plex, SABnzbd, qBittorrent, and Watchtower when I mean to, not on that pass.

## What I publish

The router does not forward ports. Remote HTTP for the names I publish is a Cloudflare Tunnel. Plex is not on that tunnel. Watchtower has no published ports and no Cloudflare hostname.

I used Tailscale on this NAS for a while. I don't run it now.

What I need to put the stack back is `docker-compose.yml`, `.env`, and `/volume1/docker/appdata`. The media is the `/volume1/data` share.

If you only copy one thing, use a compose file and a .env, not the create-container form. The file I actually run is in the [homelab repo](https://github.com/theaielwaste/homelab). Watchtower is a [separate post](/blog/watchtower-safely-on-synology/).
