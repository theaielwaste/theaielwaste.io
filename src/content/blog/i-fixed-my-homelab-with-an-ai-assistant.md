---
title: "I fixed my homelab with an AI assistant. Here's where I had to correct it."
description: "One night fact-checking my old Synology Docker guide with an AI assistant, and the mistakes I had to catch because they were about my own NAS."
pubDate: 2026-11-18
tags:
  - Synology
  - Docker
  - homelab
draft: false
---

The night of October 3 into October 4, 2026, I was moving my old Synology Docker guide onto this site. Most of that old post was written by an AI years ago, and I hadn't proofread it well, so before the new copy went up I asked an AI assistant to fact-check it.

The guide that came out of that night is [Docker on my Synology DS218+, the way I actually run it](/blog/transform-your-synology-nas-with-docker-the-ultimate-guide/). The compose file is in the [homelab repo](https://github.com/theaielwaste/homelab). This is the part I don't want to leave out: where the assistant was right, where it was wrong about my machine, and what I actually did.

## What it got right

It found real errors in the old guide, which is good, because I hadn't gone back through it line by line.

Huntarr had been pulled after an API-key leak, Overseerr had been merged into Seerr, and Readarr was retired. The Plex environment variables were for a different image. The guide had hotio-style names, including `PLEX_CLAIM_TOKEN`, sitting on the linuxserver image, and that image reads `PLEX_CLAIM` and `VERSION`. The commands still used `docker-compose`, the old hyphenated form, instead of `docker compose`. The Watchtower image was `containrrr/watchtower`, and that project is archived.

I would've missed some of those. The guide was old.

## What was wrong for my NAS

Then it started correcting a setup it didn't have in front of it.

I already run this stack as a Container Manager Project, with a compose file, and that's the only way I've run it. I've got a DS218+, and I never wrote about ARM models. qBittorrent's port was 8090 in the `.env` and 8090 in the compose file, but the assistant said those didn't match. My `PUID` and `PGID` are 1027 and 65536, not the 1026/100 default it suggested. My media and my downloads were already on one data share. Huntarr and Overseerr were names in the old guide, and I've never run either of them on this NAS.

Those aren't subtle. If you know the box, you can see them in a minute, and the assistant couldn't, because it was working from the old post.

## The download paths

I sent it the real compose file and the real `.env`, and it flagged my download paths as broken. I told it Sonarr and Radarr already had remote path mappings. It took that back: the mappings worked, and hardlinks were fine.

I still asked whether matching the paths was the better setup. The honest answer was a bit, mainly because it's simpler, and because SABnzbd moves a finished download instead of copying it. So I chose to switch.

## The part I did on the box

It was late, and the switch took real troubleshooting that I did by hand.

SABnzbd hit permission denied writing to the old `/downloads` path. The fix was to mount the whole share at `/data` and use relative category folders. Radarr warned that qBittorrent was removing completed downloads, so I changed the seeding limit action to Pause/Stop. Then qBittorrent moved everything into an `imported` folder and stopped seeding, which came from the Post-Import Category. Set location, then Force recheck, fixed it.

After that, Radarr said the directory does not appear to exist inside the container. I told it the directory does exist. I was right. On the NAS, it does. Inside the container the share is `/data`, not `/volume1/data`. Sonarr was fine, but Radarr kept erroring until I fixed its category save path. That took a long time.

None of that is a clever trick. It's reading the error, looking at the mount, and changing the setting the app is actually using. An assistant can guess the shape of it. It can't see the screen on the DS218+.

## Smaller corrections, same night

Homepage had full access to `docker.sock`. I moved it behind a read-only socket proxy, and I set Watchtower so it only updates containers I label.

I was tired of re-running a chown and chmod script after every `sudo nvim` edit. The assistant suggested `sudoedit`, which DSM doesn't have. It came back `command not found`, and the thing that works there is `sudo -e`.

While I was hardening SSH, it told me to set `KbdInteractiveAuthentication`. DSM's OpenSSH doesn't have that option, so the setting on this box is `ChallengeResponseAuthentication`.

It also sent me looking for a LAN tab in the DSM firewall, in the place it described. That tab isn't there. When I said so, it admitted it was going from memory.

## What I can say about the work

The assistant wrote a lot of the config and a lot of the docs, and it wrote them fast. It was also sure about my system when it was wrong, and I caught that because I know this NAS: the model, the user IDs, the port qBittorrent is actually on, the apps I never installed. If I'd pasted the first answer into the compose file, I would've changed things that were already right, and I might've skipped the path change I did want.

The work I can claim is the part that was mine. I knew what I wanted the stack to do, I caught the mistakes, and I made the calls: matching paths, and the socket proxy. I did the debugging on the real box until Radarr's save path matched what the container can see.

I'm not going to hide that I used an AI assistant. If it comes up in an interview, the sentence is: I used AI to write a lot of it, and I directed it, checked it, and fixed what it got wrong. The next question is whether I can explain any file in the repo. If I can't explain it, it isn't mine yet.
