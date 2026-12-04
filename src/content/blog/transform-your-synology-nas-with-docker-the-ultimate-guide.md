---
title: "Docker on a Synology DS218+: one compose file in Container Manager"
description: "How I run my media stack on a DS218+ with one compose file and a .env: where the files live, which user the containers run as, and how I update them."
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

I run about fifteen containers on a Synology DS218+. Sonarr, Radarr, Plex, and the apps around them are one Container Manager project, built from one compose file and one `.env`. This post is that setup: where the files live, which user the containers run as, how the download paths fit together, and how I update and back it up.

It is written for this box. DSM 7.2, an x86 DS218+ with 2 GB of RAM, and a media stack that fits in that. If your NAS is an ARM model, check that it can run Container Manager before you copy anything.

The compose file is in my [homelab repo](https://github.com/theaielwaste/homelab) as `compose/docker-compose.yml`. `.env` is not committed. `.env.example` is the template.

## 🧰 Before you start

Install Container Manager from Package Center. That starts the Docker engine. You don't install Docker from a script, and you don't touch a BIOS. Containers are not virtual machines, so there is no VT-x setting to find.

Turn on SSH under Control Panel, then Terminal & SNMP. Your DSM user needs to be an administrator so `sudo` works. Then check the engine from a terminal:

```bash
ssh youruser@your-nas-ip
sudo docker info
sudo docker compose version
```

`docker info` should print client and server details instead of "Cannot connect to the Docker daemon".

> ⚠️ Compose ships with Container Manager on DSM 7.2. Don't copy a compose binary into `/usr/local/bin`.

If `docker info` fails, ask the package whether it is running:

```bash
sudo synosystemctl status pkgctl-ContainerManager
```

**Ready to go when:**

- ✅ Container Manager is installed from Package Center
- ✅ SSH is on and your user can `sudo`
- ✅ `sudo docker info` prints server details
- ✅ `sudo docker compose version` prints a version

## 📄 Why a compose file

Container Manager has a create-container form. It is fine for one throwaway container. For a stack, I use Container Manager's Project page instead. A project is a compose file and the `.env` beside it. You can paste the file in, edit it later, and run the whole thing as one unit.

The file is the setup. I can keep it in git, diff it, copy it to another machine, and rebuild with two commands. The form gives me none of that. A project without a file is just the form with extra steps.

## 📁 Where things live

The compose file and `.env` sit together in `/volume1/docker/appdata/`. Each app keeps its config in a folder under that. Media and downloads share one folder tree under `/volume1/data`.

```
/volume1/docker/appdata/
  docker-compose.yml
  .env
  radarr/
  sonarr/
  plex/
  ...
/volume1/data/
  media/
  usenet/
  torrents/
```

> 💡 Create each app's config folder before the first start. Every service in my file has the command above it as a comment:

```bash
mkdir -p /volume1/docker/appdata/radarr
```

Files on both shares are owned by the user `dockerlimited` and the group `dockergroup`. The containers run as that user.

## 🔑 The .env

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
HOMEPAGE_ALLOWED_HOSTS=NAS_IP:3550
```

`DOCKERCONFDIR` is the config root. `DOCKERSTORAGEDIR` is the data share. `HOMEPAGE_ALLOWED_HOSTS` is the NAS address on port 3550, and that address stays in `.env`.

### 👤 PUID and PGID

Every DSM user is a Linux user with a number. The containers care about the number, not the name. A container writes files as the `PUID` and `PGID` you give it. Get them wrong and you get permission errors on files the app created itself.

Find yours over SSH:

```bash
id dockerlimited
```

On this NAS that prints `uid=1027(dockerlimited) gid=65536(dockergroup)`, followed by the user's other groups. So `PUID=1027` and `PGID=65536`. DSM shows a group's ID in Control Panel but not a user's, which is why I use `id`.

> 💡 You will see 1026 and 100 in a lot of guides. Those are common defaults, and `users` is often group 100. On this box `id` says 65536, so I use that.

> ⚠️ The user also needs read and write access to the shared folder in DSM. DSM permissions sit on top of the Linux ones, and either can say no.

### ⚙️ The rest

`TZ` has to be set. Watchtower's schedule is UTC without it.

`PLEX_CLAIM_TOKEN` is only for the first start. Get one at plex.tv/claim, start Plex, then leave it blank. The linuxserver Plex image reads it as `PLEX_CLAIM`, and it reads `PLEX_VERSION` as `VERSION`.

`NETWORK_MODE=bridge` is Docker's default bridge, not a network Compose creates for the project. Containers on it can't resolve each other by service name. Sonarr and Radarr reach the download clients through the NAS address and the published port.

The two logging values cap every service's log files. More on that in the troubleshooting section.

## 🔍 One service, line by line

This is Radarr, as it is in the file:

```yaml
  radarr:
    container_name: radarr
    image: linuxserver/radarr:latest
    restart: unless-stopped
    network_mode: ${NETWORK_MODE}
    logging:
      driver: json-file
      options:
        max-file: ${DOCKERLOGGING_MAXFILE}
        max-size: ${DOCKERLOGGING_MAXSIZE}
    ports:
      - 7878:7878
    environment:
      - PUID=${PUID}
      - PGID=${PGID}
      - TZ=${TZ}
      - UMASK=002
    volumes:
      - ${DOCKERCONFDIR}/radarr:/config
      - ${DOCKERSTORAGEDIR}:/data
    labels:
      - com.centurylinklabs.watchtower.enable=true
```

`ports` is `HOST:CONTAINER`. The left side is the port on the NAS, and it has to be unique. The right side is the port inside the container.

`volumes` is where the data lives. The config goes in a folder under `DOCKERCONFDIR`. The whole data share is mounted at `/data`. Nothing important lives inside the container, so I can delete and recreate it without losing anything.

`UMASK=002` makes new files group-writable. The label opts the container in to Watchtower updates.

## 📦 What the file runs

Radarr, Sonarr, Bazarr, Prowlarr, SABnzbd, qBittorrent, Seerr, Tautulli, Unpackerr, Plex, dockerproxy, Homepage, Audiobookshelf, Dozzle, and Watchtower.

| Service | Port on the NAS |
| --- | --- |
| Prowlarr | 9696 |
| Sonarr | 8989 |
| Radarr | 7878 |
| Bazarr | 6767 |
| SABnzbd | 8775 (container 8080), 9093 (container 9090) |
| qBittorrent | 8090 for the web UI, 9854 TCP and UDP for listening |
| Seerr | 5055 |
| Tautulli | 8181 |
| Plex | 32400, host network |
| Homepage | 3550 |
| Audiobookshelf | 13378 |
| Dozzle | 8892 (container 8080) |
| Unpackerr, dockerproxy, Watchtower | none |

Pi-hole and cloudflared are on the NAS too, but they are not in this file. They run as their own projects.

A few notes on specific services:

- **UMASK.** Radarr, Sonarr, Bazarr, Prowlarr, Seerr, Tautulli, and Unpackerr set `UMASK=002` along with `PUID`, `PGID`, and `TZ`. SABnzbd and qBittorrent set the first three. Audiobookshelf uses `user: ${PUID}:${PGID}` instead of those variables.
- **Plex** is `linuxserver/plex` with `network_mode: host` and no `ports:` block. Host mode ignores a ports list. It mounts `${DOCKERSTORAGEDIR}/media` at `/data/media`.
- **Seerr** is `ghcr.io/hotio/seerr`. **Unpackerr** is `ghcr.io/hotio/unpackerr`.
- **Audiobookshelf** keeps books in `${DOCKERSTORAGEDIR}/media/audiobooks` and podcasts in `${DOCKERSTORAGEDIR}/media/podcasts`.
- **Homepage and dockerproxy.** Homepage never mounts `docker.sock`. It asks `dockerproxy:2375`, which is `lscr.io/linuxserver/socket-proxy`. The proxy mounts the socket read-only and runs with `CONTAINERS=1`, `INFO=1`, and `POST=0`, so Homepage can list containers but can't create or delete them. It publishes no ports. Neither service sets `network_mode`. `depends_on` only orders the start. It doesn't wait for the proxy to be ready.
- **Dozzle** is `amir20/dozzle`. Its socket is read-only, container actions are off, and auth is off.
- **Restart policy** is `unless-stopped` for everything except SABnzbd and Plex, which are `always`.

> 💡 Some apps you will see in older guides are not here. Readarr was retired in June 2025. Overseerr was merged into Seerr. Huntarr was pulled in February 2026 after an API-key leak. If you ran it, rotate the API keys of the arr apps it could reach.

## 🔗 One share, mounted at /data

Sonarr, Radarr, SABnzbd, qBittorrent, and Unpackerr all mount `/volume1/data` at `/data`. A finished download and the library are on the same filesystem, so an import is a hardlink or a move instead of a copy. I don't use remote path mappings. The paths are the same inside every container.

SABnzbd writes to `/data/usenet/incomplete-downloads` and `/data/usenet/downloads`. A category is a folder under the completed path. `tv` is `/data/usenet/downloads/tv`, not another mount.

qBittorrent saves to `/data/torrents`, with `/data/torrents/movies` and `/data/torrents/tv` under it.

Bazarr and Plex mount only `/volume1/data/media`, at `/data/media`. They never see the download folders.

This is the [TRaSH single-share layout](https://trash-guides.info/File-and-Folder-Structure/).

> 🔧 Two qBittorrent settings matter here. The seeding limit action is Pause/Stop, not Remove. If the torrent is removed at the ratio limit, the files can be gone before Sonarr or Radarr imports them. And I don't set a post-import category that moves the download, because the import hardlinks into the library and moving the files breaks that.

## 🐛 Mistakes I made on this stack

The layout above is where I ended up, not where I started. These are the errors that got me there.

**SABnzbd, permission denied.** It couldn't write to the old `/downloads` path. The fix was the mount above: the whole share at `/data`, with category folders relative to it.

**Radarr, directory does not exist.** Radarr said the directory did not appear to exist inside the container. On the NAS it does. Inside the container the share is `/data`, not `/volume1/data`, and the download client had reported a host path. I fixed the category save path. I didn't add a remote path map on top.

**qBittorrent, no longer seeding.** It was removing completed downloads, so I changed the seeding limit action to Pause/Stop. Then it moved everything into an `imported` folder and stopped seeding. That came from the post-import category. Set location, then Force recheck, put the files back where the import could see them.

**Homepage with the Docker socket.** It had direct access to `docker.sock`. It talks to dockerproxy now.

I also used an AI assistant to fact-check the old version of this guide, and it was wrong about my machine in several places. That night is written up in [I fixed my homelab with an AI assistant](/blog/i-fixed-my-homelab-with-an-ai-assistant/).

## ▶️ Running it

In Container Manager, open Project and create one that points at `/volume1/docker/appdata`. Or do the same from SSH:

```bash
cd /volume1/docker/appdata
sudo docker compose up -d
```

Daily commands, from the same directory:

```bash
sudo docker compose ps
sudo docker compose logs -f sonarr
sudo docker compose logs --tail=200 sonarr
sudo docker compose restart radarr
sudo docker compose stop qbittorrent
sudo docker compose start qbittorrent
```

> 💡 If I edit the compose file or `.env`, `sudo docker compose up -d radarr` recreates just that service. `sudo docker compose down` removes the containers and keeps everything in the bind-mounted folders.

## 🔄 Updating

By hand:

```bash
sudo docker compose pull
sudo docker compose up -d
```

The appdata folders and the data share stay as they are.

> ⚠️ Pulling `:latest` again is not a rollback, because the tag points at whatever was published last. If an update breaks something, pin the previous version tag in the compose file and run `up -d` again.

Watchtower does the routine ones. It runs at 04:00 America/Chicago, with the cron line `0 0 4 * * *`, seconds first. It only touches containers carrying `com.centurylinklabs.watchtower.enable=true`. Plex, SABnzbd, qBittorrent, and Watchtower don't have that label, so I update them myself, when I mean to. Every other service in the file has it, including Dozzle and Audiobookshelf.

The image is `nickfedor/watchtower`. `containrrr/watchtower` is archived, so I don't pull it. The full setup is in [Setting up Watchtower safely on a Synology NAS](/blog/watchtower-safely-on-synology/).

## 💾 Backups

> ⚠️ SHR survives one failed disk. It is not a backup.

To rebuild this stack I need three things: `docker-compose.yml`, `.env`, and `/volume1/docker/appdata`. The media in `/volume1/data` is replaceable. Restoring takes three steps:

- ✅ **1.** Install Container Manager and confirm `sudo docker compose version` works.
- ✅ **2.** Copy the compose file, `.env`, and `appdata` back to the same paths.
- ✅ **3.** `cd /volume1/docker/appdata`, then `sudo docker compose pull` and `sudo docker compose up -d`.

My second copy is a daily pull from the NAS onto my Windows desktop, scheduled through WSL. The details, including what is still broken in it, are in the [backups doc](https://github.com/theaielwaste/homelab/blob/main/docs/backups.md) in the homelab repo. I haven't tested a restore yet. Until I do, I'd treat that backup as unproven.

## 🚑 When something breaks

**A port is in use.** Docker says `bind: address already in use`. Find the owner:

```bash
docker ps --format "table {{.Names}}\t{{.Ports}}"
sudo ss -tulpn | grep :7878
```

DSM uses 5000 and 5001 itself. Change the left side of the `ports` line and run `up -d` again.

**A container won't start, or keeps restarting.** Read its log first, then its exit code:

```bash
sudo docker compose logs --tail=200 sonarr
docker inspect sonarr --format '{{.State.ExitCode}}'
```

Permissions and port conflicts are the first two things to check.

**Permission denied.** Check the owner of the folder with `ls -l`. It should be `dockerlimited dockergroup`. If it says `root`, something wrote there as root. Compare `PUID` and `PGID` in `.env` against `id`.

**The disk is filling up.** The logging caps in `.env` limit log files to 10 files of 200k each per service. Old images pile up after updates:

```bash
sudo docker system df
sudo docker image prune -f
```

> ⚠️ Be careful with `docker volume prune`. My stack uses bind mounts, which it doesn't touch, but a named volume that no container is using would go.

## 🌐 What I publish

The router forwards no ports. The HTTP names I want public go out through a Cloudflare Tunnel. Plex is not on that tunnel. I took it off, because streaming video through Cloudflare's proxy goes against their terms. Watchtower has no published ports and no Cloudflare hostname.

I used Tailscale on this NAS for a while. I don't run it now.

If you copy one thing from this post, make it the compose file and the `.env`, and run the stack as a project instead of through the create-container form. The file I run is in the [homelab repo](https://github.com/theaielwaste/homelab).
