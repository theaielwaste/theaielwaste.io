---
title: "I fixed my homelab with an AI assistant. Here's where I had to correct it."
description: "One night fact-checking my old Synology Docker guide with an AI assistant, and the mistakes I had to catch because they were about my own NAS."
pubDate: 2026-12-03
tags:
  - Synology
  - Docker
  - homelab
draft: true
---

The night of December 2 into December 3, 2026, I was moving my old Synology Docker guide onto this site. Most of that old post was written by an AI, years ago, and I had not proofread it well. Before the new copy went up, I asked an AI assistant to fact-check it.

The guide that came out of that night is [Transform Your Synology NAS with Docker](/blog/transform-your-synology-nas-with-docker-the-ultimate-guide/). The compose file is in the [homelab repo](https://github.com/theaielwaste/homelab). This post is the part I do not want to leave out: where the assistant was right, where it was wrong about my machine, and what I actually did.

## What it got right

It found real errors in the old guide.

Huntarr had been pulled after an API-key leak. Overseerr had been merged into Seerr. Readarr was retired. The Plex environment variables were for a different image. The guide had hotio-style names, including `PLEX_CLAIM_TOKEN`, sitting on the linuxserver image. That image reads `PLEX_CLAIM` and `VERSION`. The commands still used `docker-compose`, the old hyphenated form, instead of `docker compose`. The Watchtower image was `containrrr/watchtower`, and that project is archived.

I would have missed some of those. The guide was old, and I had not gone back through it line by line.

## What was wrong for my NAS

Then it started correcting a setup it did not have in front of it.

I already run this stack as a Container Manager Project, with a compose file. That is the only way I have run it. I have a DS218+. I never wrote about ARM models. qBittorrent's port was 8090 in the `.env` and 8090 in the compose file. The assistant said those did not match. My `PUID` and `PGID` are 1027 and 65536. It suggested the 1026/100 default. My media and my downloads were already on one data share. Huntarr and Overseerr were names in the old guide. I have never run either of them on this NAS.

Those are not subtle. If you know the box, you can see them in a minute. The assistant could not, because it was working from the old post and from what it remembered about Synology in general.

## The download paths

I sent it the real compose file and the real `.env`. It flagged my download paths as broken.

I told it Sonarr and Radarr already had remote path mappings. It took that back. The mappings worked, and hardlinks were fine.

I still asked whether matching the paths was the better setup. The honest answer was: a bit. Mainly because it is simpler, and because SABnzbd moves a finished download instead of copying it. I chose to switch.

## The part I did on the box

The switch took real troubleshooting, and I did that by hand.

SABnzbd hit permission denied writing to the old `/downloads` path. The fix was to mount the whole share at `/data` and use relative category folders.

Radarr warned that qBittorrent was removing completed downloads. I changed the seeding limit action to Pause/Stop.

qBittorrent then moved everything into an `imported` folder and stopped seeding. That came from the Post-Import Category. Set location, then Force recheck, fixed it.

After that, Radarr said the directory does not appear to exist inside the container. I kept telling it the directory does exist. I was right. On the NAS, it does. Inside the container the share is `/data`, not `/volume1/data`. Sonarr was fine. Radarr kept erroring until I fixed its category save path. That took a long time.

None of that is a clever trick. It is reading the error, looking at the mount, and changing the setting the app is actually using. An assistant can guess the shape of it. It cannot see the screen on the DS218+.

## Smaller corrections, same night

Homepage had full access to `docker.sock`. I moved it behind a read-only socket proxy, and I set Watchtower so it only updates containers I label.

I was tired of re-running a chown and chmod script after every `sudo nvim` edit. The assistant suggested `sudoedit`. DSM does not have that command. It came back `command not found`. The thing that works there is `sudo -e`.

While I was hardening SSH, it told me to set `KbdInteractiveAuthentication`. DSM's OpenSSH does not have that option. The setting on this box is `ChallengeResponseAuthentication`.

It also sent me looking for a LAN tab in the DSM firewall, in the place it described. That tab is not there. When I said so, it admitted it was going from memory.

## What I can say about the work

The assistant wrote a lot of the config and a lot of the docs, and it wrote them fast. It was also sure about my system when it was wrong. I caught that because I know this NAS. The model, the user IDs, the port qBittorrent is actually on, the apps I never installed. If I had pasted the first answer into the compose file, I would have changed things that were already right, and I might have skipped the path change I did want.

The work I can claim is the part that was mine. I knew what I wanted the stack to do. I caught the mistakes. I made the calls: matching paths, and the socket proxy. I did the debugging on the real box until Radarr's save path matched what the container can see.

I am not going to hide that I used an AI assistant. If it comes up in an interview, the sentence is this: I used AI to write a lot of it, and I directed it, checked it, and fixed what it got wrong. The next question is whether I can explain any file in the repo. If I cannot explain it, it is not mine yet.
