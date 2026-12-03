---
title: "How the media stack is wired on my DS218+"
description: "The media path on my Synology DS218+ — Prowlarr, Sonarr, Radarr, Bazarr, qBittorrent, Plex, and Tautulli — assuming the Docker guide’s compose and permissions setup."
pubDate: 2026-12-03
tags:
  - Synology
  - Docker
  - media
  - homelab
draft: true
---

Draft for review. Paths, indexers, and quality settings marked TODO are blanks, not a record of a specific choice.

The long version of running Docker on a Synology is [Transform Your Synology NAS with Docker](/blog/transform-your-synology-nas-with-docker-the-ultimate-guide/). That guide covers Container Manager, compose, PUID/PGID, folder layout, backups, and security. This note does not repeat it. It is only the media path I run on the DS218+, as listed in the [homelab repository](https://github.com/theaielwaste/homelab): Prowlarr, Sonarr, Radarr, Bazarr, qBittorrent, Plex, and Tautulli, with Dozzle watching logs.

Use the compose pattern, the shared network, and the PUID/PGID section from the guide. If those are wrong, nothing below matters.

## What each piece is for

The apps are a pipeline, not a pile of containers.

1. **Prowlarr** holds indexers and can push them to Sonarr and Radarr, so I am not pasting the same indexer into every app.
2. **Sonarr** watches TV. **Radarr** watches movies. Each one decides an item is wanted and hands a grab to the download client.
3. **qBittorrent** does the download.
4. Sonarr and Radarr import the finished download into the library folders.
5. **Bazarr** looks for subtitles against those libraries.
6. **Plex** reads the library.
7. **Tautulli** reads Plex. It is not in the import path. It is how I see what played.
8. **Dozzle** is logs. When an import fails, I look there before I start guessing.

Pi-hole also runs on this NAS. It is DNS filtering, not a step in this pipeline.

## Order, without another compose file

Bring the download client up before the apps that call it, and Prowlarr before you expect Sonarr and Radarr to have indexers. Plex can come up once a library folder exists; it does not have to wait on the arr apps, but an empty library is all it will show until an import lands.

TODO: the actual shared-folder paths on my volume. The guide’s examples use `/volume1/docker`, `/volume1/media`, and `/volume1/downloads`. I have not copied my live paths into this note.

TODO: whether downloads and the library are on the same Btrfs volume. The DS218+ in the homelab repo is a 2-bay SHR on Btrfs, which is one storage pool unless I have split it. Hardlinks only work when the download folder and the library folder are on the same filesystem. If they are, Sonarr and Radarr can import with a hardlink instead of copying the file twice. [TRaSH Guides’ Synology hardlink note](https://trash-guides.info/Hardlinks/How-to-setup-for/Synology/) is the reference I already point at from the Docker guide. If they are not on the same volume, imports will copy, and a 2-bay fills up faster than people expect.

## What I am not putting on the public internet

qBittorrent’s web UI, the arr apps, and Tautulli do not need a port forward. If one of them has to be reachable off the tailnet, that is a Cloudflare Tunnel decision, covered separately, and it should be a named hostname — not “open 8989 on the router.”

TODO: whether the download client sits behind a VPN container. The Docker guide treats a VPN sidecar as optional. I am not stating here that mine does.

TODO: indexer list, quality profiles, and the languages Bazarr is allowed to fetch. Those are the settings that make the stack personal, and they are not in the homelab README.

## The DS218+ is a small box

The Plus is x86, so ordinary Docker images run. That is why this stack exists on it at all. It is still a 2-bay Celeron with a small memory ceiling. The DS218+ ships with 2 GB of RAM. TODO: what is actually installed in mine, and whether any container has a memory limit. I am not claiming the stack has or has not run out of memory.

Plex on this CPU should be direct play whenever the client can do it. The J3355 has Intel HD Graphics 500, so hardware transcoding is a capability of the chip, not something I am saying I have turned on. Turning it on in Plex needs a Plex Pass and `/dev/dri` passed into the container. TODO: whether I do that. Software-transcoding a few 4K streams on this NAS is the wrong job.

## Before this leaves draft

- [ ] Paste the real download root and library roots.
- [ ] Say whether those paths share a filesystem, and whether imports hardlink.
- [ ] List indexers only if I want them public. Otherwise say “Prowlarr syncs them” and stop.
- [ ] Note quality profiles and Bazarr languages, or leave them out on purpose.
- [ ] Note VPN-or-not in front of qBittorrent.
- [ ] Note the RAM configuration and whether Plex hardware transcoding is enabled.
