---
title: "Radarr says the directory does not exist on Synology Container Manager"
description: "Sonarr could see the library. Radarr on the same DS218+ said the directory does not appear to exist. Container path versus host path, PUID and PGID, and a rescan that cleared it later."
pubDate: 2026-10-22
tags:
  - Radarr
  - Synology
  - Docker
  - permissions
  - homelab
draft: true
---

Draft. I didn't write down the exact root-folder string Radarr was using. The homelab note has the same hole, so I'm not guessing the path.

This is the DS218+ on DSM 7.2, Container Manager project `arr-compose`. Sonarr and Radarr both mount `/volume1/data` at `/data`. That is the [TRaSH single-share layout](https://trash-guides.info/File-and-Folder-Structure/): one filesystem, so an import can hardlink. Files on the share are `dockerlimited:dockergroup`. `.env` has `PUID=1027` and `PGID=65536`.

## Symptoms

Radarr refused a path with “directory does not appear to exist.” Sonarr, on the same share and the same style of mount, was fine. The error was in the Radarr UI, not a Container Manager “container failed to start” dialog. Downloads and the library are both under `/data` inside the container. On the host those are `/volume1/data`.

I did not save a screenshot of the red error, or the exact folder string in the root-folder box. TODO: paste that string here when I have it, and delete the guesswork.

## Cause

Two different paths were easy to mix up, and only one of them exists inside the container.

Radarr does not see `/volume1/data`. That path is the host. The compose file publishes the share as `/data`:

```yaml
volumes:
  - ${DOCKERSTORAGEDIR}:/data
```

`DOCKERSTORAGEDIR` is `/volume1/data`. A root folder typed as `/volume1/data/media` is a host path. Inside the container that directory is not there, so Radarr reports that it does not exist. The path it can see is `/data/media`. Sonarr was already pointed at a `/data/...` path, which is why Sonarr looked healthy while Radarr did not.

Ownership can produce a similar failure. The container runs as `1027:65536`, the `dockerlimited` user and the `dockergroup` group. If the folder is missing, or it exists on the host but the container user cannot traverse it, Radarr still has nothing to show.

There is a third possibility I cannot rule out. The error cleared after a delay and a rescan, without a compose change I wrote down. A folder that was created while Radarr was open, or a root folder Radarr had not re-read, would look the same until the next scan. TODO: I did not record which of these three it actually was.

## Fix

I checked the host path and the container path side by side, and I checked that the container user matches the share.

```bash
id dockerlimited
# uid=1027, group dockergroup, gid 65536

ls -ld /volume1/data /volume1/data/media
docker exec radarr ls -ld /data /data/media
docker exec sonarr ls -ld /data /data/media
```

Sonarr and Radarr should both list `/data`. If Radarr’s root folder is a `/volume1/...` path, change it to the same path with `/data` as the prefix. Do not create `/volume1` inside the container to make the host path “work.”

If `ls` shows `root` or a mode the container user cannot read, fix the host directory. Do not `chmod 777` it.

```bash
sudo chown -R dockerlimited:dockergroup /volume1/data/media
sudo chmod -R a=,a+rX,u+w,g+w /volume1/data/media
```

`a=` clears the mode. `a+rX` puts read back, and execute only on directories. `u+w,g+w` gives write to the owner and the group. The same pattern is what I use when `sudo nvim` hands a file to root. It is in the `sudo -e` note.

Then in Radarr: refresh the root folder, or Movies → Update. I also restarted the container from Container Manager after the path check.

```bash
docker restart radarr
```

The error was gone after a delay and that rescan. I'm not going to pretend the restart was the magic line. The UI was wrong, then it wasn't. Before that I'd fixed the path and the owner.

## What I still need to write down

- TODO: the exact root-folder string that threw the error, and the string that replaced it.
- TODO: whether the directory was missing, mis-typed, or only unread until the rescan.
- TODO: `ls -ld` output from before the `chown`, if I still have it. I do not.
