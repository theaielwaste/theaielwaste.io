---
title: "SABnzbd permission denied on /data/usenet"
description: "SABnzbd on the DS218+ could not write its download folders. The mount was already read-write. The host directory was not owned by the container user. chmod 777 was not the fix."
pubDate: 2026-10-25
tags:
  - SABnzbd
  - Synology
  - Docker
  - permissions
  - homelab
draft: true
---

Draft. I didn't keep the before-and-after `ls` output. The paths are the ones in the homelab download note.

SABnzbd runs in Container Manager project `arr-compose` on the DS218+, DSM 7.2. It mounts the same share Sonarr and Radarr use: `/volume1/data` at `/data`. Incomplete downloads are `/data/usenet/incomplete-downloads`. Completed downloads are `/data/usenet/downloads`. On the host those are `/volume1/data/usenet/...`. The container user is `dockerlimited:dockergroup`, `PUID=1027`, `PGID=65536`.

## Symptoms

A grab failed with permission denied under `/data/usenet`. The queue sat there. Sonarr could still talk to SABnzbd on the published port. The failure was writing the download directory, not reaching the web UI.

TODO: the exact SABnzbd log line. I remember “permission denied” on the usenet download path. I'm not going to write a fuller message I don't have.

## Cause

The compose file mounts the share read-write. There is no `:ro` on it:

```yaml
volumes:
  - ${DOCKERCONFDIR}/sabnzbd:/config
  - ${DOCKERSTORAGEDIR}:/data
```

`DOCKERSTORAGEDIR` is `/volume1/data`. Docker’s default for that short form is read-write. Writing `:rw` on the end is the same mount, spelled out. A `:ro` flag would make every write fail, including a healthy owner. That was not the flag in this file.

The process inside the container is uid 1027, gid 65536. If `/volume1/data/usenet` is owned by root, or the mode has no write for that user and group, SABnzbd cannot create the incomplete file. The directory “exists” in the container. It is not writable by the user the container is.

`chmod 777` would also make the write succeed. It would make the write succeed for every account on the NAS. That is not a fix I am willing to leave on a share that holds the library.

## Fix

Look at the host, not only at the path SABnzbd prints. `/data/usenet` in the log is `/volume1/data/usenet` on the DS218+.

```bash
ls -ld /volume1/data/usenet \
  /volume1/data/usenet/incomplete-downloads \
  /volume1/data/usenet/downloads
docker exec sabnzbd ls -ld /data/usenet /data/usenet/downloads
```

If the owner is not `dockerlimited:dockergroup`, or the mode is not writable by that user and group, repair the host tree:

```bash
sudo chown -R dockerlimited:dockergroup /volume1/data/usenet
sudo chmod -R a=,a+rX,u+w,g+w /volume1/data/usenet
```

`a=` starts from an empty mode. `a+rX` restores read, and execute on directories only. `u+w,g+w` is write for the owner and the group. World write stays off.

If a future edit adds an explicit mode to the compose file, keep it read-write:

```yaml
volumes:
  - ${DOCKERSTORAGEDIR}:/data:rw
```

Do not copy that over a `:ro` and call it done if the host owner is still root. The flag and the owner are different checks. This incident needed the owner.

Restart SABnzbd after the `chown`, then try a small grab. I'm not putting a news-server name or an API key in this post.

```bash
docker restart sabnzbd
```

## What I still need to write down

- TODO: the SABnzbd log line, verbatim.
- TODO: `ls -ld` from before the `chown`.
- TODO: whether incomplete, completed, or both were the directory that actually failed. The failure presented as `/data/usenet`.
