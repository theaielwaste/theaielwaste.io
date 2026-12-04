---
title: "How the media stack is wired on my DS218+"
description: "The media path on my Synology DS218+ — Prowlarr, Sonarr, Radarr, Bazarr, qBittorrent, Plex, and Tautulli — assuming the Docker guide’s compose and permissions setup."
pubDate: 2026-10-08
tags:
  - Synology
  - Docker
  - media
  - homelab
  - automation
draft: true
---

Draft for review. Paths, indexers, and quality settings marked TODO are blanks, not a record of a specific choice.

The long version of running Docker on a Synology is [Docker on my Synology DS218+, the way I actually run it](/blog/transform-your-synology-nas-with-docker-the-ultimate-guide/). That guide covers Container Manager, compose, PUID/PGID, folder layout, backups, and security. This note does not repeat it. It is only the media path I run on the DS218+: Prowlarr, Sonarr, Radarr, Bazarr, SABnzbd, qBittorrent, Unpackerr, Seerr, Plex, and Tautulli.

Use the compose pattern, the shared network, and the PUID/PGID section from the guide. If those are wrong, nothing below matters.

## What each piece is for

The apps are a pipeline, not a pile of containers.

1. **Prowlarr** holds indexers and can push them to Sonarr and Radarr, so I am not pasting the same indexer into every app.
2. **Sonarr** watches TV. **Radarr** watches movies. Each one decides an item is wanted and hands a grab to the download client.
3. **SABnzbd** and **qBittorrent** do the download. SABnzbd writes `/data/usenet/incomplete-downloads` and `/data/usenet/downloads`. qBittorrent saves to `/data/torrents/movies` and `/data/torrents/tv`.
4. Sonarr and Radarr import from those same `/data` paths. **Unpackerr** extracts there first when the download is an archive.
5. **Bazarr** looks for subtitles against those libraries.
6. **Plex** reads the library.
7. **Tautulli** reads Plex. It is not in the import path. It is how I see what played.
8. When an import fails, I read `sudo docker logs` for that container. The compose file caps those logs with the json-file driver.

Pi-hole also runs on this NAS. It is DNS filtering, not a step in this pipeline.

## Order, without another compose file

Bring the download client up before the apps that call it, and Prowlarr before you expect Sonarr and Radarr to have indexers. Plex can come up once a library folder exists; it does not have to wait on the arr apps, but an empty library is all it will show until an import lands.

The compose file is `/volume1/docker/appdata/docker-compose.yml`. `.env` sets `DOCKERCONFDIR=/volume1/docker/appdata` and `DOCKERSTORAGEDIR=/volume1/data`. Sonarr, Radarr, Unpackerr, SABnzbd, and qBittorrent mount `${DOCKERSTORAGEDIR}:/data`. The library and the downloads are the same share, seen at the same `/data` path inside each of those containers, so the import is a hardlink or a move. No remote path mapping. If Radarr says the directory does not appear to exist inside the container, the client reported a host path (`/volume1/...`) instead of `/data/...`.

`NETWORK_MODE=bridge`. That is the default bridge, so those containers do not resolve each other by name. The URL from one app to another is `NAS_IP` plus the port. qBittorrent’s web UI is `8090`. PUID is `1027`, PGID is `65536`, owner `dockerlimited:dockergroup`, timezone `America/Chicago`.

## What I am not putting on the public internet

qBittorrent’s web UI, the arr apps, and Tautulli do not need a port forward. If one of them has to be reachable off the tailnet, that is a Cloudflare Tunnel decision, covered separately, and it should be a named hostname — not “open 8989 on the router.”

TODO: whether the download client sits behind a VPN container. The Docker guide treats a VPN sidecar as optional. I am not stating here that mine does.

TODO: indexer list, quality profiles, and the languages Bazarr is allowed to fetch. Those are the settings that make the stack personal, and they are not in the homelab README.

## The DS218+ is a small box

The Plus is x86, so ordinary Docker images run. That is why this stack exists on it at all. It is still a 2-bay Celeron with a small memory ceiling. The DS218+ ships with 2 GB of RAM. TODO: what is actually installed in mine, and whether any container has a memory limit. I am not claiming the stack has or has not run out of memory.

Plex on this CPU should be direct play whenever the client can do it. The J3355 has Intel HD Graphics 500, so hardware transcoding is a capability of the chip, not something I am saying I have turned on. Turning it on in Plex needs a Plex Pass and `/dev/dri` passed into the container. TODO: whether I do that. Software-transcoding a few 4K streams on this NAS is the wrong job.

## Before this leaves draft

- [ ] List indexers only if I want them public. Otherwise say “Prowlarr syncs them” and stop.
- [ ] Note quality profiles and Bazarr languages, or leave them out on purpose.
- [ ] Note VPN-or-not in front of qBittorrent.
- [ ] Note the RAM configuration and whether Plex hardware transcoding is enabled.
