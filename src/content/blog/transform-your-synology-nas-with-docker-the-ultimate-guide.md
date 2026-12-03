---
title: "Transform Your Synology NAS with Docker: The Ultimate Guide"
description: "Learn how to properly run Docker, docker-compose, and media automation on Synology—with performance, stability, and future-proof design."
pubDate: 2025-10-19
tags:
  - Synology
  - Docker
  - homelab
draft: false
image: /images/blog/synology-docker-guide/hero.png
imageAlt: "Illustration of a Synology NAS with whale-and-container icons around it."
---

“Learn how to properly run Docker, docker-compose, and media automation on Synology—with performance, stability, and future-proof design.”

## Introduction: Why Running Docker on Synology Changes Everything

If you own a Synology NAS and you’re only using it for basic file storage or Plex, you’re sitting on a massively underrated home server powerhouse. With Docker and Synology’s Container Manager, you can turn that little black box into a self-hosted app platform that rivals commercial cloud services—without monthly subscriptions, without vendor lock-in, and with complete control over your data.

This is where the real fun begins.

Instead of installing clunky Package Center apps (that go stale, lack features, and break on updates), Docker lets you run lightweight, isolated containers of nearly any application you can imagine:

- Plex, Jellyfin, Emby (media servers)
- Sonarr, Radarr, Lidarr, Readarr, Prowlarr (media automation)
- Home Assistant, Node-RED, Vaultwarden, Nextcloud (self-hosted services)
- Portainer, Nginx Proxy Manager, Traefik (management and reverse proxy)
- Even full stacks like email servers, VPNs, and web apps

And thanks to Docker, every one of these services can live on your Synology NAS in a clean, maintainable, and easily backed-up way.

But… there’s a catch.

Most people who try Docker on Synology struggle hard because they start the wrong way—dragging sliders in the Container Manager GUI, guessing at folder paths, copy/pasting random settings from forums, and then wondering why everything breaks when it’s time to update or migrate.

This guide shows you the RIGHT way.

##### **Who This Guide Is For**

This isn’t a shallow “click here > click there” walkthrough. This is for people who want to do it properly:

✅ DIY home server builders

✅ Media automation enthusiasts (Plex, Sonarr, Radarr, etc.)

✅ Privacy-focused self-hosters

✅ Anyone sick of babysitting janky apps

✅ Synology owners who want MORE power, control, and automation

##### **What You’ll Learn**

By the end of this article, you’ll know how to:

- Understand how Docker works on Synology (and its limitations)
- Use Synology’s Container Manager effectively
- Decide when to use the GUI and when to use docker-compose
- Build a clean folder structure that won’t turn into chaos
- Use PUID/PGID to prevent permission headaches
- Map volumes the right way (so you never lose data)
- Store configs, logs, and media in the correct places
- Run containers with docker-compose + .env files like a pro
- Secure your services against the internet and bad actors
- Back up and update containers safely
- Troubleshoot common issues without pulling your hair out

##### **Why This Matters**

Running Docker properly on your Synology NAS isn’t just a convenience—it’s the difference between a fragile science project and a rock-solid, future-proof home server.

With the right setup:

- Your apps survive NAS updates.
- Your media stays organized.
- Your configs are easily portable.
- You can rebuild your entire stack in minutes.
- You stop worrying about breaking everything.

Let’s build it the right way.

And once you get the basics down, you unlock the next level:

- Full media automation workflows
- Reverse proxy and clean custom domains
- Secure remote access via VPN or Tailscale
- Multiple docker-compose projects
- Advanced performance tuning
- Even expanding beyond your NAS into a full homelab

This article is your foundation. In the next sections, we’ll start with the basics, then layer in best practices, and finally build toward the expert-level setup that serious home server users rely on.

Ready to transform your Synology NAS into the most powerful device in your home?

## **What Is Docker and Why Use It on Synology?**

### Docker vs Virtual Machines (Simple Explanation)

To understand why Docker is such a powerful tool on a Synology NAS, it helps to compare it to something familiar: **virtual machines (VMs).** Both Docker and VMs let you run isolated environments on the same hardware—but **how** they do it is completely different.

Let’s break it down in simple terms.

---

#### 🖥️ Virtual Machines = Full Computers Inside a Computer

When you run a VM, you’re creating an entire operating system inside your existing system.

Example:  
Your NAS runs DSM → you create a VM → inside that VM is another full OS like Ubuntu or Windows → then you install apps on that OS.

**Each VM includes:**

- Its own OS kernel (huge)
- Its own drivers
- Its own services and background processes
- Its own resource allocation (RAM, CPU, storage)

✅ Strong isolation  
❌ Slow to start  
❌ Uses lots of resources  
❌ Heavy and overkill for small apps

Using a VM to run a small service (like Sonarr or Plex) is like buying a whole house just to use the kitchen. It works—but it’s not efficient.

---

#### 📦 Docker Containers = Just the App and What It Needs

Docker containers don’t include a full operating system. Instead, they **share the host OS kernel (Linux)** and only package:

- The application
- Its dependencies (libraries, runtime, binaries)
- A tiny filesystem

✅ Starts in seconds  
✅ Lightweight (MBs instead of GBs)  
✅ Uses minimal CPU/RAM  
✅ You can run dozens—even on a NAS  
✅ Portable anywhere Docker runs

Think of Docker containers like **apartments in a building**:

- They share the main structure (the OS)
- Each has its own private space
- They’re efficient and easy to manage

---

#### 💡 Simple Analogy

**Virtual Machine:**

> Renting an entire building for one person.  
> Private? Yes. Efficient? No.

**Docker Container:**

> Renting one apartment in a building.  
> Still isolated. Much more efficient.

---

#### 🔐 But What About Isolation and Security?

- **VMs:** Full OS-level isolation (very strong)
- **Docker:** Process-level isolation (still very strong when configured properly, especially with rootless containers, user namespaces, and permissions)

For **home servers and self-hosted apps**, Docker provides **more than enough isolation** with far better performance.

---

#### ✅ So Which Is Better for a Synology NAS?

| Feature | Virtual Machine | Docker Container |
| --- | --- | --- |
| Includes full OS | ✅ Yes | ❌ No |
| Startup time | Minutes | Seconds |
| Resource usage | High | Low |
| Portability | Low | High |
| Best for | Full OS, testing, legacy apps | Modern web apps, media automation, services |
| Ideal for Synology? | ❌ Not really | ✅ Absolutely |

---

#### ✅ Bottom Line:

**Virtual machines are heavyweight and slow.  
Docker containers are lightweight, fast, and perfect for running multiple apps on a NAS.**

This efficiency is the reason Docker has become the **standard way to deploy applications**—and why using it on your Synology NAS unlocks its full potential.

### Why Docker Is Better Than Synology Package Center Apps

Synology’s Package Center is fine for beginners—it lets you install apps with one click. But once you start building a serious home server, it quickly becomes a bottleneck.

Docker solves nearly every limitation Package Center has.

#### ✅ 1. Way more apps (thousands vs a handful)

Package Center might have 50–100 apps.  
Docker Hub has **100,000+ images**.

Run anything:

- Plex / Jellyfin / Emby
- Sonarr / Radarr / Prowlarr / Lidarr / Readarr
- Overseerr / SABnzbd / qBittorrent
- Home Assistant / Vaultwarden / Nextcloud
- Nginx Proxy Manager / Traefik / Portainer  
  If it has a Docker image, **you can run it on Synology.**

---

#### ✅ 2. Faster, safer updates

**Package Center:** slow updates, sometimes years behind.  
**Docker:** pull the latest image anytime.  
If something breaks, just re-pull the previous version. No drama.

---

#### ✅ 3. No dependency conflicts

Package Center apps install libraries system-wide.  
Two apps need different versions? Something breaks.

Docker containers **bundle their own dependencies.**  
No more “App A broke App B.”

---

#### ✅ 4. Clean install. Clean removal.

Uninstalling Package Center apps leaves junk behind.  
Docker containers are temporary—delete and they’re gone.

Config and data live in mapped folders you control.

---

#### ✅ 5. Total customization and flexibility

Package Center = take it or leave it.  
Docker = choose any version, set any port, pass any variable, bind any volume.

---

#### ✅ 6. Easy backup and migration

Package Center apps are hard to migrate to a new NAS.

With Docker:

- Save your docker-compose.yml + .env + config folders
- Move to new server
- Run `docker-compose up -d`
- Done.

---

#### ✅ 7. Compose = real infrastructure as code

With docker-compose, your setup is **declarative and repeatable.**  
Package Center can’t do that.

---

#### ✅ 8. Docker is an industry standard

This isn’t a Synology-only tool. Docker is used by developers, DevOps teams, and homelab pros worldwide.

Learning it on Synology = leveling up your skills for EVERYTHING else.

---

### ✅ Bottom Line:

Package Center is training wheels.  
**Docker is the real engine.**

If you want power, automation, flexibility, backups, easy updates, and a future-proof setup—Docker is the only way forward.

---

### Real-World Benefits of Running Docker on a NAS

Running Docker on Synology isn’t just “nice”—it fundamentally changes what your NAS can do. Here are the real, practical, everyday benefits you’ll feel immediately.

---

#### ✅ 1. Run any app you want—with no waiting on Synology

Package Center is slow and limited. Docker lets you run everything the self-hosting world creates.

---

#### ✅ 2. Build a fully automated media server

The dream stack:  
**Overseerr → Prowlarr → Sonarr/Radarr → SABnzbd/qBittorrent → Unpackarr → Plex**

All automated. All in Docker. All clean.

---

#### ✅ 3. Isolation = stability + security

Each container is sandboxed:

- No shared dependencies
- No messy installs
- One container crashes? Others keep running

---

#### ✅ 4. Updates don’t break your setup

Traditional updates are scary.  
Docker updates are safe, reversible, and fast.

---

#### ✅ 5. Backup and restore with confidence

Snapshot your config folders + docker-compose files = full recovery.

New NAS?

```bash
docker-compose up -d
```

Everything is back.

---

#### ✅ 6. Insanely efficient (unlike VMs)

Containers use:

- Less CPU
- Less RAM
- Less storage
- Instant startup

Run 10–20 containers on a modest NAS with no issue.

---

#### ✅ 7. Your NAS becomes your personal cloud

Plex, Nextcloud, Vaultwarden, Home Assistant, Photoprism, etc.—all hosted privately, securely, with no subscription fees.

---

#### ✅ 8. You gain REAL infrastructure skills

Docker isn’t a toy—it’s the foundation of modern DevOps and cloud.  
Mastering it on Synology teaches you skills you can apply anywhere.

---

#### ✅ 9. It makes your NAS FUN

Instead of “a network drive,” your NAS becomes:

- A playground for new apps
- A powerhouse of automation
- A media empire
- A secure remote server
- Your own self-hosted kingdom

---

### ✅ Final takeaway:

Without Docker, your Synology NAS is underutilized.  
**With Docker, it becomes the most powerful device in your home.**

## Understanding Container Manager in DSM 7

### Docker vs Container Manager: Same Engine, New Name

When Synology updated DSM 7.2, something subtle but confusing happened: the **“Docker” package disappeared** and was replaced by **“Container Manager.”**  
A lot of people assumed this meant Synology replaced Docker with something else.

**Good news:**  
Docker is still here—100% intact. Container Manager is simply a **rebranded user interface** on top of the same Docker engine.

Let’s break down what that means.

---

#### ✅ Same Docker Engine Under the Hood

Container Manager still runs:

- The **Docker Engine (dockerd)**
- The Docker API
- Docker CLI (accessible via SSH)
- Support for Docker images and containers
- Support for docker-compose (even though it’s not exposed in the GUI)

This means:

- Anything that works in Docker on Linux works on Synology
- Official Docker documentation still applies
- You can copy/paste docker commands from tutorials and they will work

---

#### ✅ Why Did Synology Rename It?

Likely reasons:

- “Container Manager” sounds more user-friendly
- It positions Synology for future container technologies (Podman, containerd, etc.)
- It avoids brand confusion for non-technical users

Synology wanted a more generic term, but **they did NOT remove Docker.**

---

#### ✅ The GUI Changed—The Power Did Not

What changed:

- The interface looks different
- Some settings are rearranged
- Synology added a few features (resource limits, basic networking, etc.)

What didn’t change:

- How containers run
- How images are stored
- How volumes work
- How networking behaves
- How logs and restarts work
- The underlying Docker technology

**Container Manager = Docker Engine + Synology’s UI**

---

#### ✅ Bonus: You Can Still Use Full Docker Commands

Even if you never touch the GUI, you can SSH into your NAS and run:

```bash
docker ps
docker pull
docker run
docker logs
docker-compose up -d
```

So you get the best of both worlds:

- GUI for quick visual management
- CLI/compose for full control and automation

---

#### ✅ Bottom Line:

**Container Manager didn’t replace Docker. It *is* Docker—with training wheels.**

Once you understand this, everything becomes simpler:

- You can mix GUI and CLI
- You can follow any Docker tutorial online
- You can scale from beginner to power user without switching tools

### What Container Manager Does Well

Before we start talking about its limitations, it’s important to recognize that **Container Manager isn’t useless.** In fact, Synology did a decent job making Docker more approachable for beginners. For simple setups or learning the basics, the GUI can actually be really helpful.

Here’s what Container Manager gets right:

---

#### ✅ 1. Easy Installation with Zero Terminal Work

You don’t have to install Docker manually or mess with Linux commands.  
Just go to **Package Center → Search “Container Manager” → Install.**  
That’s it. Docker Engine is now running.

---

#### ✅ 2. Visual Interface for Exploring Docker Concepts

Docker can feel abstract when you only use the command line. Container Manager gives you a **visual dashboard** where you can actually see:

- Containers running or stopped
- Images you’ve downloaded
- Networks and volumes
- Resource usage per container
- Logs at a glance

This helps newcomers **understand how Docker works under the hood.**

---

#### ✅ 3. Quick Deployment of Simple Containers

If you’re launching a **single, basic container** (e.g., Pi-hole, Uptime Kuma, simple web app), the GUI is fast and convenient:

- Click “Create Container”
- Choose image
- Set port
- Set volume
- Start

Done. No need to write YAML or memorize commands.

---

#### ✅ 4. Start/Stop/Restart with One Click

Managing containers from the Synology GUI is very intuitive:

- Start or stop containers easily
- Restart crashed containers
- View live resource usage
- See uptime and status

Nice for quick management without using SSH.

---

#### ✅ 5. Basic Resource Limits Built In

The GUI lets you assign:

- CPU limits (cores or percentages)
- Memory caps
- Restart policies (always, unless-stopped, on-failure)

This prevents a misbehaving container from hogging your entire NAS.

---

#### ✅ 6. Built-In Logs Viewer

You can view container logs directly in the DSM interface—no need to run `docker logs` in terminal.  
This is especially handy when something fails and you need quick insight.

---

#### ✅ 7. Great for Learning Before Going Deeper

Container Manager is like Docker with training wheels. You can:

- Experiment safely
- Learn container basics
- See how ports, volumes, and env variables work  
  Once you understand the fundamentals, transitioning to `docker-compose` is easy.

---

#### ✅ Bottom Line:

**Container Manager is a great starting point** for:

- Beginners
- Simple apps
- Visualizing how Docker works
- Quickly testing images

But… it doesn’t take long before you hit its limits.

And that’s where things start to break down—especially when you try to run **multiple apps, media automation stacks, or anything that requires maintenance or updates.**

Which leads us to the next section…

### The Limitations of Container Manager’s GUI

While Container Manager is a great entry point into Docker, it quickly becomes a bottleneck as soon as you try to run **more than a couple of containers** or build anything beyond a simple setup. Synology’s GUI simplifies some tasks—but at the cost of flexibility, scalability, and long-term maintainability.

Here’s where the GUI starts to hurt you:

---

#### ❌ 1. You must configure everything manually (over and over)

Every container requires:

- Click “Create”
- Set ports
- Map volumes
- Add environment variables
- Set restart policy
- Click through multiple tabs

Want to deploy 5 containers? Enjoy doing that 5 times.  
Make a mistake? Start over.  
Need to change one setting on all containers? Edit them manually one by one.

This is error-prone and soul-crushing.

---

#### ❌ 2. No real support for `docker-compose`

Modern Docker setups rely on `docker-compose` for multi-container stacks.

Container Manager does **not** let you:

- Import a docker-compose.yml file
- View or edit compose configs
- Manage stacks as a single unit
- Use `.env` files

When you build a media stack (Sonarr, Radarr, Prowlarr, SABnzbd, Overseerr, etc.), configuring each container manually in the GUI is a nightmare. docker-compose does it in 20 lines of YAML.

---

#### ❌ 3. Updating containers is risky and painful

With the GUI, updating a container often means:

1. Stop container
2. Delete container
3. Pull new image
4. Recreate container from scratch
5. Re-enter all settings manually
6. Hope you didn’t forget anything

One wrong click = lost configs or broken app.

With compose?

```bash
docker-compose pull
docker-compose up -d
```

Safe. Fast. Reproducible.

---

#### ❌ 4. No version control or history

In Container Manager:

- You can’t see what changed.
- You can’t roll back.
- You can’t track versions.
- You can’t store configs in Git.

Once you click “Save,” that change is permanent—even if it breaks everything.

With compose, your setup lives in text files you can:

- Back up
- Version control
- Audit
- Revert
- Clone

---

#### ❌ 5. Environment variables are hidden all over the place

The GUI makes you type environment variables into little input boxes. There’s:

- No central view
- No reuse across containers
- No consistency (e.g., mistyped TIMEZONE or PUID/PGID)
- No way to bulk-edit

With a `.env` file and compose, everything is in one place and easily editable.

---

#### ❌ 6. Multi-container networking is clumsy

Media stacks need containers to talk to each other. The GUI technically allows custom networks, but:

- It’s buried in menus
- There’s no visualization
- No automatic network creation per stack
- Easy to misconfigure

Compose makes this easy:

```yaml
networks:
  media_net:
    driver: bridge
```

Boom—shared secure network for all media containers.

---

#### ❌ 7. Migrating to a new NAS or server is miserable

With the GUI, moving Docker setups means:

- Reinstall Container Manager
- Manually recreate containers
- Hope configs are stored in the right place
- Re-enter every setting by hand

With compose?  
Copy your `docker-compose.yml` + `config` folders → run → done.

---

#### ❌ 8. Automation is nearly impossible

If you ever want to:

- Script deployment
- Auto-update containers
- Manage secrets
- Deploy from Git
- Use CI/CD
- Start containers in order

The GUI can’t help you. It gets in your way.

Compose was literally built for automation.

---

#### ⚠️ Bottom Line:

Container Manager GUI is fine for **1–2 simple containers**.

But the moment you want:  
✅ A media stack  
✅ Automation  
✅ Easy updates  
✅ Clean backups  
✅ Portability  
✅ Reliability  
✅ Professional structure

…the GUI becomes your biggest limitation.

That’s why most Synology power users eventually say:

**“The GUI is fine to learn—but docker-compose is the only way to run Docker long-term.”**

### Why Most Power Users Still Prefer docker-compose

If you spend any time in Synology, Docker, or homelab communities, you’ll notice a universal pattern:

**Everyone who runs more than a couple containers eventually switches from the GUI to `docker-compose`.**

This isn’t elitism—it’s survival. docker-compose solves almost every problem the GUI creates, and unlocks serious power, organization, and reliability.

Here’s why experienced users (and you, soon) rely on docker-compose:

---

#### ✅ 1. Your entire setup lives in one file (infrastructure as code)

Instead of clicking around endlessly, you define your containers in a single `docker-compose.yml` file:

```yaml
version: "3.2"

services:
# Radarr
# mkdir -p /volume1/docker/appdata/radarr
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

# Sonarr
# mkdir -p /volume1/docker/appdata/sonarr
  sonarr:
    container_name: sonarr
    image: linuxserver/sonarr:latest
    restart: unless-stopped
    network_mode: ${NETWORK_MODE}
    logging:
      driver: json-file
      options:
        max-file: ${DOCKERLOGGING_MAXFILE}
        max-size: ${DOCKERLOGGING_MAXSIZE}
    ports:
      - 8989:8989
    environment:
      - PUID=${PUID}
      - PGID=${PGID}
      - TZ=${TZ}
      - UMASK=002
    volumes:
      - ${DOCKERCONFDIR}/sonarr:/config
      - ${DOCKERSTORAGEDIR}:/data

# Readarr
# mkdir -p /volume1/docker/appdata/readarr
  readarr:
    container_name: readarr
    image: linuxserver/readarr:develop
    restart: unless-stopped
    network_mode: ${NETWORK_MODE}
    logging:
      driver: json-file
      options:
        max-file: ${DOCKERLOGGING_MAXFILE}
        max-size: ${DOCKERLOGGING_MAXSIZE}
    ports:
      - 8787:8787
    environment:
      - PUID=${PUID}
      - PGID=${PGID}
      - TZ=${TZ}
      - UMASK=002
    volumes:
      - ${DOCKERCONFDIR}/readarr:/config
      - ${DOCKERSTORAGEDIR}:/data

# Calibre
# mkdir -p /volume1/docker/appdata/calibre
  calibre:
    container_name: calibre
    image: linuxserver/calibre:latest
    restart: unless-stopped
    network_mode: ${NETWORK_MODE}
    logging:
      driver: json-file
      options:
        max-file: ${DOCKERLOGGING_MAXFILE}
        max-size: ${DOCKERLOGGING_MAXSIZE}
    ports:
      - 8081:8081 # <-- Your Calibre server port
      - 8082:8082 # <-- Calibre web UI port
    environment:
      - PUID=${PUID}
      - PGID=${PGID}
      - TZ=${TZ}
    volumes:
      - ${DOCKERCONFDIR}/calibre:/config
      - ${DOCKERSTORAGEDIR}/media/ebooks:/ebooks_library
    
# Huntarr      
# mkdir -p /volume1/docker/appdata/huntarr
  huntarr:
    container_name: huntarr
    image: huntarr/huntarr:latest
    restart: always
    network_mode: ${NETWORK_MODE}
    logging:
      driver: json-file
      options:
        max-file: ${DOCKERLOGGING_MAXFILE}
        max-size: ${DOCKERLOGGING_MAXSIZE}
    ports:
      - 9705:9705
    environment:
      - PUID=${PUID}
      - PGID=${PGID}
      - TZ=${TZ}
    volumes:
      - ${DOCKERCONFDIR}/huntarr:/config

# Bazarr
# mkdir -p /volume1/docker/appdata/bazarr
  bazarr:
    container_name: bazarr
    image: linuxserver/bazarr:latest
    restart: always
    network_mode: ${NETWORK_MODE}
    logging:
      driver: json-file
      options:
        max-file: ${DOCKERLOGGING_MAXFILE}
        max-size: ${DOCKERLOGGING_MAXSIZE}
    ports:
      - 6767:6767
    environment:
      - PUID=${PUID}
      - PGID=${PGID}
      - TZ=${TZ}
      - CONFIG_DIR=/config
      - APP_DIR=/app
      - UMASK=002
    volumes:
      - ${DOCKERCONFDIR}/bazarr:/config
      - ${DOCKERSTORAGEDIR}/media:/data/media

# Prowlarr
# mkdir -p /volume1/docker/appdata/prowlarr
  prowlarr:
    container_name: prowlarr
    image: linuxserver/prowlarr:latest
    restart: always
    network_mode: ${NETWORK_MODE}
    logging:
      driver: json-file
      options:
        max-file: ${DOCKERLOGGING_MAXFILE}
        max-size: ${DOCKERLOGGING_MAXSIZE}
    ports:
      - 9696:9696
    environment:
      - PUID=${PUID}
      - PGID=${PGID}
      - TZ=${TZ}
      - UMASK=002
      - ARGS=
    volumes:
      - ${DOCKERCONFDIR}/prowlarr:/config:rw

# Sabnzbd
# mkdir -p /volume1/docker/appdata/sabnzbd
#  sabnzbd:
#    container_name: sabnzbd
#    image: linuxserver/sabnzbd
#    restart: always
#    network_mode: ${NETWORK_MODE}
#    logging:
#      driver: json-file
#      options:
#        max-file: ${DOCKERLOGGING_MAXFILE}
#        max-size: ${DOCKERLOGGING_MAXSIZE}
#    ports:
#      - 8775:8080
#      - 9093:9090
#    environment:
#      - PUID=${PUID}
#      - PGID=${PGID}
#      - TZ=${TZ}
#    volumes:
#      - ${DOCKERCONFDIR}/sabnzbd:/config:rw
#      - ${DOCKERSTORAGEDIR}/usenet/downloads:/downloads:rw
#      - ${DOCKERSTORAGEDIR}/usenet/incomplete-downloads:/incomplete-downloads:rw


# qBittorrent
# mkdir -p /volume1/docker/appdata/qbittorent
  qbittorrent:
    container_name: qbittorrent
    image: linuxserver/qbittorrent:latest
    restart: always
    network_mode: ${NETWORK_MODE}
    logging:
      driver: json-file
      options:
        max-file: ${DOCKERLOGGING_MAXFILE}
        max-size: ${DOCKERLOGGING_MAXSIZE}
    ports:
      - 8090:8090
    environment:
      - PUID=${PUID}
      - PGID=${PGID}
      - TZ=${TZ}
      - WEBUI_PORT=${QBITTORRENT_WEBUI_PORT}
    volumes:
      - ${DOCKERCONFDIR}/qbittorrent:/config
      - ${DOCKERSTORAGEDIR}/torrents:/data/torrents

# Overseerr
# mkdir -p /volume1/docker/appdata/overseerr
  overseerr:
    container_name: overseerr
    image: linuxserver/overseerr:latest
    restart: always
    network_mode: ${NETWORK_MODE}
    logging:
      driver: json-file
      options:
        max-file: ${DOCKERLOGGING_MAXFILE}
        max-size: ${DOCKERLOGGING_MAXSIZE}
    dns:
      - 9.9.9.9
      - 1.1.1.1
    ports:
      - 5055:5055
    environment:
      - PUID=${PUID}
      - PGID=${PGID}
      - TZ=${TZ}
    volumes:
      - ${DOCKERCONFDIR}/overseerr:/config
    security_opt:
      - no-new-privileges:true
      
# Tautulli
# mkdir -p /volume1/docker/appdata/tautulli 
  tautulli:
    container_name: tautulli
    image: linuxserver/tautulli:latest
    restart: always
    network_mode: ${NETWORK_MODE}
    logging:
      driver: json-file
      options:
        max-file: ${DOCKERLOGGING_MAXFILE}
        max-size: ${DOCKERLOGGING_MAXSIZE}
    ports:
      - 8181:8181
    environment:
      - PUID=${PUID}
      - PGID=${PGID}
      - TZ=${TZ}
      - UMASK=022
    volumes:
      - ${DOCKERCONFDIR}/tautulli:/config

# Unpackerr
# mkdir -p /volume1/docker/appdata/tautulli
  unpackerr:
    container_name: unpackerr
    image: ghcr.io/hotio/unpackerr
    restart: unless-stopped
    network_mode: ${NETWORK_MODE}
    logging:
      driver: json-file
      options:
        max-file: ${DOCKERLOGGING_MAXFILE}
        max-size: ${DOCKERLOGGING_MAXSIZE}
    environment:
      - PUID=${PUID}
      - PGID=${PGID}
      - TZ=${TZ}
      - UMASK=002
    volumes:
      - ${DOCKERCONFDIR}/unpackerr:/config
      - ${DOCKERSTORAGEDIR}:/data
    security_opt:
      - no-new-privileges:true

# mkdir -p /volume1/docker/appdata/plex
# Also please read the extra info => https://trash-guides.info/Hardlinks/How-to-setup-for/Synology/#appdata
  plex:
    container_name: plex
    image: linuxserver/plex
    restart: always
    network_mode: host
    logging:
      driver: json-file
      options:
        max-file: ${DOCKERLOGGING_MAXFILE}
        max-size: ${DOCKERLOGGING_MAXSIZE}
    ports:
      - 32400:32400
    environment:
      - PUID=${PUID}
      - PGID=${PGID}
      - TZ=${TZ}
      - PLEX_CLAIM_TOKEN=${PLEX_CLAIM_TOKEN}
      - PLEX_ADVERTISE_URL=${PLEX_ADVERTISE_URL}
      - PLEX_NO_AUTH_NETWORKS=
      - PLEX_BETA_INSTALL=${PLEX_BETA_INSTALL}
    volumes:
      - ${DOCKERCONFDIR}/plex:/config:rw
      - ${DOCKERSTORAGEDIR}/media:/data/media:rw
```

One file = your entire stack.  
You can read it, edit it, back it up, share it, version it.  
**This is how real infrastructure is managed.**

---

#### ✅ 2. Launch or rebuild everything with one command

To start your whole setup:

```bash
docker-compose up -d
```

To rebuild from scratch?

```bash
docker-compose up -d
```

That’s it.

New NAS? New server?  
Copy your files → run one command → everything returns exactly the same.

Good luck doing that manually in the GUI.

---

#### ✅ 3. Updates are safe, fast, and clean

GUI updates require deleting and recreating containers (dangerous).

With compose:

```bash
docker-compose pull
docker-compose up -d
```

Config stays. Data stays. Containers update in place.  
If something breaks? Roll back to a previous image tag.

---

#### ✅ 4. Use a `.env` file for clean, reusable variables

Hardcoding environment variables in the GUI = messy and fragile.

With compose:

```
PUID=1030
PGID=653556
TZ=America/New_York
```

Store all variables in `.env`, reference them in compose, and reuse across services—without typing them 10 times.

```
## Here you edit/update your settings that will be used for your docker-compose
## must be in the same directory as your docker-compose.yml
COMPOSE_PROJECT_NAME=arr-compose

## Global Settings
# <change "/volume1/docker/appdata" with the path your configs will be>
DOCKERCONFDIR=/volume1/docker
# <change "/volume1/data" with the path where your library + torrent/usenet downloads both are>
DOCKERSTORAGEDIR=/volume1/data
# <you must find out your PUID/PGID through SSH, run in terminal: id $user. If needed, change $user to the user you created.>
PUID=1030
PGID=65356
# Timezone
TZ=America/Chicago
NETWORK_MODE=bridge
# Dockerlogging and max size
DOCKERLOGGING_MAXFILE=10
DOCKERLOGGING_MAXSIZE=200k

## PLEX

# Go to plex.tv/claim and login with your account,
# copy the claim code and add it "claim-xxxxxxxxxxxxxxxxxxxx".
# When starting the new plex server for the first time, the server will be added to your account.
PLEX_CLAIM_TOKEN=claim-xxxxxxxxxxxxxxxxxxxx
# If you are a Plex Pass subscriber, you can enable the install of beta builds <true|false>
PLEX_BETA_INSTALL=true
# Replace http://192.168.x.x:32400 with your <lan ipv4 network>
# This is useful to aid your local clients in discovering your plex server when running in the bridge network mode.
PLEX_ADVERTISE_URL="http://192.168.0.1:32400"

## VPN Settings (Only needed if you want to run a VPN Container)
# if the torrent vpn client GUI isn't visible run "sudo insmod /lib/modules/tun.ko" and if that doesn't fix it also run "sudo insmod /lib/modules/iptable_mangle.ko"
# to make it survive boot => 'Task Scheduler', Select user 'root', event 'Boot-up' and check 'Enabled'. As script enter: "insmod /lib/modules/tun.ko"
# and if needed "insmod /lib/modules/iptable_mangle.ko"

# <lan ipv4 network>/<cidr notation>
LAN_NETWORK=192.168.x.0/24

## qbittorrent
# ENABLE VPN=<true|false>
VPN_ENABLED=false

# ENABLE PRIVOXY=<true|false>
QBITTORRENT_ENABLE_PRIVOXY=false

# qBittorrent (web ui)
QBITTORRENT_WEBUI_PORT=8080

# Privoxy Port
QBITTORRENT_PRIVOXY_PORT=8118

#Pick your vpn provider options are generic|pia|proton
VPN_PROVIDER=generic

#Auto port forward rules. <true|false>. For PIA or Proton, set true. Torguard is false.
PORT_FORWARD=false

## Notifiarr
# Hostname is used to identify your host and can be set to anything you like.
HOSTNAME=example.com
```

---

#### ✅ 5. Multi-service stacks become effortless

Media stacks require containers to talk to each other. Compose makes that simple:

- Shared networks
- Linked services
- Consistent volume paths
- Unified environment variables

In the GUI, linking 6 containers is painful.  
In compose, it’s elegant and readable.

---

#### ✅ 6. Backups finally make sense

To back up your entire setup you only need:

- docker-compose.yml
- .env
- config folders
- data folders

Restore in minutes. No surprises. No missing settings. No manual recreation.

---

#### ✅ 7. Portability: run your setup anywhere

Because compose is just YAML, you can move your whole environment to:

- New Synology NAS
- Unraid
- Proxmox VM
- Mini PC
- VPS / Cloud server
- Kubernetes (later)

One file = infinite portability.

---

#### ✅ 8. Automation + Git + DevOps level control

Compose unlocks serious workflows:

- Version control your config with Git
- Auto-deploy from a repository
- Use CI/CD pipelines
- Schedule updates with Watchtower or Cron
- Build staging vs production stacks
- Run healthchecks and auto-restarts

This is how **professionals** manage infrastructure.

---

#### ✅ Bottom Line:

Container Manager is a great starting point.  
**docker-compose is the long-term solution.**

If you care about:  
✔ Reliability  
✔ Easy updates  
✔ Clean backups  
✔ Portability  
✔ Automation  
✔ Complex stacks  
✔ Future-proof skills

**docker-compose isn’t optional—it’s essential.**

## Prerequisites: Get Your NAS Ready for Docker

### Which Synology Models Support Docker?

Before you get too excited about running Docker on your Synology NAS, there’s one critical question:

**Does your model actually support Docker?**

Not all Synology NAS devices are created equal. Docker requires certain hardware capabilities that budget or ARM-based models simply don’t have.

Let’s break it down so you know for sure.

---

#### ✅ Docker Requires an x86_64 CPU (Intel or AMD)

Docker relies on Linux containerization features that **only work on 64-bit x86 processors**.

That means:  
✅ Intel-based Synology models → **Supported**  
✅ AMD-based Synology models → **Supported**  
❌ ARM-based models (Realtek, Annapurna, etc.) → **Not supported**  
❌ “Play” or “j” series → **Not supported**

---

#### ✅ Supported Synology Series (Most Common)

If your NAS is in one of these series, you can almost guarantee Docker support:

**✔ Plus Series (Most Popular for Self-Hosting)**

- DS218+
- DS220+
- DS720+
- DS920+
- DS1520+ / DS1522+
- DS1621+

**✔ XS / XS+ Series**

- DS3617xs
- DS1621xs+
- RS1221+ / RS3621xs+ (rackmount)

**✔ Enterprise / FS Series**

- FS series (FlashStation)
- RS series (RackStation enterprise models)

**If it has a “+” or “xs” in the model name, you’re usually good.**

---

#### ❌ Models That Do NOT Support Docker

These devices cannot run Docker because they use ARM CPUs:

**✖ j Series (budget)**

- DS220j
- DS118
- DS218j
- DS423j

**✖ Value or Play Series**

- DS218play
- DS214play
- DS420j
- DS223

**Rule of thumb:**  
If the model ends in **j**, **play**, or **se**, assume **no Docker support.**

---

#### ✅ How to Confirm Your Specific Model

1. Go to **Synology.com**
2. Search for your NAS model
3. Check **Specifications → CPU**
4. Look for:
   - Intel Celeron / Pentium / Xeon
   - AMD Ryzen / Embedded
   - x86_64 architecture

If it says **ARM**, **Realtek**, or **Annapurna Labs**, Docker will not install.

---

#### ✅ Alternative if Your NAS Doesn’t Support Docker

If your Synology model can’t run Docker, you still have options:

**Option 1:** Use another device for Docker

- Mini PC (Intel NUC, Beelink, HP T620+, etc.)
- Old desktop/laptop
- Proxmox VM
- Raspberry Pi 4/5 (for some containers)

**Option 2:** Use Synology only for storage (NFS/iSCSI)

- Offload containers to another server
- Store data on the NAS
- Best of both worlds

We’ll cover this more in “When to Go Beyond Synology” later.

---

#### ✅ Bottom line:

If you own a **Plus**, **XS**, or **enterprise** model, you can run Docker natively.  
If you own a **j/play/value** model, you’ll need another machine for containers.

**Knowing this upfront saves hours of frustration.**

### Enable Virtualization Features in DSM

Even if your Synology NAS supports Docker, you still need to make sure the system is **actually allowed** to run containers. Docker relies on underlying Linux features like **cgroups, namespaces, and hardware virtualization extensions**. Most supported NAS models have these enabled by default—but it’s important to double-check.

Here’s how to ensure your NAS is fully ready to run Docker smoothly.

---

#### ✅ 1. Check Your CPU for Virtualization Support

Docker doesn’t require full hardware virtualization like a virtual machine, but the CPU still needs to support **Intel VT-x** or **AMD-V** instructions for efficient container isolation.

**To verify:**

1. Go to **Control Panel → Info Center → General**
2. Look under **CPU**
3. If you see “Intel” or “AMD” and 64-bit, you’re in good shape.

On enterprise models (RS/XS series), you may need to **enable virtualization in BIOS**, but most desktop NAS units come with it already active.

---

#### ✅ 2. Make Sure You’re Running DSM 7 or Later

Docker still works on DSM 6.2, but DSM 7+ has:

- Better container support
- More stable Docker engine
- Stronger security
- Native Container Manager UI
- Better resource monitoring

To check your version:  
**Control Panel → Update & Restore → DSM Update**

If you’re on DSM 6, **upgrade before installing Docker**.

---

#### ✅ 3. Check That Container Manager Can Enable Necessary Services

When you install **Container Manager** from Package Center, DSM will automatically:

- Enable Docker Engine (dockerd)
- Set up overlay2 filesystem support
- Enable required kernel modules (cgroups, namespaces, bridge networking)
- Create default Docker directories

✅ No need to manually install Docker via command line  
✅ No need to enable modules yourself

Synology handles it behind the scenes—**as long as you’re using an officially supported NAS model.**

---

#### ✅ 4. Optional: Enable SSH for Advanced Docker Management

While Container Manager offers a GUI, you’ll eventually want to use the **Docker CLI and docker-compose** through SSH.

To enable SSH:

1. Go to **Control Panel → Terminal & SNMP**
2. Enable **SSH Service**
3. Set port (default 22, or change for security)
4. Click **Apply**

Once SSH is enabled, you can connect using:

```bash
ssh yourusername@your-nas-ip
```

From there, you can run:

```bash
docker ps
docker pull
docker logs
docker-compose up -d
```

**This is essential for real control, automation, updates, and debugging.**

---

#### ✅ 5. Optional: Enable “sudo” or admin access for your user

To manage Docker via SSH, your user must:

- Be in the `administrators` group
- Or have `sudo` privileges

Go to:  
**Control Panel → User & Group → Users**  
Ensure your account is an **administrator**.

---

#### ✅ Bottom Line:

Before using Docker, make sure:

- Your CPU supports virtualization
- DSM is up to date (DSM 7+ recommended)
- Container Manager is installed (will load all required services)
- SSH is enabled (for compose and advanced control)

With these virtualization and system features in place, your NAS is now **technically ready** to run Docker.  
Next, we prepare your **storage layout**, which is where most people make huge mistakes.

### Plan Your Volumes and Storage (RAID, SSD Cache, etc.)

Before you deploy a single container, you need to think about **where your data will live.** This is one of the most important long-term decisions you’ll make, because changing your storage layout later can be painful, risky, or require full migrations.

Docker containers rely on **volumes** for storing persistent data (configs, databases, media, downloads, etc.). If your volume setup is messy or poorly planned, you’ll eventually run into:

- Permission errors
- Slow performance
- Full drives
- Broken containers after updates
- Impossible restore/migration scenarios

Let’s build the right storage foundation from day one.

---

#### ✅ 1. Choose the Right RAID Type

Your RAID setup determines performance, redundancy, and usable space. Here’s a quick guide:

**RAID 1 (Mirroring)**

- 2 drives, duplicates data
- Great redundancy
- Good read performance
- Limited space (50% usable)

**RAID 5 / SHR (Synology Hybrid RAID with 1-drive redundancy)**

- Most popular for 3+ drives
- Good balance of space, speed, and safety
- SHR is more flexible than pure RAID 5

**RAID 6 / SHR-2 (2-drive redundancy)**

- Safer for large arrays (6+ drives)
- Slightly slower writes, but worth it

**RAID 0**

- Speed only, **zero** protection
- Avoid unless you have rock-solid backups

👉 **Best overall choice for most home servers: SHR (RAID 5 equivalent) or SHR-2 if using many drives.**

---

#### ✅ 2. Use Btrfs for Flexibility and Snapshots

When creating volumes in DSM, you’ll choose a filesystem.

**Btrfs (Recommended)**

- Snapshots (great for config rollback)
- Self-healing features
- Faster clones/copies
- Better metadata handling
- More resilient

**ext4 (Old school)**

- Slightly less overhead
- No snapshots
- Less flexible

👉 **If your NAS supports Btrfs, use it.** It’s perfect for Docker configs, databases, and frequent updates.

---

#### ✅ 3. Separate “fast” and “large” storage if possible

Some services (like databases, metadata, indexes) benefit from faster disks. Others (media files, downloads) just need space.

**Ideal setup:**

- Volume 1: SSD or SSD cache → configs, databases, Docker overlays
- Volume 2: HDD → media, downloads, bulk data

If you only have HDDs, don’t worry—Docker still works fine. But if you have the option to use SSD or NVMe cache, **we’ll optimize that later.**

---

#### ✅ 4. Consider SSD Cache (but only where it makes sense)

SSD cache can improve performance in certain scenarios—but it’s not a magic solution.

**✅ Good uses:**

- Databases (Plex metadata, Sonarr/Radarr logs, etc.)
- Frequently accessed config files

**❌ Bad uses:**

- Large file writes (downloads, media transfers)
- Transcoding temporary files

We’ll go deeper into SSD cache tuning in the **Performance Tips** section.

---

#### ✅ 5. Avoid mixing Docker data with your main DSM system partitions

DO NOT store Docker containers or data in:

- `/volume1/@appdata`
- Random shared folders all over the place
- Nested subdirectories of packages

**These locations are messy, hidden, and hard to back up.**

**Instead:**  
Create **one clean shared folder** just for Docker-related data (we’ll set this up in the next H3).

---

#### ✅ 6. Think ahead about backups

Ask yourself:

- Will you back up Docker configs?
- Will you back up media files?
- Do you need versioned snapshots?
- Local backups or cloud backups?

**Different data types need different strategies:**

- Configs (small, very important) → Hyper Backup or Syncthing
- Databases (small, critical) → frequent snapshots
- Media (large, not critical) → maybe no backup or cold backup

**Planning now avoids surprises later.**

---

#### ✅ 7. Keep at least 10–20% free space at all times

Docker writes logs, temp files, overlay layers, etc. If your volume fills up:

- Containers will crash
- DSM becomes unstable
- Databases can corrupt
- Backups will fail

**Healthy NAS = never above 80–85% usage.**

---

#### ✅ Bottom line:

Before running Docker containers, make sure:  
✅ You’re using a reliable RAID (SHR/RAID5 or better)  
✅ On Btrfs if possible (for snapshots and stability)  
✅ You separate fast vs bulk storage (if available)  
✅ You plan for SSD cache intelligently  
✅ You create a **dedicated shared folder for Docker** (next step!)  
✅ You think about backup and free space from the start

Proper storage planning now = Zero container headaches later.

### Create a Dedicated “docker” Shared Folder

This is one of the **most important setup steps**—and one of the most **overlooked** by beginners.

If you skip this and let Docker store data wherever it wants, you’ll eventually end up with:

- Config files scattered across the system
- Data buried in hidden folders
- Containers writing to places you can’t easily access or back up
- A total nightmare when you try to migrate, troubleshoot, or clean up

**Solution:**  
Create a single, dedicated shared folder that will store **all Docker-related data** in a clean, organized way.

---

#### ✅ Why a Dedicated Docker Folder Is Essential

Here’s what this one folder will give you:

✅ One central location for all container configs and data  
✅ Easier backups (just back up this folder)  
✅ Cleaner volume mappings in docker-compose  
✅ Fewer permission issues  
✅ Less clutter in `/volume1`  
✅ Easier migration to a new NAS or server  
✅ Professional-grade organization

---

#### ✅ How to Create the Folder (Step-by-Step)

- Go to **Control Panel → Shared Folder → Create**
- Name it something clear like:
  - `docker`
  - `containers`
  - `apps`
- Choose the **volume** where you want to store Docker data
  - Ideally Btrfs if available (snapshots!)
- Set **permissions**
  - Give **read/write access** to your main user (admin account)
  - You can tighten permissions later if needed

✅ You don’t need to encrypt this folder (it can slow containers down)  
✅ Enable **data checksums** if using Btrfs (protects against silent corruption)

---

#### ✅ What Goes Inside This Folder?

We’ll structure it properly in the next section, but your `docker` folder will eventually contain:

```
/docker/
    /compose/     ← docker-compose.yml files
    /config/      ← App configs (Sonarr, Plex, etc.)
    /data/        ← Databases, metadata, persistent storage
    /logs/        ← Log files (optional but useful)
```

This layout keeps everything **modular, readable, and backup-friendly.**

---

#### ✅ Where NOT to store Docker data

Avoid these common mistakes:

🚫 Don’t store configs in the default Docker directories (`/var/lib/docker`)  
🚫 Don’t mix Docker data with your personal files  
🚫 Don’t create 10 different shared folders for each container  
🚫 Don’t let apps write to `/volume1` randomly

Once things get messy, **cleaning it up is painful**. Start organized from day one.

---

#### ✅ Pro Tip: Make the folder name future-proof

**Good names:**

- `docker`
- `containers`
- `services`

**Bad names:**

- `plex` (too specific)
- `media-stack` (you’ll have more than media later)
- `test` (this will become production!)

Keep it broad and reusable. You’re going to build multiple stacks over time.

---

#### ✅ Bottom Line:

Create ONE shared folder—call it `docker`—and give it full access to your admin user.  
This will be the **home base** for everything Docker-related on your NAS.

### Why You Should Avoid Dumping Everything in /volume1/docker

Creating a dedicated `docker` shared folder is the **right first step**—but how you organize what goes *inside* that folder is just as important.  
A lot of people stop at “/volume1/docker” and then throw **every container, config, and data file directly into that single folder.**

At first it feels simple.  
Over time, it becomes **chaos.**

Let’s talk about why this is a problem and how to avoid it.

---

#### ❌ The “Everything in One Folder” Disaster

When you dump all your container files directly into `/volume1/docker`, you’ll eventually end up with something like this:

```
/volume1/docker/
    plex/
    sonarr/
    radarr/
    qbittorrent/
    overseerr/
    config.json
    data.db
    random-scripts/
    docker-compose.yml
    old-compose.yml
    logs/
    backups/
    tmp/
```

Looks innocent? It’s actually a **ticking time bomb.**

This mess causes:

- **Unclear structure** – You won’t remember what each folder is for.
- **Mixed config & data** – Good luck finding what to back up.
- **Permission nightmares** – Different containers writing to the same folder.
- **Path confusion in docker-compose** – Hard to map volumes cleanly.
- **Hard migrations** – You can’t easily move your setup to another system.
- **Zero scalability** – Adding more containers = more chaos.

---

#### ❌ Why This Becomes a Problem Fast

Imagine trying to:

- Update one container without affecting others…
- Rename folders without breaking volume paths…
- Back up only configs (not 20TB of media)…
- Move to a new NAS or mini PC…
- Figure out why Plex suddenly lost its database…

If everything lives in one unorganized folder, these tasks go from easy → painful → **“screw it, I’m starting over.”**

---

#### ✅ The Better Way: Organize Once, Win Forever

Instead of dumping everything into `/volume1/docker`, we will build a **clear, scalable folder structure** in the next section that separates:

- **docker-compose files**
- **config files**
- **persistent data**
- **logs**

This structure will make your environment:  
✅ Easy to understand  
✅ Easy to maintain  
✅ Easy to back up  
✅ Easy to migrate  
✅ Easy to expand over time

---

#### ✅ Bonus: Your future self will thank you

Six months from now, after you’ve added 10+ containers, you won’t remember:

- Which folder belongs to which app
- Where configs live
- What’s safe to delete
- What you should back up
- Which folders matter and which don’t

A clean structure solves **all** of that up front.

---

#### ✅ Bottom Line:

Creating `/volume1/docker` is **not enough.**  
**How you organize it determines whether your Docker setup is effortless—or a nightmare.**

In the next section, I’ll show you the **exact folder structure** I recommend (and personally use) to keep things clean, scalable, and future-proof.

This one step separates beginners from pros.

## Installing Container Manager (Step-by-Step)

### Where to Find It in Package Center

Installing Docker on a Synology NAS is incredibly simple—because Synology bundles it directly into **Package Center** under the name **Container Manager**.

Here’s exactly how to install it (and what to expect):

---

#### ✅ Step 1: Open Package Center

Log into DSM and go to:

**Main Menu → Package Center**

This is where all Synology apps and services are installed or updated.

---

#### ✅ Step 2: Search for “Container Manager”

In the search bar, type:

```
container manager
```

Or just type **docker** — it will still show up, since Synology links the keywords.

You should see the official **Synology Inc.** package named:

> **Container Manager**

**Tip:** If you don’t see it at all → your NAS does **not** support Docker (likely ARM-based or j-series).

---

#### ✅ Step 3: Click “Install”

Click **Install** or **Open** (if already installed).

Synology will automatically:

- Download the Docker Engine
- Install the GUI interface
- Configure kernel modules needed for containers
- Create all required system directories

**No manual setup required.**

---

#### ✅ Step 4: Wait for installation to complete

This usually takes less than a minute.  
When done, you’ll see **Container Manager** in:

**Main Menu → Container Manager**

---

#### ✅ Step 5: (Optional) Pin Container Manager to your DSM desktop or taskbar

If you plan to interact with containers often, pinning the app makes access quicker.

Right-click the icon → **Add to desktop** or **Pin to taskbar**

---

#### ✅ That’s it! Docker Engine is now running on your NAS.

At this point:

- Docker is installed
- The daemon is active
- You can run containers via GUI
- You can also use Docker CLI via SSH (`docker ps`, `docker run`, etc.)

**But don’t launch containers yet!**  
There are a few critical settings we need to check before running anything.

### Enable Registry Access and Image Caching

Once Container Manager is installed, the next step is to make sure you can **easily pull Docker images** from repositories like Docker Hub or GitHub Container Registry. Synology includes a built-in image registry browser, but a few small tweaks will make your life much easier and prevent common issues when downloading images.

Let’s set it up the right way.

---

## ✅ 1. Open Container Manager and Go to the *Registry* Tab

Go to:  
**Main Menu → Container Manager → Registry**

This is Synology’s built-in browser for finding and downloading container images.

From here, you can:

- Search for images (e.g., `linuxserver/sonarr`, `plex`, `portainer`, etc.)
- View image source
- Pull specific tags (e.g., `latest`, `stable`, `develop`)
- See image sizes before downloading

---

## ✅ 2. Understand Where Images Come From (and Why It Matters)

By default, Synology pulls from **Docker Hub**, the largest container registry in the world.

Most images you’ll want are here, such as:

- `plexinc/pms-docker`
- `linuxserver/*`
- `lscr.io/*`
- `nginx`
- `node`
- `alpine`

**But… not all images are equal.**

Some are:  
✅ Official (maintained by the company or project)  
✅ Community-maintained (e.g., LinuxServer.io – very high quality)  
❌ Untrusted random user images (avoid unless you verify)

**Tip:** Always inspect the image source before pulling.

---

## ✅ 3. (Optional but Recommended) Add Extra Registries

You can add private or alternative registries, such as:

- GitHub Container Registry
- GHCR.io
- GitLab Registry
- Custom corporate registries
- Self-hosted registry

To add:

1. Open **Registry** tab
2. Click **Settings** (gear icon)
3. Add registry URLs or credentials if needed

This is useful if:

- Docker Hub rate-limits you
- You want direct access to LinuxServer’s GHCR images
- You’re pulling private images

---

## ✅ 4. Enable Image Caching for Faster Pulls

Depending on your DSM version, Container Manager may cache images locally. This improves performance when rebuilding or updating containers.

To verify:

1. Go to **Container Manager → Settings**
2. Look for **Image Cache** or **Registry Mirrors**
3. Enable caching if available

If you don’t see these options, DSM automatically stores pulled images in `/var/lib/docker`—so you’re already benefiting from caching.

---

## ✅ 5. (Optional) Avoid Docker Hub Rate Limits

Docker Hub sometimes rate-limits anonymous pulls.  
To avoid this, you can log in with a **Docker Hub account**:

1. Open **Container Manager**
2. Go to **Settings**
3. Find **Registry Credentials** or **Docker Hub Login**
4. Enter your Docker Hub username/password or token

This increases your hourly pull limit significantly.

---

## ✅ 6. Always Check Image Tags Before Pulling

When pulling an image, you’ll see multiple tags:

Examples:

- `latest` (⚠ risky – can change anytime)
- `stable`
- `develop`
- `nightly`
- Specific version numbers (✅ safest)

**Best practice:**  
Always choose a **specific version tag** when using docker-compose (we’ll cover this later).

---

#### ✅ Bottom Line:

Before running containers, make sure:  
✅ You know how to search for trusted images  
✅ You understand tags and versions  
✅ You’ve enabled caching or registry access  
✅ You’re logged in to Docker Hub (optional but useful)

Now Container Manager can reliably download the images you need—**but we still have a few settings to tweak before launching anything.**

### Configure Container Manager Settings

Before you deploy any containers, it’s worth taking a few minutes to configure Container Manager properly. These small tweaks will help you avoid performance issues, crashes, permission errors, and security risks later.

Think of this as **tuning Docker on Synology for reliability and efficiency.**

---

#### ✅ 1. Open Container Manager Settings

Go to:  
**Container Manager → Settings (gear icon in the top-right corner)**

Here you’ll find several categories such as:

- General
- Storage
- Network
- Registry Credentials
- Resources (varies by DSM version)

Let’s walk through the most important settings.

---

#### ✅ 2. Confirm Storage Location (Where Docker Lives)

By default, Docker stores its internal data in:

```
/var/lib/docker
```

You **should NOT** change this manually. Docker needs a stable internal directory for container layers, overlays, and temporary files.

Instead, make sure all persistent **config/data volumes** are mapped to your dedicated shared folder (e.g., `/volume1/docker/config/...`).  
We’ll handle this in the volume section and docker-compose setup.

✅ Leave Docker’s internal storage alone  
✅ Map persistent volumes yourself (the right way)

---

#### ✅ 3. Check Resource Limits (CPU / RAM)

Some versions of Container Manager let you set global container resource limits.

If available, you can:

- Set default CPU shares
- Set memory limits
- Prevent one container from hogging everything

**Recommendation:**

- Leave defaults for now
- Set per-container limits later in docker-compose for finer control

---

#### ✅ 4. Enable Auto-Restart of Containers

Go to **Container Manager → Settings → General**

Look for **“Restart container on system reboot”** or similar.

✅ Enable it, so your containers automatically come back online if:

- The NAS reboots
- Docker restarts
- Power outage occurs

**Note:** We’ll also set restart policies in docker-compose for more granular control, but enabling it here is a good failsafe.

---

#### ✅ 5. Confirm Log Rotation (Prevent Full Disks)

Docker can generate large logs over time. Without limits, a misbehaving container can fill your entire volume.

In **Settings → Logging** (if available), enable log rotation.  
If this option isn’t visible, we’ll configure log limits manually in docker-compose later:

```yaml
logging:
  driver: "json-file"
  options:
    max-size: "10m"
    max-file: "3"
```

✅ Prevents infinite log growth  
✅ Avoids “disk full” issues (which can crash your entire NAS)

---

#### ✅ 6. Check Network Settings

Go to **Settings → Network** and verify:

- Bridge network is enabled (default Docker network)
- You understand how container networks will be created
- You’re not exposing containers to the external network by accident

We’ll create custom Docker networks in compose to keep stacks isolated and easier to manage.

✅ Leave default network settings alone for now  
✅ Use docker-compose for custom networks later

---

#### ✅ 7. (Optional but Recommended) Add Docker Hub Login

Go to **Settings → Registry Credentials**

WHY?  
Docker Hub rate-limits anonymous image pulls. Logging in gives you **higher limits and faster pulls.**

Enter:

- Docker Hub username
- Access token (preferred)
- Or password (less secure)

✅ Prevents pull failures during updates  
✅ Useful when deploying multiple containers at once

---

#### ✅ 8. Apply and Double-Check

Once settings are applied:

- Restart Container Manager if prompted
- Make sure it loads without warnings
- (Optional) Reboot the NAS to verify Docker auto-starts correctly

---

#### ✅ Bottom Line:

Take 5 minutes to configure Container Manager now and you’ll avoid:  
❌ Containers failing to restart  
❌ Logs filling up your drives  
❌ Resource hogging  
❌ Registry rate limits  
❌ Networking headaches later

### Confirm Docker Engine Is Running

Before you start pulling images or creating containers, you should **verify that Docker Engine is actually running in the background.** Just because Container Manager is installed doesn’t always mean the Docker daemon is active and healthy.

Here’s how to confirm everything is working correctly—both through the GUI and the command line.

---

#### ✅ Method 1: Check via Container Manager (GUI)

1. Open **Container Manager**
2. Go to the **Containers** tab
3. If Docker is running, you will see:
   - A list of running/stopped containers (if any exist)
   - A button to **Create** a container
   - CPU and memory usage charts

**If you see an error like “Cannot connect to Docker daemon,”** something is wrong.

---

#### ✅ Method 2: Check the Docker Service Status (CLI)

For full confidence, verify using SSH—it’s fast and 100% accurate.

##### Step 1: Enable SSH (if not already)

Go to **Control Panel → Terminal & SNMP → Enable SSH**

##### Step 2: Connect to your NAS

Use Terminal (Mac/Linux) or PuTTY (Windows):

```bash
ssh yourusername@your-nas-ip
```

##### Step 3: Run the status command:

```bash
docker info
```

**If Docker is running, you’ll see something like:**

```
Client:
 Context:    default
 Plugins:    compose

Server:
 Engine:
  Version:   24.0.x
  OS/Arch:   linux/amd64
  Containers: 0
  Images:     0
```

✅ This confirms the Docker daemon is active and ready.

**If you get an error like:**

```
Cannot connect to the Docker daemon…
```

Then:

- Docker Engine might have failed to start.
- Container Manager may not have initialized correctly.
- You may not have permission to access Docker (make sure your user is an administrator).

---

#### ✅ Method 3: Try a simple Docker command

Still in SSH, run:

```bash
docker ps
```

**Expected result (if no containers are running):**

```
CONTAINER ID   IMAGE   COMMAND   CREATED   STATUS   PORTS   NAMES
```

✅ An empty list is good—it means Docker is working.

**If you get a permission error:**  
Make sure your user is in the `administrators` group in DSM.

---

#### ✅ Method 4: Check Docker as a Service (Advanced)

Some Synology models allow you to check the Docker service directly:

```bash
sudo systemctl status docker
```

Or:

```bash
sudo synoservice --status pkgctl-ContainerManager
```

If it shows “running,” you’re good to go.

---

#### ✅ Pro Tip: Reboot Test

Reboot your NAS once and verify Docker still works:

- Container Manager loads correctly
- `docker ps` still works
- Containers auto-restart (once you configure restart policies or compose)

This confirms everything is stable before you build on top of it.

---

#### ✅ Bottom Line:

Before deploying anything, make sure:  
✅ Container Manager is installed  
✅ Docker Engine is running  
✅ You can run `docker` commands via SSH  
✅ No errors or permission issues

Now your NAS is officially **Docker-ready.**  
Next, we’ll answer a crucial question before launching containers:

## Next H2: GUI vs docker-compose — Which One Should You Use?

### Side-by-Side Comparison (GUI vs Compose)

Before you start launching containers, you need to decide **how** you’re going to manage them on your Synology NAS:  
**Use the Container Manager GUI** or **use docker-compose (via command line and YAML files).**

Both methods use the **same Docker Engine**, but the experience, flexibility, and long-term maintainability are very different.

Let’s compare them directly so you can see the trade-offs.

---

#### ✅ 1. How You Configure Containers

| Task | GUI (Container Manager) | docker-compose |
| --- | --- | --- |
| Set image | Click + search | Specify in YAML |
| Set ports | GUI form | `ports:` block |
| Set volumes | GUI form | `volumes:` block |
| Set env variables | Add one by one | Use `.env` file or YAML |
| Set restart policy | Dropdown | `restart: unless-stopped` |
| Consistency | Manual & error-prone | Repeatable & versioned |

**Winner: docker-compose** (clean, repeatable, no clicking around)

---

#### ✅ 2. Deploying Multiple Containers

| Scenario | GUI | docker-compose |
| --- | --- | --- |
| 1 container | Easy | Easy |
| 3 containers | Tedious | Easy |
| 10+ containers | Painful | Still easy |
| Entire media stack | 🤯 | One YAML file |

**Winner: docker-compose** (scales effortlessly)

---

#### ✅ 3. Updating Containers

**GUI method:**

1. Stop container
2. Delete container
3. Pull new image
4. Recreate container
5. Reconfigure settings manually
6. Hope you didn’t forget anything

**docker-compose method:**

```bash
docker-compose pull
docker-compose up -d
```

✅ Config preserved  
✅ Fast  
✅ Safe  
✅ Reversible

**Winner: docker-compose (by a mile)**

---

#### ✅ 4. Backups & Migration

**GUI:**

- Settings stored in DSM database
- Configs scattered across folders
- Hard to back up
- Migration = manual recreation

**docker-compose:**  
Just back up:

- docker-compose.yml
- .env file
- config folders
- data folders

To migrate:

```bash
docker-compose up -d
```

Done.

**Winner: docker-compose**

---

#### ✅ 5. Version Control & History

**GUI:**  
❌ No history  
❌ No change tracking  
❌ No rollback  
❌ No collaboration

**docker-compose:**  
✅ Store configs in Git  
✅ Track changes over time  
✅ Revert with ease  
✅ Share with others

**Winner: docker-compose**

---

#### ✅ 6. Networking & Integration

**GUI:**

- Manual network setup
- Hard to see which containers are connected
- Mistakes cause silent failures

**docker-compose:**

```yaml
networks:
  media_net:
    driver: bridge
```

✅ One line = isolated network  
✅ Link all related services easily  
✅ Cleaner and safer

**Winner: docker-compose**

---

#### ✅ 7. Learning Curve

| Method | Difficulty |
| --- | --- |
| GUI | Beginner-friendly |
| docker-compose | Steeper at first, but easier long-term |

Here’s the irony:  
**The GUI feels easier at first, but becomes painful over time.**  
**docker-compose feels harder at first, but becomes effortless over time.**

---

#### ✅ Bottom Line:

**Use the GUI when…**

- You’re testing a single container
- You’re just getting familiar with Docker concepts
- You don’t care about backups, automation, or scaling (yet)

**Use docker-compose when…**

- You run 2+ containers
- You care about stability and updates
- You want clean backups and easy migration
- You’re building a media automation stack
- You want things to “just work” long-term

**Winner for real-world home server setups:  
👉 docker-compose (by far)**

### When the GUI Is Fine (Simple Containers)

Even though docker-compose is the long-term winner, the Container Manager GUI isn’t useless. In fact, there are situations where using the GUI is totally fine—and might even be the better choice.

Here’s when the GUI makes sense:

---

#### ✅ 1. You’re deploying a **single, simple container**

If the container:

- Only needs 1–2 ports,
- Has minimal configuration,
- Doesn’t talk to other services,
- Doesn’t require frequent updates,

…then using the GUI is perfectly acceptable.

**Examples:**

- Uptime Kuma
- Dozzle (log viewer)
- Whoami test container
- Basic web app or dashboard

---

#### ✅ 2. You’re just **learning Docker concepts**

For beginners, the GUI is a great visual teaching tool.

It helps you understand:

- What an image is
- What a container is
- How ports map (host:container)
- How volumes work
- Where environment variables go

Seeing these settings in a form can build confidence before moving to YAML.

---

#### ✅ 3. You want to **experiment quickly**

Sometimes you just want to test an image without writing a compose file.

GUI is great for:

- Quick experiments
- Trying unknown containers
- Seeing how apps behave before committing

If it works and you want to keep it long-term, **convert it to docker-compose later.**

---

#### ✅ 4. You rarely update the container

If the container is “set it and forget it” (e.g., a static tool or monitoring app), using the GUI might be fine.

Just remember:  
**If you ever DO need to update or migrate it, GUI = pain.**

---

#### ✅ 5. You’re managing only 1–2 containers total

For extremely small setups (1–2 apps total), the overhead of using docker-compose may not feel “worth it” at first.

However… most people who start here quickly add more containers, and then regret using the GUI. 😅

---

#### 💡 Pro Tip: Start in GUI, migrate to Compose

A smart approach:

1. Use GUI to test and configure a container.
2. Once you like it, translate the settings into a `docker-compose.yml`.
3. Remove the GUI version.
4. Recreate using docker-compose.

This allows both learning *and* long-term stability.

---

#### ✅ Bottom line:

**The GUI is fine for:**  
✔ Simple one-off containers  
✔ Learning the basics  
✔ Quick testing  
✔ Short-term use cases

**But as soon as you care about:**

- Multiple containers
- Media automation
- Updates & backups
- Reliability
- Portability  
  …you’ll hit the GUI’s limits fast.

That brings us to the next reality check…

### When the GUI Becomes a Nightmare

The Container Manager GUI feels easy in the beginning… until it doesn’t.  
Once your setup grows beyond a couple of containers, the GUI turns from “convenient” to “frustrating” very quickly.

Here’s when Container Manager becomes a **maintenance disaster.**

---

#### ❌ 1. When you’re running more than 2–3 containers

Each new container means:

- Create → Next → Next → Next…
- Manually configuring ports, volumes, env variables
- Repeating the same steps over and over

One small typo? Container fails silently.  
Accidentally reuse a port? Something breaks.  
Need to change a setting on multiple containers? Edit them one by one.

**Pain level increases exponentially.**

---

#### ❌ 2. When containers need to talk to each other

Media automation stacks (Sonarr, Radarr, Prowlarr, SABnzbd/qBittorrent, Overseerr, etc.) all communicate behind the scenes.

In the GUI, linking them requires:

- Manually setting networks
- Manually assigning container names or IPs
- Manually mapping volumes consistently
- Hoping nothing conflicts

One wrong path or port = hours of debugging.

With docker-compose? 3 lines of YAML.

---

#### ❌ 3. When something breaks and you need to debug

The GUI hides too much.  
When a container won’t start, you get vague errors like “Failed” with no explanation.

To figure out why:

- Dig through logs manually
- Jump between tabs
- Guess which setting is wrong

With compose, the entire configuration is visible in one file—so issues are obvious.

---

#### ❌ 4. When you need to **update** your containers

Updating in the GUI is the most dangerous part of all.

The GUI “update” process usually means:

1. Stop container
2. Delete container
3. Re-pull image
4. Recreate container from scratch
5. Re-enter every setting manually
6. Hope you didn’t forget anything

One missed setting? Bye-bye config.  
One wrong volume path? There goes your database.

This is how people accidentally **wipe Plex libraries or Sonarr databases.**

---

#### ❌ 5. When you want to back up or migrate

Want to move your setup to a new NAS or server?

**GUI reality:**

- No way to export container settings
- No easy list of volumes and paths
- Must recreate everything by hand
- High chance of missing something important

**docker-compose reality:**

- Copy `docker-compose.yml`
- Copy `.env` file
- Copy your config/data folders
- Run `docker-compose up -d`

Done.

---

#### ❌ 6. When you need version control or change history

GUI:

- No history of changes
- No way to see previous settings
- No rollback
- No Git or backup of config

docker-compose:

- All config lives in text files
- Track with Git
- Roll back one commit
- Share your setup with others
- Copy/paste to new environment

---

#### ❌ 7. When you care about reliability

Let’s be real:  
If you’re running **Sonarr, Radarr, Plex, VPN, reverse proxy, automation tools**, etc., your NAS is no longer a toy—it’s your home infrastructure.

The GUI is fine for quick experiments.  
But for something that must **run 24/7 with minimal downtime**, it’s too fragile.

docker-compose is simply more **robust, predictable, and maintainable.**

---

#### ✅ Bottom Line:

**The GUI starts easy, but gets harder the more you grow.  
docker-compose starts harder, but gets easier the more you grow.**

If you plan to run:  
✅ Media automation  
✅ Multiple services  
✅ Reverse proxies / VPNs  
✅ Anything that needs updates, backups, or consistency…

Then the GUI will become your biggest bottleneck.

**And that’s why the final conclusion of this section is so important…**

###### ChatGPT said:

### Why docker-compose Is the Right Long-Term Solution

If you care about building a **stable, scalable, easy-to-maintain home server**, there comes a moment when docker-compose stops being “an option” and becomes **the obvious choice.**

It’s not just what *power users* prefer—  
It’s what makes your entire setup **safer, faster, cleaner, and future-proof.**

Here’s why docker-compose is the long-term solution you will eventually adopt (and be grateful for).

---

#### ✅ 1. Everything lives in one file (infrastructure as code)

Instead of clicking settings in the GUI (and forgetting them later), docker-compose stores everything in a single `docker-compose.yml` file:

```yaml
services:
  sonarr:
  radarr:
  qbittorrent:
```

All settings are:

- Visible
- Reusable
- Shareable
- Backup-friendly
- Easy to update

**This is how professionals manage infrastructure.**

---

#### ✅ 2. Deploy or rebuild your entire stack with one command

GUI: configure each container manually  
docker-compose:

```bash
docker-compose up -d
```

- All containers start
- In the correct order
- With correct settings
- Linked networks
- Mounted volumes
- Environment variables set

Rebuilding after a crash? Same command.  
Setting up a new NAS? Same command.

---

#### ✅ 3. Updating containers is safe and effortless

Updating in the GUI = delete, recreate, pray.  
Updating with compose:

```bash
docker-compose pull
docker-compose up -d
```

✅ Configs preserved  
✅ Data preserved  
✅ Rollback easy (change tag back)  
✅ No manual re-entry of settings

---

#### ✅ 4. Complex stacks become simple and readable

Want to run a media automation stack? Here’s the reality:

- Sonarr
- Radarr
- Lidarr
- Readarr
- Prowlarr
- SABnzbd or qBittorrent
- Bazarr
- Overseerr
- Plex or Jellyfin
- Tautulli
- Unpackerr
- Watchtower
- VPN or Reverse Proxy

In the GUI? Absolute chaos.  
In compose? Just a neat YAML file with networks and volumes defined once.

Compose handles:

- Inter-container networking
- Shared environment variables
- Volume consistency
- Startup order
- Dependencies

---

#### ✅ 5. Backups are finally EASY and reliable

To back up your entire environment:

- docker-compose.yml
- .env file
- `/config` folders for each app
- `/data` volumes (as needed)

That’s it.

Restore or migrate?  
Copy files → `docker-compose up -d` → done.

---

#### ✅ 6. True portability: run your stack anywhere

Because docker-compose is just text, you can move your environment from:

- Synology NAS → Unraid
- Synology NAS → mini PC (Proxmox/Ubuntu)
- Synology NAS → VPS or cloud server
- Local → remote
- Even to Kubernetes eventually

**docker-compose is universal across platforms.**

---

#### ✅ 7. Full version control with Git (game changer)

Store your compose files in Git and you unlock:

- History of every change
- Ability to roll back easily
- Collaboration with others
- Transparency and documentation
- Safer experimentation

No GUI can do this.

---

#### ✅ 8. Automation and advanced workflows become possible

docker-compose integrates with:

- Cron jobs
- Watchtower (auto updates)
- Portainer
- Traefik / Nginx Proxy Manager
- CI/CD pipelines
- Backup scripts
- Healthchecks and auto-restart

It’s a foundation for **serious automation.**

---

#### ✅ 9. Predictability = reliability

With GUI containers, no two setups are identical.  
With compose, your system is defined in code:

- Same settings every time
- No forgotten options
- No hidden GUI changes
- No surprises after reboot or update

Predictable configurations = stable infrastructure.

---

#### ✅ 10. It’s how professionals (and smart homelab builders) do it

docker-compose isn’t a hack or workaround—it’s the **industry standard** for multi-container environments.

It’s used in:

- Production servers
- DevOps pipelines
- Enterprise automation
- Local development
- Homelabs
- Cloud platforms

Once you adopt compose, you’re using the same tools as the pros.

---

#### ✅ Bottom Line:

Using the GUI is like assembling furniture without instructions—it might work, but it’s messy and unreliable.

Using docker-compose is like having **blueprints, part numbers, and a rebuild button.**

If you want:  
✅ Stability  
✅ Easy updates  
✅ Clean backups  
✅ Portability  
✅ Automation  
✅ Complex stacks  
✅ Peace of mind

**docker-compose isn’t just “better.” It’s essential.**

## Setting Up a Clean Folder Structure (Best Practice)

### Example Layout

Now that you understand *why* folder organization matters, let’s look at the **exact folder structure** that will keep your Docker setup clean, scalable, and easy to maintain.

This is the structure used by experienced self-hosters, and it’s the backbone of a professional Docker environment on Synology.

---

#### ✅ Recommended Folder Structure

Create this structure **inside your dedicated `/docker` shared folder**:

```
/volume1/docker/
    ├── compose/
    ├── config/
    ├── data/
    └── logs/
```

Let’s break down what each folder is for — and *why* this structure works so well.

---

#### 📁 /compose/ — Where your docker-compose files live

This folder stores:

- `docker-compose.yml` files
- `.env` files
- Any stack-specific override files

Example:

```
/docker/compose/
    ├── media-stack/
    │   ├── docker-compose.yml
    │   └── .env
    ├── vpn-stack/
    │   ├── docker-compose.yml
    │   └── .env
    └── tools-stack/
        ├── docker-compose.yml
        └── .env
```

Why this is smart:  
✅ Keeps configurations separate  
✅ Easy to version-control with Git  
✅ Clear overview of all stacks  
✅ You can run each stack independently

---

#### 📁 /config/ — Persistent app settings (MOST important)

Every container that needs to remember settings (like Sonarr, Plex, Radarr, etc.) gets its own subfolder here.

Example:

```
/docker/config/
    ├── sonarr/
    ├── radarr/
    ├── qbittorrent/
    ├── plex/
    └── overseerr/
```

Why this is smart:  
✅ Anything in `/config` is **gold** — it must be backed up  
✅ If a container dies, just point the new one to this folder  
✅ Keeps hidden app data out of weird DSM system paths  
✅ No more “where is my config located?” hunting

---

#### 📁 /data/ — Where the apps actually store operational data

This is NOT your main media folder (we’ll map that to another shared folder like `/volume1/media`).  
This folder is for databases, metadata, downloads-in-progress, etc.

Example:

```
/docker/data/
    ├── sonarr/
    ├── radarr/
    ├── prowlarr/
    └── sabnzbd/
```

Why this is smart:  
✅ Keeps `/config` clean and lightweight  
✅ Isolates growing data (like databases or thumbnails)  
✅ Helps with backup strategies (you may back up configs daily, data weekly, media rarely)

---

#### 📁 /logs/ — (Optional, but highly useful)

Some containers generate a lot of logs. Instead of letting them write inside the container or into `/var/lib/docker`, map logs to a dedicated folder.

Example:

```
/docker/logs/
    ├── sonarr.log
    ├── radarr.log
    └── nginx/
```

Why this is smart:  
✅ Easier troubleshooting  
✅ Keeps system drive clean  
✅ Allows log rotation or pruning  
✅ Prevents logs from filling up your container storage

---

#### ✅ BONUS: Where to store media and downloads?

**NOT** inside `/docker`.

Instead, create separate shared folders like:

```
/volume1/media/
    ├── movies/
    ├── tv/
    └── music/

/volume1/downloads/
    ├── torrents/
    └── usenet/
```

Why this is crucial:  
✅ Media and downloads are **not Docker-specific**  
✅ Keeps your Docker folder small and clean  
✅ Easier permissions management  
✅ Allows different backup policies  
✅ Keeps compose files simple and organized

### What Each Folder Is Used For

Now that you’ve seen the recommended folder layout, let’s break down **exactly what each folder does and why it matters.** Understanding the purpose of each will help you stay organized, avoid headaches, and build a Docker setup that scales cleanly over time.

---

#### 📁 1. `/compose/` — Your Infrastructure “Blueprints”

**Purpose:**  
This is where all of your `docker-compose.yml` files and `.env` files live. Think of this folder as your **control center** or **blueprints** for your entire system.

**What goes here:**

- docker-compose.yml
- .env files (for secrets, ports, PUID/PGID, etc.)
- Optional override files (docker-compose.override.yml)
- Separate subfolders for different stacks (media, VPN, tools, etc.)

**Why it matters:**  
✅ All configurations in one place  
✅ Easy to edit or update  
✅ Easy to version control with Git  
✅ Easy to redeploy or migrate  
✅ You never forget how something was configured

---

#### 📁 2. `/config/` — App Settings (The MOST Important Folder)

**Purpose:**  
This is where your containers store their **persistent configuration files**—the brains of each app. This folder is **gold** and must be backed up regularly.

**Examples:**

- Plex library settings
- Sonarr/Radarr indexers, quality profiles
- qBittorrent settings.json
- Overseerr user accounts
- API keys, credentials, preferences

**Why it matters:**  
✅ These files define how each app behaves  
✅ If a container is deleted, config survives  
✅ Restoring a container is as simple as pointing it to the same config folder  
✅ Without this folder, you’d have to reconfigure everything from scratch

**Rule:**  
If you lose `/config`, you lose HOURS or DAYS of setup.

---

#### 📁 3. `/data/` — Databases, Metadata, Working Files

**Purpose:**  
This folder stores **dynamic, operational data** that the app generates while running. It’s different from config because it’s often larger and more active.

**Examples:**

- SQLite or Postgres databases
- Plex metadata, thumbnails, artwork
- Sonarr/Radarr history.db
- Download-in-progress folders
- Logs (if not separated)

**Why it matters:**  
✅ Keeps `/config` small and lightweight  
✅ You can apply different backup strategies:

- Config: backup daily
- Data: backup weekly or snapshot
- Media: maybe don’t back up at all (can be redownloaded)  
  ✅ Helps performance (you can move `/data` to SSD if needed)

---

#### 📁 4. `/logs/` — (Optional) Better Debugging & Maintenance

**Purpose:**  
Store logs in a dedicated folder rather than inside containers or Docker’s internal storage.

**Examples:**

- sonarr.log
- radarr.log
- nginx access/error logs
- custom script logs

**Why it matters:**  
✅ Easier to troubleshoot issues  
✅ Keeps logs out of container layers  
✅ Prevents logs from filling up disk space  
✅ Allows log rotation or auto-cleaning  
✅ Makes it easier to send logs to monitoring tools (like Grafana/Promtail)

**Tip:**  
You don’t *have* to use a `/logs/` folder, but advanced setups benefit from it.

---

#### ✅ BONUS: Media and Downloads Go **Outside** `/docker`

**Why?**  
Your media isn’t “Docker data”—it’s regular NAS data.

**Recommended folder structure:**

```
/volume1/media/
    /movies/
    /tv/
/volume1/downloads/
    /torrents/
/usenet/
```

**Benefits:**  
✅ Clean separation between app logic and content  
✅ You can mount these folders as volumes in multiple containers  
✅ Easier permissions management  
✅ Easier to share with Plex, Jellyfin, etc.  
✅ Different backup rules from config/data

---

#### ✅ Summary: The Folder Purposes at a Glance

| Folder | Purpose | Backup Priority |
| --- | --- | --- |
| `/compose` | Definitions of your containers (blueprints) | ⭐⭐ High |
| `/config` | App settings & state | ⭐⭐⭐ Critical |
| `/data` | Persistent data, databases, metadata | ⭐⭐ Moderate |
| `/logs` | Debugging, monitoring | ⭐ Optional |
| `/media` *(outside docker)* | Actual content (movies, tv, music) | Varies (often low) |
| `/downloads` *(outside docker)* | Temporary or re-downloadable | Low |

### Avoiding Common Folder Mistakes

Even people who know they *should* organize Docker files often fall into a few predictable traps. These mistakes don’t seem like a big deal at first—but they turn into massive headaches when you try to update, back up, or migrate your setup.

Here’s how to avoid the most common folder structure disasters (and why our recommended layout solves them).

---

#### ❌ Mistake #1: Putting everything directly inside `/docker/`

Example:

```
/docker/plex/
/docker/sonarr/
/docker/radarr/
/docker/random-config.json
/docker/docker-compose.yml
```

**Why this is bad:**

- No separation between config, data, logs, or compose files
- Hard to know what each folder is for
- Impossible to quickly identify what to back up
- Easy to accidentally delete or overwrite important data

✅ Our solution: `/compose`, `/config`, `/data`, `/logs` keep everything logical.

---

#### ❌ Mistake #2: Mixing media/downloads inside the Docker folder

Example:

```
/docker/media/
/docker/downloads/
/docker/plex/config/
/docker/plex/data/
```

**Why this is bad:**

- Media libraries get HUGE (hundreds of GBs / TBs)
- Backups become slow or impossible
- Permissions become messy
- Separating app logic from content becomes difficult

✅ Instead:  
Keep media in `/volume1/media/`  
Keep downloads in `/volume1/downloads/`  
Mount them into containers through docker-compose.

---

#### ❌ Mistake #3: One folder per container with everything inside

This is VERY common:

```
/docker/sonarr/
    config/
/docker/radarr/
    data/
/docker/qbittorrent/
    downloads/
/docker/plex/
    config/
    metadata/
    logs/
```

At first glance, this looks organized.  
But it becomes a problem when:

- You use docker-compose (paths become inconsistent)
- You want to separate config vs data vs logs
- You need different backup strategies
- You need to scale to 10+ containers
- You want to see ALL config or data in one place

✅ Instead: Group by **function**, not by container.

---

#### ❌ Mistake #4: Letting Container Manager decide folder locations

If you create containers from the GUI without planning paths, Synology might put data in random places like:

```
/volume1/@docker/volumes/long_random_id/_data
/var/lib/docker/overlay2/...
```

**This is the worst-case scenario:**

- Hidden folders
- Randomly generated names
- Impossible to manually edit or back up
- Data lost if Docker or DSM breaks

✅ Our structure forces you to choose clean, human-readable paths.

---

#### ❌ Mistake #5: Storing docker-compose files in random places

Some people store `docker-compose.yml` in:

- `/home/user/`
- `/volume1/`
- `/docker/config/`
- Different locations for each stack

Result: chaos.

✅ Our `/compose` folder gives you **one place to manage everything.**

---

#### ❌ Mistake #6: Having no naming conventions

Inconsistent naming leads to:

- Confusing volume paths
- Broken references in compose files
- Hard-to-follow directory trees

✅ Use predictable, lowercase names:

```
/docker/config/sonarr/
/docker/data/sonarr/
/docker/logs/sonarr/
```

Everything becomes intuitive.

---

#### ✅ The Structure Prevents ALL of These Problems

By using the layout below:

```
/docker/
    compose/
    config/
    data/
    logs/
```

You get:  
✅ Predictable organization  
✅ Clear separation of responsibilities  
✅ Easy backups and restores  
✅ Portable, readable, maintainable setup  
✅ Professional-grade environment

### How a Good Structure Saves You Hours Later

It’s easy to think “I’ll organize it later” when starting with Docker—but **later never comes**… until something breaks, needs updating, or you migrate to a new NAS. That’s when disorganization turns a 10-minute job into a multi-hour disaster.

A clean folder structure isn’t just “nice to have.”  
It’s a **massive time saver** and **insurance policy** against future pain.

Let’s break down how good structure pays off over time.

---

#### ✅ 1. Faster, smoother updates

**Without structure (GUI / random folders):**

- You forget how containers were configured.
- You’re afraid to update because it might break.
- You recreate settings manually every time.
- You pray nothing goes wrong.

**With structure + docker-compose:**

- Config and data are clearly separated.
- All settings live in docker-compose.yml and .env.
- Update with: `docker-compose pull docker-compose up -d`
- Done in 1–2 minutes, safely.

**Time saved per update:** 20–60+ minutes  
**Stress saved:** Infinite

---

#### ✅ 2. Zero-pain backups (and partial backups!)

Not all data is equal. Good structure lets you back up **smartly:**

- `/compose` → small, must be backed up daily
- `/config` → critical, back up daily or snapshot
- `/data` → moderate, back up weekly or as needed
- `/logs` → optional, rotate or discard
- `/media` → often not backed up (can be re-downloaded)

**Result:** Efficient backups that don’t waste time or terabytes.

---

#### ✅ 3. Easy migrations (to new NAS, new hardware, or Proxmox)

**Without structure:**

- Hunting for config folders
- Losing data
- Rebuilding containers manually
- Downtime for hours or days

**With structure:**

1. Copy `/docker` and media folders
2. Copy compose files
3. Run `docker-compose up -d`
4. Everything works

**Migration time:** 10–30 minutes instead of days

---

#### ✅ 4. Effortless troubleshooting

When something breaks, good structure tells you **exactly where to look.**

For example:

- App settings? → `/config/appname`
- Database corrupt? → `/data/appname`
- Logs? → `/logs/appname`
- Compose config wrong? → `/compose/stack/docker-compose.yml`

No guessing. No hunting. No digging through `/var/lib/docker` or DSM’s cryptic directories.

**Result:** Fix issues in minutes, not hours.

---

#### ✅ 5. Consistent volume mapping in docker-compose

Consistent folder structure means your compose file is clean and readable:

```
volumes:
  - /volume1/docker/config/sonarr:/config
  - /volume1/docker/data/sonarr:/data
  - /volume1/media/tv:/tv
  - /volume1/downloads:/downloads
```

No random paths. No surprises. Easy to copy/paste patterns across apps.

---

#### ✅ 6. Easier to scale (add new containers without chaos)

When you want to add a new app (say Bazarr or Readarr), you already know:

- Where its config goes
- Where its data goes
- How to mount volumes
- How to name folders
- Where to store compose file

You spend time *launching the app*, not *cleaning up your structure.*

---

#### ✅ 7. Reduced risk of accidental data loss

When everything is clearly separated:

- You never delete media by mistake.
- You don’t wipe config files while cleaning logs.
- You don’t overwrite databases when updating.
- You know exactly which folders are critical.

Accidental `rm -rf` becomes far less scary.

---

#### ✅ 8. Peace of mind

This one is underrated.

When your setup is clean:  
✅ You’re confident updating  
✅ You can sleep after rebooting  
✅ You’re not afraid to experiment  
✅ You actually **enjoy** maintaining your server

Most people think Docker is stressful.  
It’s not—**disorganization is stressful.**

---

#### ✅ Bottom Line:

A clean folder structure isn’t just about tidiness. It saves:

- Time
- Stress
- Data
- Headaches
- Entire weekends of rebuilding stuff

**Organize early → enjoy forever.**

## Understanding PUID and PGID (Fixing Permission Issues)

###### ChatGPT said:

### What Are PUID and PGID?

If you’ve ever run a Docker container on Synology and wondered why it couldn’t write to a folder—or why you got mysterious “Permission Denied” errors—you’ve already met the #1 most common Docker problem on Synology:

**Linux file permissions.**

To solve this problem permanently, you need to understand **PUID** and **PGID**.

And the good news?  
Once you understand them, **permissions become painless.**

Let’s break it down in plain English.

---

#### ✅ PUID = User ID

**(Which user should the container run as?)**

On Linux (and Synology), every user has a **numeric ID** that identifies them.  
Even though you log in with a username (like `andrew`), the system really sees you as a number.

Example:

```
Username: docker
PUID: 1030
```

If a Docker container runs as PUID `1026`, it behaves exactly like **you** when accessing files.

---

#### ✅ PGID = Group ID

**(Which group should the container belong to?)**

Similarly, every user belongs to one or more **groups**, each with a numeric ID.

Example:

```
Primary Group: dockergroup
PGID: 65356
```

If a container runs with `PGID=100`, it inherits the permissions of the `users` group on your NAS.

---

#### ✅ Why PUID & PGID Matter in Docker

By default, many Docker containers run as **root (admin)** inside the container.  
That sounds convenient… until those files hit your NAS filesystem.

Result?

- Files created with the wrong owner
- DSM shows them as `root` or `nobody`
- You can’t edit or delete them from File Station
- Permission denied errors when apps try to access shared folders
- Plex, Sonarr, Radarr, qBittorrent, etc. start failing randomly

**This is why most “Docker on Synology broke my setup” issues are actually permission problems.**

---

#### ✅ The Solution: Run Docker containers as YOUR user

Most well-made container images (especially from LinuxServer.io) let you specify:

```
PUID=1030  # your user ID
PGID=65356 # your group ID
```

This tells the container:

> “Act like THIS Synology user when accessing files.”

That means:  
✅ Containers create files you can edit  
✅ Apps can read/write your media folders  
✅ No more broken permissions  
✅ No more `chmod 777` (dangerous hack)  
✅ Everything behaves as expected

---

#### ✅ In short:

- **PUID = Which user the container runs as**
- **PGID = Which group the container runs under**
- Set them correctly → everything works smoothly
- Set them wrong → endless permission hell

### How Synology Handles Users and Permissions

To properly use PUID and PGID with Docker on Synology, you first need to understand how **Synology DSM manages users, groups, and file permissions.** It’s similar to standard Linux… but with a few Synology-specific quirks that can trip you up if you’re not aware of them.

Let’s break it down simply and practically.

---

#### ✅ 1. Every DSM user is really a Linux user (with a numeric ID)

When you create a user in DSM (e.g., `andrew`), Synology quietly creates a **Linux user behind the scenes** with a numeric **UID (PUID)**.

Example:

```
User: docker
PUID (UID): 1030
```

Even though DSM shows friendly names, Docker and Linux care about the **numbers**, not the names.

---

#### ✅ 2. Every user also belongs to one or more groups (PGID)

Similarly, each user is assigned to at least one **group**.

Example:

```
Group: dockergroup
PGID (GID): 65356
```

Groups are important because **permissions can be assigned to a whole group.**

---

#### ✅ 3. Synology’s special groups

When you create a user, Synology often puts them in common groups like:

- `users` → PGID 100 (most common default)
- `administrators` → admin-level access in DSM
- Custom groups → if you make them

**Important:** Being in the `administrators` DSM group does **not** always guarantee filesystem-level write access to every folder. You still need proper folder permissions set in Shared Folder settings.

---

#### ✅ 4. Shared Folder permissions matter more than Linux permissions (on Synology)

Synology DSM sits on top of Linux and adds an additional layer of permissions through Shared Folder ACLs (Access Control Lists).

**This means:**  
Even if your user has the correct UID and GID,  
✅ If DSM Shared Folder permissions allow access → good  
❌ If DSM denies access → container STILL can’t write

So for Docker containers to access shared folders, you must:

- Set correct PUID/PGID in container
- Give that user (or group) Read/Write access to the Shared Folder in DSM

---

#### ✅ 5. Why “root” inside containers can still fail on Synology

Some users think:

> “If a container runs as root, it can do anything.”

**Wrong.**  
Root inside the container does **not** automatically bypass DSM shared folder permissions.  
Synology’s ACLs can still block access.

So running everything as root is NOT a safe or reliable solution—and it can cause major security risks.

---

#### ✅ 6. Why we match Docker container users to DSM users

By setting:

```
PUID = your Synology user ID
PGID = your Synology group ID
```

…we ensure containers operate with the **same permissions** as your DSM user.

This gives containers access to:  
✅ Media folders  
✅ Download folders  
✅ Config folders  
✅ Any shared folder your user can access

**No hacks. No chmod 777 (which is insecure). No permission errors.**

---

#### ✅ 7. How Synology permissions flow

**DSM User** → has **UID (PUID)**  
↓  
Belongs to **Group** → has **GID (PGID)**  
↓  
DSM Shared Folder permissions determine access  
↓  
Docker container runs as PUID/PGID  
↓  
Container inherits user’s access level

**Match the container user to your DSM user = perfect harmony.**

### How to Find Your PUID/PGID on Synology (Command Example)

Now that you understand why PUID and PGID matter—and how Synology handles users and groups—let’s actually *get* your values.

You only need to do this **once per user**, and then you can reuse these values in **every docker-compose.yml** or container configuration.

There are two easy ways: **GUI method (no terminal)** or **SSH method (recommended).**

---

#### ✅ Method 1: Find PUID/PGID via SSH (Recommended)

This method is fast, accurate, and works every time.

#### Step 1: Enable SSH (if not already)

Go to:  
**Control Panel → Terminal & SNMP → Enable SSH**

#### Step 2: Connect via SSH

Use Terminal (Mac/Linux) or PuTTY (Windows):

```bash
ssh yourusername@your-nas-ip
```

#### Step 3: Run `id` command:

```bash
id yourusername
```

**Example output:**

```
uid=1026(yourusername) gid=100(users) groups=100(users), 101(administrators)
```

✅ **PUID = 1030**  
✅ **PGID = 65356**

That’s it! You now have your PUID and PGID.

---

#### ✅ Method 2: Find PUID/PGID via DSM GUI (No SSH Required)

You can also find the **PGID (Group ID)** in DSM:

1. Go to **Control Panel → User & Group**
2. Click the **Group** tab
3. Select `users` (or whatever group your account is in)
4. Click **Edit → Group ID**

This shows the **PGID** (usually 100).

**But what about PUID?**

Synology does **not** show the user’s UID (PUID) in the GUI—so if you want the exact numeric PUID, you still need to use SSH or a script.

---

#### ✅ Method 3 (Alternative): List all users with UIDs

In SSH:

```bash
cat /etc/passwd
```

You’ll see something like:

```
yourusername:x:1026:100::/var/services/homes/yourusername:/usr/sbin/nologin
```

The format is:

```
username : x : UID : GID : ...
```

So:

- **UID (3rd value) = PUID**
- **GID (4th value) = PGID**

---

#### ✅ Important Notes

✅ PUID and PGID values **never change** unless you delete and recreate the user.  
✅ Use the **same PUID/PGID in all your containers** for consistency.  
✅ If multiple containers need to share the same folders (e.g., Sonarr, Radarr, qBittorrent), they should **all use the same PUID/PGID.**

---

#### ✅ Example (You’ll use something like this in docker-compose)

```
environment:
  - PUID=1030
  - PGID=65356
  - TZ=America/New_York
```

Now, Docker containers will access files with the **same permissions as your DSM user.**

### How to Use PUID/PGID in docker-compose

Now that you’ve found your **PUID** (user ID) and **PGID** (group ID), you’ll wire them into your containers so they read/write files as **your DSM user**. This is the clean, safe way to avoid permission weirdness on Synology.

Most high-quality images (LinuxServer.io, etc.) support `PUID` and `PGID` as environment variables. You’ll also mount volumes to your organized folders so config/data live outside the container.

---

#### ✅ The Pattern (copy/paste template)

Create your stack folder (e.g., `/volume1/docker/compose/media-stack/`) and add:

**`.env`**

```
PUID=1026
PGID=100
TZ=America/Chicago
DOCKER_ROOT=/volume1/docker
MEDIA_ROOT=/volume1/media
DL_ROOT=/volume1/downloads
```

**`docker-compose.yml`**

```yaml
version: "3.9"
services:
  example-app:
    image: lscr.io/linuxserver/example-app:1.2.3
    container_name: example-app
    environment:
      - PUID=${PUID}
      - PGID=${PGID}
      - TZ=${TZ}
    volumes:
      - ${DOCKER_ROOT}/config/example-app:/config
      - ${DOCKER_ROOT}/data/example-app:/data
      - ${MEDIA_ROOT}:/media:ro
      - ${DL_ROOT}:/downloads
    ports:
      - "8080:8080"
    restart: unless-stopped
```

**Why this works**

- The container runs as your user (`PUID/PGID`), so file ownership matches DSM.
- Volumes map to your clean folders (`/docker/config`, `/docker/data`, plus `/media`, `/downloads`).
- `.env` keeps IDs, paths, and timezone in one place—easy to reuse across services.

---

#### 🎬 Real examples (common apps)

**Sonarr**

```yaml
sonarr:
  image: lscr.io/linuxserver/sonarr:latest
  container_name: sonarr
  environment:
    - PUID=${PUID}
    - PGID=${PGID}
    - TZ=${TZ}
  volumes:
    - ${DOCKER_ROOT}/config/sonarr:/config
    - ${MEDIA_ROOT}/tv:/tv
    - ${DL_ROOT}:/downloads
  ports:
    - "8989:8989"
  networks: [media_net]
  restart: unless-stopped
```

**Radarr**

```yaml
radarr:
  image: lscr.io/linuxserver/radarr:latest
  container_name: radarr
  environment:
    - PUID=${PUID}
    - PGID=${PGID}
    - TZ=${TZ}
  volumes:
    - ${DOCKER_ROOT}/config/radarr:/config
    - ${MEDIA_ROOT}/movies:/movies
    - ${DL_ROOT}:/downloads
  ports:
    - "7878:7878"
  networks: [media_net]
  restart: unless-stopped
```

**qBittorrent**

```yaml
qbittorrent:
  image: lscr.io/linuxserver/qbittorrent:latest
  container_name: qbittorrent
  environment:
    - PUID=${PUID}
    - PGID=${PGID}
    - TZ=${TZ}
    - WEBUI_PORT=8090
  volumes:
    - ${DOCKER_ROOT}/config/qbittorrent:/config
    - ${DL_ROOT}:/downloads
  ports:
    - "8090:8090"     # Web UI
    - "6881:6881"     # TCP
    - "6881:6881/udp" # UDP
  networks: [media_net]
  restart: unless-stopped
```

**Network (shared across media apps)**

```yaml
networks:
  media_net:
    driver: bridge
```

---

#### 🧰 Alternative: `user:` directive (when images don’t support PUID/PGID)

Some images don’t accept `PUID/PGID`. Use Docker’s built-in `user:` to run the process as your UID:GID:

```yaml
some-app:
  image: ghcr.io/vendor/some-app:stable
  user: "${PUID}:${PGID}"
  volumes:
    - ${DOCKER_ROOT}/config/some-app:/config
```

Same effect: the process writes files as your user.

---

#### 🔐 Ownership & permissions (set once, then forget)

Even with correct PUID/PGID, existing folders might be owned by `root` or another user. Fix ownership on your Docker folders **once**:

**Via SSH:**

```bash
sudo chown -R 1026:100 /volume1/docker
sudo chown -R 1026:100 /volume1/media
sudo chown -R 1026:100 /volume1/downloads
```

Replace `1026:100` with your `PUID:PGID`.

**Via DSM File Station:**

- Right-click folder → **Properties → Permission**
- Ensure your user (and/or `users` group) has **Read/Write**
- Apply to **This folder, subfolders and files**

**DSM Shared Folder ACLs matter.** Your user must have RW access at the shared-folder level (not just Linux ownership).

---

#### 🧾 Optional niceties

- **`UMASK`**: Many LinuxServer images support `UMASK_SET` (e.g., `002`), controlling default file permissions created by the app. `environment: - UMASK_SET=002`
- **Log limits**: Prevent runaway logs from filling disks. `logging: driver: "json-file" options: max-size: "10m" max-file: "3"`
- **Read-only mounts**: For safety, mount media as read-only when the app only needs to read. `- ${MEDIA_ROOT}:/media:ro`

---

#### ✅ Quick checklist

- `.env` contains **PUID**, **PGID**, **TZ**, and base paths
- Each service sets `PUID/PGID` **or** `user: "${PUID}:${PGID}"`
- Volumes map to **/docker/config**, **/docker/data**, not random places
- DSM Shared Folder permissions grant your user **Read/Write**
- Ownership of mapped folders matches your **PUID:PGID**
- Optional: set `UMASK`, log limits, and read-only mounts

Get these right and 90% of “Docker on Synology” permission gremlins vanish for good.

### Avoiding “Permission Denied” Errors

Let’s be honest:  
**“Permission denied” is the single most common—and most frustrating—error people face when running Docker on Synology.**

The good news?  
Once you understand why it happens and follow a few simple best practices, you can **avoid these errors permanently.** No more chmod 777. No more random script hacks. Just clean, consistent access that *always works.*

Let’s break down how to stay out of permission hell.

---

#### ✅ 1. Always set PUID and PGID correctly

As covered earlier—this is the foundation.

**In docker-compose:**

```
environment:
  - PUID=1030
  - PGID=65356
```

This tells the container to run as **your DSM user**, so it inherits your access rights.

**If you skip this…**  
The container might run as `root` or a random user and create files you can’t manage.

---

#### ✅ 2. Give your DSM user proper access to shared folders

Even with the correct PUID/PGID, **DSM Shared Folder permissions override everything.**

To fix:

1. Go to **Control Panel → Shared Folder**
2. Select the folder (e.g., media, downloads, docker)
3. Click **Edit → Permissions**
4. Make sure **your user OR the `users` group** has **Read/Write**
5. Apply to: **This folder, subfolders, and files**

✅ This step alone fixes 50% of issues people have.

---

#### ✅ 3. Make sure the folder ownership matches your user

Even with correct permissions, old files may still be owned by `root` or another user.

**Fix via SSH:**

```bash
sudo chown -R 1026:100 /volume1/docker
sudo chown -R 1026:100 /volume1/media
sudo chown -R 1026:100 /volume1/downloads
```

Replace `1026:100` with your actual PUID:PGID.

Or use DSM File Station:

- Right-click folder → Properties → Permission
- Set user as owner → Apply to all

✅ Do this once per folder—it saves hours later.

---

#### ✅ 4. Use consistent volume mapping paths

**Wrong:**

```
/config:/config
/media:/volume1/media
/data:/volume1/docker/data
```

Container doesn’t know where it is writing → permission conflicts.

**Correct:**

```
/volume1/docker/config/app:/config
/volume1/media:/media
/volume1/downloads:/downloads
```

✅ Use absolute, consistent paths  
✅ Avoid mix-and-match between host and container paths  
✅ Match the folder structure we created earlier

---

#### ✅ 5. Don’t let Synology apps “own” your Docker folders

Some Synology packages (e.g., Download Station, Video Station, Media Server) take control of folders and set weird permissions.

If you’re using Docker for media:

- **Stop using Synology’s built-in media apps**
- Use Docker apps (Sonarr/Radarr/etc.)
- Maintain your own folder structure

✅ Avoid ACL conflicts  
✅ Avoid “System Internal User” ownership issues

---

#### ✅ 6. Never chmod 777 EVERYTHING (seriously… don’t)

Yes, `chmod -R 777` seems like an easy fix.  
No, it’s not.

Problems with 777:

- Removes all security
- Breaks DSM expectations
- Can cause unpredictable behavior
- DSM or Docker might reset permissions anyway
- Other apps could mess with your data

**Use proper ownership and ACLs instead.**

---

#### ✅ 7. Keep PUID/PGID consistent across all containers in the same stack

If Plex, Sonarr, Radarr, qBittorrent, and Bazarr all access the same `/media` or `/downloads` folder, they must **all run as the same user/group.**

✅ Use the **same PUID/PGID in every service** in your docker-compose.yml

---

#### ✅ 8. Pro tip: Use the `users` group as your PGID

Most Synology users belong to the `users` group (GID 100).  
If all containers use `PGID=100`, they all share group-level access.

✅ This makes inter-container file access consistent and safe  
✅ Avoids syncing issues between apps

---

#### ✅ 9. If a container still fails—check logs first

Use:

```bash
docker-compose logs appname
```

or

```bash
docker logs <container-name>
```

Look for phrases like:

- “Permission denied”
- “Access is denied”
- “Read-only filesystem”

This confirms the issue and points you to the correct folder.

---

#### ✅ 10. Final sanity checklist

Before launching containers, verify:

✅ PUID & PGID are correct  
✅ Your DSM user has RW access to the shared folders  
✅ Folder ownership matches your PUID:PGID  
✅ Volume paths are correct and consistent  
✅ No Synology apps are interfering  
✅ You’re not relying on chmod 777 hacks

Get these right, and **permission issues almost completely disappear.**

---

#### ✅ Bottom line:

“Permission denied” isn’t Docker being difficult.  
It’s just the system doing exactly what you (unknowingly) told it to do.

By aligning **PUID, PGID, DSM permissions, ownership, and volume mapping**, you transform Docker on Synology from unpredictable… to rock solid.

## Example: Running a Simple Container in the GUI (to Understand the Basics)

### Pulling an Image

Before you can run a container, you need the **image**—the blueprint that defines what the container actually is. In the Docker world, pulling an image is like downloading an app before installing it.

Container Manager makes this easy through its **Registry** feature.

---

#### ✅ Step 1: Open Container Manager

Go to  
**Main Menu → Container Manager → Registry**

This is Synology’s built-in search interface for Docker Hub and other registries.

---

#### ✅ Step 2: Search for the image you want

In the search bar, type the name of the image.

For this example, let’s use something simple like **hello-world** or **linuxserver/sonarr** (if you want to see a real app).

Examples you might search:

- `hello-world` (for testing)
- `lscr.io/linuxserver/sonarr`
- `nginx`
- `portainer`
- `uptime-kuma`

---

#### ✅ Step 3: Choose the **correct** image

You’ll often see many results with similar names.

**Tips for choosing the right one:**  
✅ Prefer official images (`nginx`, `postgres`, `hello-world`, etc.)  
✅ Or trusted maintainers (like `lscr.io/linuxserver/*`)  
❌ Avoid random usernames unless you trust the source

You can right-click and **View Details** to see:

- Description
- Tags available
- Docker Hub page
- Pull count (popularity)
- Last updated (freshness)

---

#### ✅ Step 4: Select the version/tag

When you find the right image, **double-click it.**

Container Manager will show a list of tags like:

- `latest` (default, but risky if it changes)
- `stable`
- Version numbers (`3.0.10`, `1.32.2`, etc.)
- `develop` or `nightly` (bleeding edge)

**Best practice:**  
✅ Use specific version tags for long-term reliability  
❌ Avoid `latest` in production environments

For this example, we can use `latest` since we’re just testing.

---

#### ✅ Step 5: Click **Download**

Container Manager will begin pulling the image.

You can view progress in the **Image** tab.

Once complete, you’ll see something like:

```
REPOSITORY: lscr.io/linuxserver/sonarr
TAG: latest
SIZE: 523 MB
```

Great! You now have the image locally and can create a container from it.

---

#### ✅ Pro Tip:

You **don’t** have to manually pull the image first—Container Manager will auto-download an image when you create a container.  
But pulling first gives you control and helps verify you’re getting the right thing.

---

### ✅ Bottom Line:

**Pulling an image = downloading the container “app.”**  
Once it’s pulled, you’re ready to actually create and configure the container.

### Setting Ports and Volumes

Once the image is downloaded, the next step in the GUI is to **create the container**—and this is where two of the most important Docker concepts come into play:

✅ **Ports** – how the container communicates with your network  
✅ **Volumes** – how the container stores data outside itself (so it survives restarts and updates)

Understanding these two concepts is CRITICAL before moving to docker-compose, so let’s break them down in the GUI.

---

#### ✅ Step 1: Create the container

Go to:  
**Container Manager → Image tab → Select your image → Launch / Run**

This opens a multi-step wizard where you configure the container.

---

#### ✅ Step 2: Set the Container Name (Keep it clean!)

Give it something short and descriptive:

- `sonarr`
- `uptime-kuma`
- `nginx-test`

Avoid long or random names. This name is what Docker uses to reference the container internally (e.g., in networks).

---

#### ✅ Step 3: Configure **Ports** (Host ↔ Container)

Ports control how traffic flows between your NAS and the container.

You’ll see two numbers:

```
Local Port (Host)  →  Container Port
```

Examples:

- `8989:8989` (Sonarr)
- `7878:7878` (Radarr)
- `32400:32400` (Plex)
- `80:80` (web server)

**Rule of thumb:**

- The **right side (container port)** is the **internal port** the app listens on — DO NOT CHANGE IT unless the documentation says so.
- The **left side (local/host port)** is the port you connect to from your browser or LAN.

**Tip:** If a port is already in use, change the left side, e.g.:

```
8090:8989
```

---

#### ✅ Step 4: Configure **Volumes** (Persistent data)

Containers are **ephemeral**—they can be deleted or rebuilt at any time.  
But your **config and data must survive.**

That’s where volumes come in.

Click **Volume → Add Folder**  
Choose a location in your `docker` shared folder (the structure we built earlier!)

Example:

```
Local path (host)      →   Container path
/docker/config/sonarr  →   /config
/docker/data/sonarr    →   /data
```

**Why this matters:**  
✅ Persists settings  
✅ Saves databases & metadata  
✅ Lets you rebuild or update containers without losing data  
✅ Keeps everything clean and centralized

**Never rely on the container’s internal filesystem for config!**

---

#### ✅ Step 5: (Optional) Mount media or downloads folders

If your app needs access to other shared folders (e.g., Plex, Sonarr, Radarr, qBittorrent), mount them too:

```
/volume1/media/tv         → /tv
/volume1/media/movies     → /movies
/volume1/downloads        → /downloads
```

**Make paths consistent across apps!**  
If Sonarr thinks downloads are at `/downloads`, your downloader must mount the same path.

---

#### ✅ Step 6: Set permissions (this interacts with PUID/PGID!)

Volumes only work correctly if the container has permission to access them, so make sure:

- The host folders are owned by the same PUID/PGID you’ll run the container with (we covered this earlier).
- DSM Shared Folder permissions give your user Read/Write access.

Otherwise: **Permission Denied** nightmares.

---

#### ✅ Recap: Ports vs Volumes

| Feature | Purpose | Example |
| --- | --- | --- |
| Ports | Expose web/app access | `7878:7878` (Radarr) |
| Volumes | Persist config/data | `/docker/config/radarr:/config` |
| Media mounts | Share media | `/volume1/media/movies:/movies` |
| Download mounts | Share completed downloads | `/volume1/downloads:/downloads` |

Get these two things right, and 80% of your container will just *work.*

### Restart Policies

Docker containers don’t always stay running forever—your NAS might reboot, Docker might restart, or a container might crash. Without a **restart policy**, your services could silently stay offline until you manually start them again.

That’s not acceptable for a home server that’s supposed to run 24/7.

So before launching a container in the GUI, you MUST set the correct **restart policy.**

---

#### ✅ What Is a Restart Policy?

A restart policy tells Docker **when to automatically restart a container.**

You’ll typically see these options in Container Manager:

- **No** → Never restart (default, and BAD for most apps)
- **On failure** → Only restart if the container exits with an error
- **Unless stopped** → Always restart unless *you* stop it
- **Always** → Restart no matter what (even after manual stop)

---

#### ✅ Which one should you choose?

##### ✅ Best Option: **Unless stopped**

This is the sweet spot.

- Container will start on boot ✅
- Will auto-restart if it crashes ✅
- Will NOT restart if *you* manually stop it ✅

**This is the recommended setting for 99% of containers.**

---

##### ✅ Also acceptable: **Always**

Use this only if you want the container to restart even if you stop it manually.  
It’s slightly more aggressive—but fine for mission-critical containers.

---

##### ❌ Avoid: **No**

- Default in GUI (annoyingly)
- Container will NOT restart after reboot
- Easy to forget
- Breaks things silently

This is the #1 reason people wonder,  
“Why is my container offline after I rebooted my NAS?”

---

##### ❌ Avoid: **On failure**

Sounds useful, but misleading:

- If the container crashes → restarts (good)
- If DSM reboots → DOES NOT start (bad)

So it doesn’t really protect you.

---

#### ✅ Where to set it (in the GUI)

In Container Manager wizard:

1. Launch → Advanced Settings
2. Find **“Enable auto-restart”** or **“Restart policy”**
3. Select **Unless Stopped**

If you’ve already created the container, you can edit it:

- Stop container
- Edit
- Change restart policy
- Save
- Start again

---

#### ✅ Why restart policies matter

Without a proper restart policy:  
❌ After a power outage → your apps stay offline  
❌ After a DSM update → apps don’t return  
❌ After a crash → media automation stops  
❌ You’ll get weird failures (Sonarr can’t connect to downloader, etc.)

With `unless-stopped`:  
✅ Everything self-recovers  
✅ Your media stack survives reboots  
✅ You don’t need to babysit Docker  
✅ Your server acts like a real server

---

#### ✅ Bonus: docker-compose makes this even easier

Instead of clicking menus, in compose you just add:

```
restart: unless-stopped
```

One line per service = total reliability.  
This is one of MANY reasons docker-compose is superior.

### Starting the Container

Now comes the satisfying part — actually **launching** your container and watching it come to life. This is where all your careful setup (ports, volumes, and restart policies) pays off.

Let’s go step by step through what happens when you hit **Start** in the GUI, and what to check afterward.

---

#### ✅ Step 1: Review your settings before launching

Before you click that **Apply** or **Run** button in Container Manager:

- Double-check your **port mappings**
- Confirm all **volume paths** exist and point to the right folders
- Make sure **restart policy** = `Unless Stopped`
- (Optional but smart) Confirm your environment variables (PUID, PGID, TZ) are correct

Think of this as your pre-flight checklist before takeoff. Fixing a typo now is faster than troubleshooting it later.

---

#### ✅ Step 2: Click **Apply** or **Next → Done**

Container Manager will now:

1. Create the container from your chosen image
2. Apply all settings (ports, volumes, env vars, restart policy)
3. Start the container for the first time

You’ll see a spinning indicator in the **Containers** tab while it initializes.

---

#### ✅ Step 3: Confirm the container is running

Go to **Container Manager → Containers → Running**.

You should see your new container listed with:

- **Green status dot** = running
- CPU and memory activity graphs
- Uptime counter increasing

If it’s red or keeps restarting, click the container → **Details → Log** to see what’s wrong (usually a permission path or missing file issue).

---

#### ✅ Step 4: Test the container

If it’s a web app (Sonarr, Radarr, Uptime Kuma, Portainer, etc.), open it in your browser using your NAS IP and mapped port.

For example:

```
http://192.168.1.50:8989
```

✅ If it loads — congratulations, your first Docker container is running!  
❌ If it fails — check:

- You’re using the correct port mapping
- DSM Firewall isn’t blocking it
- Container didn’t crash immediately (check logs)

---

#### ✅ Step 5: (Optional) Check logs from Container Manager

Inside Container Manager:

- Select your container
- Click **Details → Log**

This shows all console output — useful for diagnosing startup errors, permission issues, or missing dependencies.

If you see errors like:

```
Permission denied
Cannot create directory
Unable to write to config
```

That’s your cue to revisit PUID/PGID or DSM folder permissions.

---

#### ✅ Step 6: Verify persistence

Restart your NAS or stop/start the container from the GUI.

If:  
✅ Container auto-starts  
✅ Config is still there (same settings, same library)

Then you’ve officially nailed persistent storage and restart behavior.

---

#### ✅ Step 7: Celebrate responsibly

This single container represents everything you’ll need for complex stacks later:

- Networking
- Port mappings
- Persistent volumes
- Permissions
- Restart policies

Once you’re comfortable doing this manually, you’ll truly appreciate the **simplicity of docker-compose**, which automates all these steps with one file.

### Where the GUI Falls Short (No env files, painful edits, no version control)

Running a single container in the GUI is fine. It teaches you the basics.  
But the moment you try to build a **real home server setup** with multiple containers—media apps, automation tools, VPNs, reverse proxies—the GUI becomes a **productivity killer** and a **reliability risk.**

Here’s where the wheels fall off:

---

#### ❌ 1. No `.env` file support (everything must be typed manually)

In the GUI, you must manually enter environment variables like:

- `PUID=1026`
- `PGID=100`
- `TZ=America/Chicago`
- API keys
- Database credentials

**Problems:**

- Easy to mistype
- Easy to forget
- Values hidden deep in GUI tabs
- Must re-enter everything if you recreate the container
- No way to reuse variables across containers

With docker-compose, `.env` files centralize everything. One change applies everywhere.

---

#### ❌ 2. Editing a container is PAINFUL

Want to change **one setting**?

In GUI:

- Stop container
- Click Edit
- Click through tabs (General → Volume → Port Settings → Environment → Advanced)
- Change one field
- Save
- Restart

Worse: Certain changes (like ports or volume mappings) **force you to delete and recreate the container.** Guess what happens then?

✅ You lose all those manually entered settings  
✅ You redo everything from memory  
✅ You pray you didn’t miss something

In docker-compose:

- Edit one line in `docker-compose.yml`
- `docker-compose up -d`

Done in seconds.

---

#### ❌ 3. No version control or history of changes

In GUI:

- You have ZERO visibility into what changed and when.
- You can’t compare old vs new settings.
- You can’t roll back a working config.
- You can’t share configurations.
- You can’t store your setup in GitHub or a backup.

In docker-compose:

- Every change is saved in text.
- You can use Git for history.
- You can test changes safely.
- You can roll back with one commit.

---

#### ❌ 4. No real automation (everything is manual)

With GUI:

- Every container is created manually.
- Every update is manual.
- Every volume mapping is manual.
- Every environment variable is manual.
- There is no way to script or automate anything.

With docker-compose:

- One file defines everything.
- One command deploys everything.
- One command updates everything.
- One command rebuilds everything.

---

#### ❌ 5. No structure for complex stacks

You can’t define:

- Networks for containers to talk to each other
- Startup order (e.g., database BEFORE app)
- Shared variables across services
- Labels (for reverse proxies or Watchtower)
- Healthchecks
- Dependencies

docker-compose was DESIGNED for multi-service apps. GUI was not.

---

#### ❌ 6. No portability (your setup is trapped in Synology)

With GUI:

- Settings are hidden inside Synology’s internal database.
- You can’t export them.
- You can’t copy them.
- You can’t move them to another machine.
- You’re locked in.

With compose:

- Copy `docker-compose.yml` + `.env` + config folders
- Paste onto ANY server (Synology, Unraid, Proxmox, Ubuntu, cloud, etc.)
- Run `docker-compose up -d`
- Done.

Your infrastructure is now **portable and future-proof.**

---

#### ❌ 7. Debugging is harder

In the GUI:

- Logs are hidden
- Health status is vague
- You have to click through multiple tabs
- You don’t see the full picture of how containers are connected

In compose:

- Everything is transparent
- You see exactly how containers link
- Logs can be streamed with `docker-compose logs -f`
- Issues are easier to isolate

---

#### ✅ The GUI is good for learning. docker-compose is good for living.

| Task | GUI | docker-compose |
| --- | --- | --- |
| Testing one container | ✅ Easy | ✅ Easy |
| Long-term reliability | ❌ Painful | ✅ Rock solid |
| Updates | ❌ Risky | ✅ Simple |
| Backups | ❌ Hard | ✅ Easy |
| Multi-container stacks | ❌ Nightmare | ✅ Designed for it |
| Automation | ❌ Impossible | ✅ Built-in |
| Portability | ❌ Locked to Synology | ✅ Runs anywhere |
| Version control | ❌ No | ✅ Yes |
| Professional | ❌ No | ✅ Yes |

---

#### ✅ Bottom Line:

The GUI is like using training wheels—great for your first ride.  
But if you want to build a **self-hosted media stack, email server, VPN, or any serious system**, those training wheels eventually slow you down or crash you.

**docker-compose isn’t just the better way…  
It’s the only scalable way.**

## The Better Way: Running Containers with docker-compose

### Why docker-compose is Superior

If the Container Manager GUI is “click to deploy,” then docker-compose is **“define your entire system in one file and run it with a single command.”**

It does everything the GUI can do…  
**plus everything the GUI *can’t*** — and it does it better, faster, cleaner, and more reliably.

Here’s exactly why docker-compose is the long-term solution for Synology users and homelab builders.

---

#### ✅ 1. All configuration in ONE file (YAML > clicking 20 menus)

Instead of clicking through 6 different GUI tabs and hoping you don’t miss something…  
you define everything in plain text:

```yaml
services:
  sonarr:
    image: lscr.io/linuxserver/sonarr
    ports:
      - 8989:8989
    volumes:
      - /docker/config/sonarr:/config
      - /media/tv:/tv
      - /downloads:/downloads
    environment:
      - PUID=1030
      - PGID=65356
    restart: unless-stopped
```

Readable. Reusable. Backed up. Version controlled.  
**Your entire system lives in one place.**

---

#### ✅ 2. Deploy or rebuild EVERYTHING with one command

In docker-compose:

```bash
docker-compose up -d
```

That’s it.  
Launches all containers, in order, with correct settings, instantly.

Rebuild after a crash?  
Same command.

Move to a new NAS or server?  
Same command.

Try that with the GUI (you won’t).

---

#### ✅ 3. Updates are safe, repeatable, and fast

Updating containers manually in the GUI = delete + recreate + re-enter settings = dangerous.

With compose:

```bash
docker-compose pull
docker-compose up -d
```

✅ Keeps your settings  
✅ Reuses your volumes  
✅ Restarts cleanly  
✅ Takes seconds  
✅ Safe to automate

---

#### ✅ 4. Multi-container stacks become effortless

Your media automation setup might include:

- Sonarr
- Radarr
- Prowlarr
- SABnzbd/qBittorrent
- Overseerr
- Bazarr
- Unpackerr
- Plex/Jellyfin
- Tautulli
- VPN or reverse proxy

In the GUI?  
**Absolute chaos.**

In docker-compose?  
One stack. One file.  
All services. One command.

---

#### ✅ 5. Cleaner, safer networking

In compose:

```yaml
networks:
  media_net:
    driver: bridge
```

All related containers join the same network automatically.

They communicate by **service name** (not IP), so it’s human-readable:

```
http://sonarr:8989
http://radarr:7878
http://qbittorrent:8080
```

No static IPs. No guesswork. No collisions.

---

#### ✅ 6. Environment variables + .env files

Store sensitive values and global config in a `.env` file:

```
PUID=1030
PGID=65356
TZ=America/Chicago
MEDIA_ROOT=/volume1/media
```

Then just reference them in compose:

```
environment:
  - PUID=${PUID}
  - PGID=${PGID}
  - TZ=${TZ}
```

✅ Easier to read  
✅ Easier to update  
✅ No hardcoded paths  
✅ One change updates EVERY container

---

#### ✅ 7. Full version control (Git FTW)

`docker-compose.yml` is just text.  
Which means you can put it in Git (`git init`) and now you have:

- History of every change
- Ability to roll back
- Easy comparisons
- Backup in the cloud (GitHub, GitLab, etc.)
- Share your setup or replicate it anywhere

GUI = no history  
docker-compose = infinite history

---

#### ✅ 8. Portability (Synology today, Proxmox tomorrow)

docker-compose is **platform-independent.**  
It doesn’t lock you into Synology. You can run the same stack on:

- Synology NAS
- Unraid
- TrueNAS
- Proxmox (VM or LXC)
- Ubuntu / Debian
- Raspberry Pi
- Cloud VPS / Bare metal server
- Even Kubernetes (with slight conversion)

Your infrastructure is now **future-proof.**

---

#### ✅ 9. Easier troubleshooting, clearer visibility

- `docker-compose logs -f` = live logs from all services
- `docker-compose ps` = which containers are running
- `docker-compose config` = validate config
- Everything in one file = instant visibility

No blind clicking. No guessing.  
**You actually understand your system.**

---

#### ✅ 10. Professional, reliable, maintainable

docker-compose is used by:

- DevOps engineers
- Software teams
- Production servers
- Enterprise infrastructure
- Experienced homelab admins

It’s not a “hack.”  
It’s **the standard** for managing multi-container applications.

If you want your NAS to run like a real server (and not a toy), docker-compose is the way.

---

#### ✅ Bottom Line:

**The GUI is fine to learn with.  
docker-compose is the way you actually live with Docker.**

It gives you:  
✅ Reliability  
✅ Automation  
✅ Portability  
✅ Easy updates  
✅ Clean backups  
✅ Professional structure  
✅ Future-proof confidence

Once you switch, you’ll wonder why you ever used the GUI.

### Enable SSH Access on Synology

To use docker-compose (and unlock the full power of Docker), you need access to the **command line (CLI)** on your Synology NAS. The GUI simply doesn’t provide enough control.

The good news?  
Enabling SSH on Synology is quick, safe, and opens the door to everything advanced users do:  
✅ docker CLI  
✅ docker-compose  
✅ File and folder management  
✅ Permission fixes  
✅ Backup automation  
✅ System troubleshooting

Let’s enable it the right way.

#### ✅ Step 1: Open DSM Control Panel

Go to:  
**Control Panel → Terminal & SNMP**

This is where Synology hides SSH access.

#### ✅ Step 2: Enable SSH service

Check the box:  
✅ **Enable SSH service**

Default port: **22**

You *can* change the port for security (e.g., 2222 or 22222), but:

- If you change it, make sure you remember it.
- Some apps (like Portainer) assume port 22, so if you plan to use them later, leaving 22 may be easier.

**For now, leaving it at 22 is fine.**

#### ✅ Step 3: Click Apply

SSH is now active and waiting for connections.

#### ✅ Step 4: Connect to your NAS via SSH

Use any terminal or SSH client:

**On Mac/Linux:**

```bash
ssh yourusername@192.168.x.x
```

**On Windows:**  
Use **PowerShell** or **PuTTY**:

```bash
ssh yourusername@192.168.x.x
```

Replace `yourusername` with your DSM user  
Replace `192.168.x.x` with your NAS IP

#### ✅ Step 5: Enter your DSM password

You’ll be prompted for your DSM password.

#### ✅ Use your admin-level DSM account (must be in the administrators group).

Once logged in, you’re in the Synology shell—basically Linux (BusyBox).

#### ✅ Step 6: Test basic Docker commands

Let’s verify that Docker CLI works:

```bash
docker ps
```

You should see a list of containers (or an empty list if none running).

Try:

```bash
docker info
```

You should see Docker version, CPU, storage driver, etc.

#### ✅ If these commands work → Docker Engine is running and ready.

Now you’re ready to use docker-compose.

#### ✅ Step 7 (Optional but recommended): Enable persistent SSH access

By default, DSM keeps SSH on permanently until you disable it.  
No extra steps required.

However, if **you care about security**, consider:

- Creating a **limited admin user just for SSH/Docker**
- Using **SSH keys** instead of password login
- Restricting SSH to LAN only via **DSM Firewall**
- Changing the SSH port from 22 to something custom

We’ll cover these in the **Security Best Practices** section later.

#### ✅ Why SSH is essential for docker-compose

With SSH access, you can:

- Navigate directories (`cd /volume1/docker/compose`)
- Create files (`docker-compose.yml`, `.env`)
- Run:
  - `docker-compose up -d`
  - `docker-compose ps`
  - `docker-compose pull`
  - `docker-compose logs -f`
- Fix permissions with `chown` and `chmod`
- Run custom scripts or backups
- Debug issues in seconds instead of fighting the GUI

#### ✅ Bottom Line:

Enabling SSH transforms your Synology from a “NAS appliance” into a **true Linux server** with full Docker control.

**docker-compose requires SSH.**  
So enabling SSH is the **first real step** toward building a reliable, automated, professional Docker environment.

### Optional: Install docker-compose (If Needed)

Here’s some great news:  
**On modern Synology DSM versions (7.1+), docker-compose is often already installed.**

Yep — you might not need to install anything at all.

But there’s a catch…

- Some DSM versions include an **older** version of docker-compose.
- Some models **don’t include it** at all.
- The **newer “Compose V2” plugin** might be present instead of the old `docker-compose` binary.

So let’s walk through how to check, and what to do if you need to install it manually.

---

#### ✅ Step 1: Check if docker-compose is already installed

SSH into your NAS and run:

```bash
docker-compose --version
```

**Example outputs:**

```bash
docker-compose version 1.29.2, build 5becea4c
```

✅ Compose V1 installed (works fine)

```bash
docker compose version v2.20.2
```

✅ Compose V2 plugin installed (even better)

```
command not found
```

❌ Not installed

---

#### ✅ Compose V1 vs V2: What’s the difference?

- **Compose V1:** Legacy Python-based tool (`docker-compose`)
- **Compose V2:** New official Docker plugin (`docker compose` with a space)

Both work the same for our purposes, but:  
✅ V2 is actively maintained  
✅ V2 has newer features  
✅ V2 is the future  
✅ V2 syntax is nearly identical

Good news: **If you have either version, you’re good to go.**

---

#### ✅ Step 2: Try the V2 syntax (just in case)

Even if V1 appears missing, try:

```bash
docker compose version
```

Notice the space!

If you see a version number → You already have Docker Compose V2 installed ✅

**Use `docker compose` instead of `docker-compose` in all commands.**

---

#### ✅ Step 3: If neither works… install it (easy method)

If your NAS doesn’t include compose, here are your options:

##### ✅ Option A (Best): Use a compose container (like Portainer or Dozzle with stacks)

Some tools (e.g., **Portainer** or **Dockge**) come with compose support and can manage stacks directly.  
We’ll cover Portainer in a later section — it’s awesome.

---

##### ✅ Option B: Install compose manually (binary method)

This works on most Synology models.

1. Find your architecture:

```
uname -m
```

- `x86_64` → Intel/AMD (good)
- `aarch64` or `armv7` → ARM (older models, Docker may not work anyway)

1. Download docker-compose binary:

```bash
sudo curl -L "https://github.com/docker/compose/releases/download/1.29.2/docker-compose-$(uname -s)-$(uname -m)" 
  -o /usr/local/bin/docker-compose
```

1. Make it executable:

```bash
sudo chmod +x /usr/local/bin/docker-compose
```

1. Verify:

```bash
docker-compose --version
```

✅ You now have docker-compose V1 installed manually.

---

##### ✅ Option C: Use Docker Compose V2 plugin (advanced)

You can install Compose V2 as a CLI plugin. This requires extra steps and may be overwritten by DSM updates.  
Best suited for users familiar with Linux package managers or Docker plugin paths.

---

#### ✅ Step 4: Where should docker-compose live?

The best location:

```
/usr/local/bin/docker-compose
```

Why?  
✅ In your PATH (so you can run it from anywhere)  
✅ Survives reboots  
✅ Standard Linux convention

---

#### ✅ Step 5: (Optional) Create an alias for convenience

If you only have V2 installed (`docker compose` with a space), but your muscle memory prefers `docker-compose`, add this:

Edit `~/.profile` or `~/.bashrc`:

```
alias docker-compose='docker compose'
```

Reload:

```bash
source ~/.profile
```

Now either command works. 🎉

---

#### ✅ Step 6: Test it!

Run:

```bash
docker compose version
docker-compose version
```

(whichever one you’re using)

If you see version output → ✅ You’re ready for docker-compose!

---

#### ✅ Bottom Line:

**Most Synology DSM 7 users already have docker-compose (V1 or V2).**  
If not, you can still install it easily using the binary method or use tools like Portainer/Dockge.

Once docker-compose is available, you unlock:  
✅ Multi-container stacks  
✅ One-command deployments  
✅ Easy updates  
✅ Clean backups  
✅ Full automation

### Create a docker-compose.yml File

Now that docker-compose is available on your Synology NAS, it’s time to create the **single most important file in your entire Docker setup**:

`docker-compose.yml`

This file is the **blueprint of your containers**—it defines how they run, where they store data, what ports they use, how they restart, and how they talk to each other.

Once this file exists, you’ll be able to deploy, update, rebuild, or migrate entire stacks with **one command**.

Let’s build it the right way.

---

#### ✅ Step 1: Choose where to store it (location matters!)

Remember our clean folder structure?

```
/volume1/docker/
    ├── compose/
    ├── config/
    ├── data/
    ├── logs/
```

Inside `/compose/`, create a folder for your stack. Example:

```
/volume1/docker/compose/media-stack/
```

This folder will hold:

- `docker-compose.yml`
- `.env` file (next section)
- Optional overrides or notes

**Why?**  
✅ Keeps compose files organized  
✅ Lets you run multiple stacks independently  
✅ Keeps everything version-controllable  
✅ Avoids clutter in /docker root

---

#### ✅ Step 2: Create the file

SSH into your NAS:

```bash
cd /volume1/docker/compose/media-stack
touch docker-compose.yml
```

Or create it using File Station or a code editor—just ensure the filename is exactly:

```
docker-compose.yml
```

(YAML is whitespace-sensitive; `.yaml` also works, but `.yml` is the norm.)

---

#### ✅ Step 3: Basic skeleton (starter template)

Here’s a minimal, clean template to start with:

```yaml
version: "3.9"

services:
  # Example service
  appname:
    image: lscr.io/linuxserver/appname:latest
    container_name: appname
    environment:
      - PUID=${PUID}
      - PGID=${PGID}
      - TZ=${TZ}
    volumes:
      - ${DOCKER_ROOT}/config/appname:/config
    ports:
      - "8080:8080"
    restart: unless-stopped
```

We’ll replace `appname` with real services like Sonarr, Radarr, Plex, etc.

---

#### ✅ Step 4: Use variables instead of hardcoding paths

Notice the `${PUID}`, `${PGID}`, `${TZ}`, and `${DOCKER_ROOT}` placeholders?

These come from a separate **`.env` file** that we’ll create next.  
Using a `.env` file keeps your compose clean, reusable, and easy to update.

Without variables, you’d be stuck writing:

```
/volume1/docker/config/sonarr
/volume1/docker/config/radarr
/volume1/docker/config/qbittorrent
...
```

With variables, you just do:

```
${DOCKER_ROOT}/config/sonarr
```

Much cleaner.

---

#### ✅ Step 5: YAML rules you MUST follow

YAML is easy… until it isn’t.  
Here are the golden rules:

✅ Use spaces (never tabs!)  
✅ Indent with **2 spaces** per level (standard)  
✅ Strings can be quoted `"8080:8080"` or unquoted `8080:8080` (quotes are safer)  
✅ Lists use `-` dashes:

```
environment:
  - PUID=1030
  - PGID=65356
```

✅ Key-value pairs use `:` colon with a space:

```
restart: unless-stopped
```

**Tip:** If your YAML won’t run, 95% of the time it’s an indentation issue.

---

#### ✅ Step 6: Validate your file before running it

Run this command to check for syntax errors:

```bash
docker-compose config
```

or (depending on version):

```bash
docker compose config
```

If it prints the config without errors → ✅ You’re good to go  
If there’s a YAML mistake → It will point it out before anything breaks

---

#### ✅ Step 7: (Optional but smart) Start small

Instead of throwing all 10 containers into your first compose file, start with **one simple container**, like this:

```yaml
version: "3.9"

services:
  uptime-kuma:
    image: louislam/uptime-kuma:latest
    container_name: uptime-kuma
    ports:
      - "3001:3001"
    volumes:
      - ${DOCKER_ROOT}/config/uptime-kuma:/app/data
    restart: unless-stopped
```

Then:

```bash
docker-compose up -d
```

If it works — congrats! You’ve just deployed your first container using compose. 🎉

Now you can scale up to full stacks with confidence.

---

#### ✅ Why this file changes EVERYTHING

Once `docker-compose.yml` exists…

You can:

- Deploy everything with **one command**
- Update containers without losing settings
- Rebuild from scratch in seconds
- Version control your entire setup
- Migrate to a new NAS/server in minutes
- Document your system automatically
- Share or replicate your stack easily
- Never touch the GUI again (if you don’t want to)

### Create a `.env` File for Secrets and Variables

Your `docker-compose.yml` is the blueprint.  
Your `.env` file is the **control panel**—it centralizes IDs, paths, ports, and secrets so you don’t hardcode them everywhere.

This makes your stack:

- Easier to read
- Safer to share (no secrets in YAML)
- Faster to update (one edit affects all services)
- Portable across machines (just swap paths/IDs in one place)

Let’s build a rock-solid `.env` for Synology.

---

#### ✅ Where the `.env` file lives

Place it **in the same folder** as your `docker-compose.yml`:

```
/volume1/docker/compose/media-stack/
  ├── docker-compose.yml
  └── .env
```

Compose automatically loads variables from `.env` in the current working directory.

---

#### ✅ Starter `.env` (copy/paste and adjust)

```
# --- Identity & timezone ---
PUID=1026
PGID=100
TZ=America/Chicago

# --- Base paths (adjust to your NAS layout) ---
DOCKER_ROOT=/volume1/docker
MEDIA_ROOT=/volume1/media
DL_ROOT=/volume1/downloads
LOG_ROOT=/volume1/docker/logs

# --- Network (optional custom bridge) ---
STACK_NETWORK=media_net

# --- App ports (centralize so you avoid collisions) ---
SONARR_PORT=8989
RADARR_PORT=7878
QBITTORRENT_WEBUI_PORT=8090
PROWLARR_PORT=9696
OVERSEERR_PORT=5055
PLEX_PORT=32400

# --- App secrets (examples — change in your setup) ---
PLEX_CLAIM=claim-xxxxx
QBITTORRENT_USER=admin
QBITTORRENT_PASS=changeme
```

Use these variables in your compose file like:

```
environment:
  - PUID=${PUID}
  - PGID=${PGID}
  - TZ=${TZ}
volumes:
  - ${DOCKER_ROOT}/config/sonarr:/config
ports:
  - "${SONARR_PORT}:8989"
```

---

#### ✅ What belongs in `.env`

Put anything that might change over time or be reused across services:

- **IDs & timezone:** `PUID`, `PGID`, `TZ`
- **Paths:** `DOCKER_ROOT`, `MEDIA_ROOT`, `DL_ROOT`, `LOG_ROOT`
- **Ports:** so you don’t hardcode numbers in YAML
- **Hostnames/domains:** `PUBLIC_FQDN`, `CF_TUNNEL_ID`, etc.
- **Secrets:** tokens, passwords, API keys (see security tips below)

---

#### 🧠 Naming conventions that scale

- Use **UPPERCASE** with underscores: `MEDIA_ROOT`, `SONARR_PORT`
- Group logically: base paths, network, ports, secrets
- Keep secrets clearly labeled: `*_TOKEN`, `*_PASS`, `*_KEY`

This makes your compose files read like documentation.

---

#### 🔐 Security tips for `.env`

- \*\* `.env` is plain text.\*\* Treat it like a keychain.
- Don’t commit `.env` to public repos. Add it to `.gitignore`: `echo ".env" >> .gitignore`
- For extra safety on Synology:
  - Restrict RW access to the compose folder to your admin user.
  - Consider DSM’s **Secrets Manager** or Docker secrets for high-sensitivity items (DB passwords, API keys). For many homelabs, a private `.env` with proper file permissions is sufficient.

---

## 🧪 Validate `.env` usage

From the stack folder:

```bash
docker compose config
# or
docker-compose config
```

Compose will render a merged, interpolated config.  
If a variable is missing or mistyped, it will tell you before anything deploys.

---

#### 🧰 Example: using `.env` across multiple services

```yaml
services:
  sonarr:
    image: lscr.io/linuxserver/sonarr:latest
    container_name: sonarr
    environment:
      - PUID=${PUID}
      - PGID=${PGID}
      - TZ=${TZ}
    volumes:
      - ${DOCKER_ROOT}/config/sonarr:/config
      - ${MEDIA_ROOT}/tv:/tv
      - ${DL_ROOT}:/downloads
    ports:
      - "${SONARR_PORT}:8989"
    networks: [${STACK_NETWORK}]
    restart: unless-stopped

  radarr:
    image: lscr.io/linuxserver/radarr:latest
    container_name: radarr
    environment:
      - PUID=${PUID}
      - PGID=${PGID}
      - TZ=${TZ}
    volumes:
      - ${DOCKER_ROOT}/config/radarr:/config
      - ${MEDIA_ROOT}/movies:/movies
      - ${DL_ROOT}:/downloads
    ports:
      - "${RADARR_PORT}:7878"
    networks: [${STACK_NETWORK}]
    restart: unless-stopped

networks:
  ${STACK_NETWORK}:
    driver: bridge
```

Now if you need to change a port or move your stack to `/volume2`, **one edit** in `.env` updates every service.

---

#### 🧼 Keep secrets out of logs and UI

Many images echo environment variables on startup. Avoid naming secrets in ways that show up in logs, and prefer **file-based secrets** if the image supports them (e.g., pass a path to a token file you keep outside your repo).

---

#### ✅ Bottom Line

- `.env` centralizes IDs, paths, ports, and secrets
- Compose auto-loads it from the stack directory
- Your YAML stays clean, portable, and safe to share
- Changes become **instant** and **system-wide**

### Example docker-compose Stack (e.g., Portainer or Nginx)

Let’s deploy a tiny—but genuinely useful—stack that proves the whole workflow:

- **Portainer** → a web UI to manage Docker (nice guardrails while you learn)
- **Nginx Proxy Manager (NPM)** → simple reverse proxy with built-in Let’s Encrypt

We’ll use the `.env` you created to keep things clean and portable.

---

#### 📁 Folder prep (once)

```
/volume1/docker/
  ├── compose/
  │   └── infra-stack/
  │       ├── docker-compose.yml
  │       └── .env
  ├── config/
  ├── data/
  └── logs/
```

**`.env` (add/confirm these keys):**

```
PUID=1026
PGID=100
TZ=America/Chicago

DOCKER_ROOT=/volume1/docker

# Ports (adjust if collisions)
PORTAINER_PORT=9443
NPM_HTTP=80
NPM_HTTPS=443
NPM_ADMIN=81

# Network
STACK_NETWORK=infra_net
```

---

#### `docker-compose.yml` (copy/paste)

```yaml
version: "3.9"

networks:
  ${STACK_NETWORK}:
    driver: bridge

services:
  # ---- Portainer (Docker management UI) ----
  portainer:
    image: portainer/portainer-ce:2.20.3
    container_name: portainer
    ports:
      - "${PORTAINER_PORT}:9443"     # https://NAS_IP:${PORTAINER_PORT}
    volumes:
      - /var/run/docker.sock:/var/run/docker.sock   # manages local Docker
      - ${DOCKER_ROOT}/data/portainer:/data
    environment:
      - TZ=${TZ}
      - PUID=${PUID}
      - PGID=${PGID}
    restart: unless-stopped
    networks: [${STACK_NETWORK}]

  # ---- Nginx Proxy Manager (easy reverse proxy + SSL) ----
  npm:
    image: jc21/nginx-proxy-manager:2.12.3
    container_name: nginx-proxy-manager
    ports:
      - "${NPM_HTTP}:80"     # public HTTP
      - "${NPM_HTTPS}:443"   # public HTTPS
      - "${NPM_ADMIN}:81"    # admin UI
    environment:
      - TZ=${TZ}
      - PUID=${PUID}
      - PGID=${PGID}
    volumes:
      - ${DOCKER_ROOT}/config/npm:/data
      - ${DOCKER_ROOT}/data/npm:/etc/letsencrypt
    restart: unless-stopped
    networks: [${STACK_NETWORK}]
```

> Notes
>
> - **Portainer** gives you a friendly UI for logs, exec shell, container stats, stacks (if you enable), and more.
> - **NPM** lets you publish pretty URLs (e.g., `sonarr.yourdomain.com`) and auto-issue Let’s Encrypt certs. If you don’t plan to expose anything, you can skip NPM for now.

---

#### Why this stack first?

- It proves **volumes**, **ports**, **PUID/PGID**, **networks**, and **restart policies**.
- It gives you tools you’ll keep using as the stack grows.
- It’s safe: if something fails, nothing critical is at risk.

---

#### Quick sanity checks

- Folders exist? `/volume1/docker/config/npm /volume1/docker/data/npm /volume1/docker/data/portainer` Create missing ones before first run to avoid root-owned dirs.
- DSM Shared Folder permissions grant your user **RW** on `/volume1/docker`.
- Nothing else is using ports **80/443/81/9443**. If they are, change ENV ports in `.env`.

---

#### What you’ll access after launch

- **Portainer (HTTPS):**  
  `https://NAS_IP:${PORTAINER_PORT}` → initialize admin user, point at local Docker (it’s automatic via the socket)
- **NPM Admin (HTTP):**  
  `http://NAS_IP:${NPM_ADMIN}`  
  Default creds (on first run):
  - Email: `admin@example.com`
  - Password: `changeme`  
    You’ll be forced to set real credentials.

> If you plan to expose services to the internet, wait until you’ve read the **Security Best Practices** section (VPN first, or Cloudflare Tunnel, or very careful proxying). For LAN-only access, keep ports internal to your network.

---

#### Common tweaks

- Prefer not to bind 80/443 on your NAS while testing?  
  Change `.env`: `NPM_HTTP=8080 NPM_HTTPS=8443` Then access NPM at `http://NAS_IP:81` (admin) and publish internal services via the proxy using those alt ports (works fine behind a router).
- Want NPM to store logs in your `/docker/logs/`?  
  Add: `logging: driver: "json-file" options: max-size: "10m" max-file: "3"`

---

#### Next steps (after this stack)

- Add **Uptime Kuma** to monitor your services.
- Add **Nginx Proxy Manager** hosts for Sonarr/Radarr/etc. once they’re running.
- Or skip NPM entirely and use **VPN-only** access (WireGuard/Tailscale) for maximum security.
-

### Launch Your Stack with One Command

Time to press the big green button. With your `docker-compose.yml` and `.env` in place, deploying the whole stack is a **single command** from the stack directory.

---

#### ✅ 1) Navigate to your stack folder

```bash
cd /volume1/docker/compose/infra-stack
```

Make sure both files exist:

```bash
ls -la
# expect:
# .env
# docker-compose.yml
```

---

#### ✅ 2) (Optional) Validate the config first

Catches YAML or variable mistakes before anything runs.

```bash
docker compose config   # Compose V2
# or
docker-compose config   # Compose V1
```

If this prints a merged config with no errors → you’re good.

---

#### ✅ 3) Launch in detached mode

```bash
docker compose up -d
# or
docker-compose up -d
```

**What this does:**

- Pulls images (if not present)
- Creates networks
- Creates volumes/binds
- Starts every service
- Applies restart policies

---

#### ✅ 4) Confirm everything is running

```bash
docker compose ps
# or
docker-compose ps
```

You should see `portainer` and `nginx-proxy-manager` in `Up` state with their mapped ports.

---

#### ✅ 5) First-run checks (quick wins)

- **Portainer (HTTPS):**  
  `https://NAS_IP:${PORTAINER_PORT}` → initialize admin user, confirm local environment is connected.
- **NPM Admin (HTTP):**  
  `http://NAS_IP:${NPM_ADMIN}` → set admin account (first-run setup), confirm `/data` persists under `${DOCKER_ROOT}/config/npm`.

---

#### 🧪 Troubleshooting fast (copy/paste)

**See live logs for everything at once:**

```bash
docker compose logs -f
# or
docker-compose logs -f
```

**See logs for one service:**

```bash
docker compose logs -f portainer
```

**Container won’t start? Common culprits:**

- **Folders don’t exist** → pre-create them (File Station or CLI) `mkdir -p /volume1/docker/config/npm /volume1/docker/data/npm /volume1/docker/data/portainer`
- **Permissions** (PUID/PGID mismatch) → fix ownership once `sudo chown -R 1026:100 /volume1/docker`
- **Port conflicts** (80/443/81/9443 in use) → change ports in `.env`, `up -d` again

---

#### 🔁 Updating the stack later

Pull new images and recreate cleanly **without losing config**:

```bash
docker compose pull
docker compose up -d
# or V1:
docker-compose pull
docker-compose up -d
```

---

#### 🛑 Stop or remove (safe to rebuild)

**Stop (keeps containers):**

```bash
docker compose stop
```

**Down (removes containers, keeps bind-mounted data):**

```bash
docker compose down
```

Your configs persist in `/volume1/docker/...`, so bringing the stack back is always one command away.

---

#### 🧼 Optional housekeeping

Remove old, unused images to free space:

```bash
docker image prune -f
```

(Do this **after** a successful update, not before.)

---

#### ✅ Bottom line

You’ve just deployed a **multi-service stack** with one command, fully repeatable and portable. This is the workflow you’ll use for your media stack, monitoring stack, and anything else you add.

### How to View Logs, Restart, Stop, or Rebuild the Stack

You’ve launched a stack—nice. Daily operations boil down to **four moves**: read logs, restart services, stop/start cleanly, and rebuild (update) without losing data. Here’s the tight, battle-tested workflow.

---

#### 📜 View Logs (live or historical)

**All services (live stream):**

```bash
docker compose logs -f
# or
docker-compose logs -f
```

**Single service (e.g., Sonarr):**

```bash
docker compose logs -f sonarr
```

**Show last N lines (handy for crashes):**

```bash
docker compose logs --tail=200 sonarr
```

**Quick health snapshot (status/ports):**

```bash
docker compose ps
```

> Tip: If logs explode in size, add log limits per service:

```yaml
logging:
  driver: "json-file"
  options:
    max-size: "10m"
    max-file: "3"
```

---

#### 🔁 Restart Containers

**Restart one service:**

```bash
docker compose restart radarr
```

**Restart the whole stack:**

```bash
docker compose restart
```

**Hard restart (stop then start) for a stubborn service:**

```bash
docker compose stop qbittorrent
docker compose start qbittorrent
```

> Pro move: If a container flaps (restarts repeatedly), check `docker compose logs -f <service>` for permission or port conflicts.

---

#### 🛑 Stop / Start the Stack

**Stop all services (keeps containers/images/volumes):**

```bash
docker compose stop
```

**Start again later:**

```bash
docker compose start
```

**Bring everything down (removes containers, keeps bind-mounted data):**

```bash
docker compose down
```

> You can safely run `down` anytime—your **configs and data** live in your mapped folders (`/docker/config`, `/docker/data`), not inside the containers.

---

#### 🧱 Rebuild a Service (change in config or env)

If you edited `docker-compose.yml` (ports, volumes, env vars) and need Docker to recreate the container:

**Recreate just one service (no data loss):**

```bash
docker compose up -d --force-recreate sonarr
```

**Recreate after changing image build args or to purge stale layers:**

```bash
docker compose up -d --build sonarr
```

---

#### ⬆️ Safe Updates (the golden path)

**Pull latest images for the stack:**

```bash
docker compose pull
```

**Recreate containers using the new images:**

```bash
docker compose up -d
```

**Verify versions:**

```bash
docker compose images
```

> If something breaks, roll back by pinning the previous **image tag** in your compose file (avoid `latest` for critical services).

---

#### 🔙 Roll Back Quickly

1. Edit `docker-compose.yml` to a known-good **tag** (e.g., `lscr.io/linuxserver/sonarr:4.0.3`).
2. Re-deploy:

```bash
docker compose up -d
```

> Keep a `CHANGELOG.md` or commit messages in Git so you know which versions worked.

---

#### 🧪 Healthchecks (catch failures early)

Add a healthcheck so `compose ps` shows HEALTHY/UNHEALTHY:

```
healthcheck:
  test: ["CMD", "curl", "-fsS", "http://localhost:8989/"]
  interval: 30s
  timeout: 5s
  retries: 5
```

**Check health:**

```bash
docker inspect --format='{{json .State.Health}}' sonarr | jq .
```

---

#### 🧹 Housekeeping & Space Recovery

**Stop the stack, remove old containers (keeps data):**

```bash
docker compose down
```

**Remove dangling images (post-update cleanup):**

```bash
docker image prune -f
```

**Deeper clean (only if you know what you’re pruning):**

```bash
docker system prune -f
```

---

#### 🧰 Fast Troubleshooting Cheats

- **Port conflict?** `` sudo netstat -tulpn | grep :8989 # or `ss -tulpn` `` Change host port in `.env`, redeploy.
- **Permissions error?** Re-check PUID/PGID, DSM ACLs, and ownership: `sudo chown -R 1026:100 /volume1/docker`
- **Wrong paths between apps?** Ensure **identical container paths** (e.g., all apps use `/downloads`).
- **Container crash-loop?** `docker compose logs -f <service> docker inspect <service> --format '{{.State.ExitCode}}'` Fix env/volumes/ports, then `up -d --force-recreate`.

---

#### 🧭 Zero-Downtime-ish Update (service-by-service)

For services with users (e.g., Overseerr, Sonarr, Radarr):

```bash
docker compose pull sonarr
docker compose up -d sonarr
docker compose ps
```

Update one at a time → less disruption.

---

#### ✅ Command Map

- **Logs (all / one):** `docker compose logs -f` / `docker compose logs -f <svc>`
- **Status:** `docker compose ps`
- **Restart:** `docker compose restart [<svc>]`
- **Stop/Start:** `docker compose stop|start`
- **Down/Up:** `docker compose down` → `docker compose up -d`
- **Update:** `docker compose pull` → `docker compose up -d`
- **Recreate:** `docker compose up -d --force-recreate <svc>`

Master these and your stack will feel bulletproof.

## Storing Config, Data, and Logs the Right Way

### Why Volume Mapping Is Critical

Containers are ephemeral by design. If you don’t map volumes:

- Updates nuke your settings
- Crashes corrupt in-container data
- Migrations become “reconfigure from scratch” week

**Map three things, always:**

1. **Config** → `/config` inside the container → `/${DOCKER_ROOT}/config/<app>`
2. **Operational data** → `/data` (or image-specific path) → `/${DOCKER_ROOT}/data/<app>`
3. **Domain data** (media/downloads/dbs) → `/movies`, `/tv`, `/downloads`, etc. → your NAS shares

Compose example:

```
volumes:
  - ${DOCKER_ROOT}/config/sonarr:/config
  - ${DOCKER_ROOT}/data/sonarr:/data
  - ${MEDIA_ROOT}/tv:/tv
  - ${DL_ROOT}:/downloads
```

---

#### tmp vs Persistent Data (What You Can Afford to Lose)

Not all bytes deserve a backup.

**tmp / cache (disposable):**

- Transcode scratch
- Thumbnail caches
- Temp downloads
- Build artifacts

Map to a RAM-backed or non-backed folder:

```
- /tmp:/tmp    # container temp
# or a non-backed SSD scratch path
```

**Persistent (must keep):**

- App configs (`/config`)
- Databases (Sonarr/Radarr histories, Overseerr DB)
- Plex metadata you care about (can be huge)
- Reverse proxy certs (NPM `/etc/letsencrypt`)

Strategy: **Back up configs daily, data weekly, media rarely (if at all).**

---

#### Where to Put Config Files

Keep all app brains in one place for sanity and backups:

```
/volume1/docker/config/
  ├── sonarr/
  ├── radarr/
  ├── qbittorrent/
  ├── overseerr/
  ├── plex/
  └── npm/
```

Rules of thumb:

- One subfolder per app
- Never mix config and media
- Own it with your `PUID:PGID`
- Snapshot (Btrfs) or back up frequently

Compose pattern:

```
- ${DOCKER_ROOT}/config/radarr:/config
```

---

#### Where to Store Media/Data

Media and downloads don’t belong in `/docker`. Put them in dedicated shares:

```
/volume1/media/
  ├── movies/
  └── tv/
/volume1/downloads/
  ├── torrents/
  └── usenet/
```

Map them read/write only where needed:

- Plex/Jellyfin: media **read-only** when possible
- Indexers/arr apps: RW to `/downloads`, RO to media folders
- Download client: RW to `/downloads` only

Examples:

```
# Plex
- ${MEDIA_ROOT}/movies:/movies:ro
- ${MEDIA_ROOT}/tv:/tv:ro

# qBittorrent
- ${DL_ROOT}:/downloads
```

Consistent container paths prevent “completed download can’t be found” drama.

---

#### Where to Store Logs

Centralize logs so they don’t bloat overlay layers and are easy to tail/rotate:

```
/volume1/docker/logs/
  ├── sonarr/
  ├── radarr/
  └── npm/
```

Compose:

```yaml
logging:
  driver: "json-file"
  options:
    max-size: "10m"
    max-file: "3"
```

Or bind explicit log paths if the image supports it:

```
- ${LOG_ROOT}/npm:/logs
```

Tip: Don’t back up logs—rotate and prune.

---

#### Making Everything Backup-Friendly

Backups are boring when your layout is clean.

**Back up (regularly):**

- `/docker/compose/**` (YAML + `.env`)
- `/docker/config/**` (critical)
- Select `/docker/data/**` (DBs/metadata you care about)

**Optional / large / re-creatable:**

- `/docker/logs/**` → rotate, don’t back up
- `/downloads/**` → never back up
- `/media/**` → usually no (or cold/offsite archival if priceless)

**Tools that work well on Synology:**

- **Hyper Backup** → versioned, scheduled jobs for `config` + `compose`
- **Btrfs Snapshots** → quick rollbacks before big updates
- **Rsync/Syncthing** → mirror to another box
- **Manual + Git** → commit compose files; `.env` stays private

**Tiny pre-update ritual (pays off):**

1. Snapshot `/docker/config` (or kick Hyper Backup)
2. `docker compose pull && docker compose up -d`
3. Verify
4. Prune old images

**Restore playbook:**

1. Install Docker/Container Manager
2. Restore `/docker/compose` + `/docker/config` (+ `/docker/data` if needed)
3. `cd /docker/compose/<stack> && docker compose up -d`
4. Verify services and paths

Result: a disaster becomes a 15–30 minute inconvenience.

### tmp vs Persistent Data (What you can afford to lose)

One of the biggest mistakes people make when running Docker on Synology is treating **all data the same.**  
But not all data deserves the same protection—and knowing what you *can* lose (and what you *must not*) will save you hours of backups, headaches, and storage space.

Let’s break it down into **two simple categories:**

---

#### ✅ 1. Persistent Data (Do NOT lose this)

This is data your apps **must keep** to function correctly.  
If this data disappears, you’re rebuilding configs, re-adding libraries, or losing history.

**Examples of persistent data:**

##### 🧠 App Configuration

- Sonarr/Radarr settings
- Indexers, quality profiles
- API keys, credentials
- Overseerr users & permissions
- qBittorrent preferences
- Plex server settings

**Mapped in compose as:**

```
/config
```

**Host path:**

```
/volume1/docker/config/<app>
```

---

##### 🗄 Databases & Metadata

- SQLite / Postgres databases
- Plex metadata & watch history
- Tautulli statistics
- Prowlarr indexer cache
- Arr history & import logs
- Nginx Proxy Manager SSL certificates

**Mapped in compose as `/data` (or image-specific folder):**

```
/volume1/docker/data/<app>
```

**Rule:**  
If it took time to build… protect it.

---

#### ✅ 2. Temporary or Re-creatable Data (You CAN lose this)

This data is **safe to delete** because apps can recreate it automatically—or it’s meant to be thrown away.

**Examples of tmp / non-critical data:**

##### 🚚 Download Temp / Incomplete Files

- qBittorrent `.!qB` files
- SABnzbd `_UNPACK_` folders
- Intermediate extraction folders
- “Processing” directories

**These change constantly and don’t need backup.**

---

##### 🧪 Transcoding / Cache Files

- Plex transcode temp
- Jellyfin cache
- Thumbnail caching
- Artwork downloads

Store in:

```
/tmp
/tmp/transcode
/volume1/@tmp
SSD scratch volume
```

**Tip:** SSD or RAM-backed folders will massively speed this up.

---

##### 📄 Logs (unless you actually analyze them)

- App logs
- Access logs
- Debug files

Keep them for troubleshooting, then rotate or delete.

**Never back up logs—just limit or prune them.**

---

##### 🌐 Image Layers & Build Cache

- Local copies of Docker images
- Build cache for containers
- Old versions of images after updates

Safe to remove with:

```bash
docker image prune -f
docker system prune -f
```

---

#### ✅ 3. Large Content Data (Depends on your setup)

##### 📺 Media Libraries (Movies, TV, Music)

Two perspectives:

- **Personal or rare content?** → back it up!
- **Easily re-downloadable?** → skip backup, just protect the structure

**Good news:** Media lives **outside `/docker`**, in:

```
/volume1/media/
```

So you can decide backup strategy separately.

---

#### ✅ 4. Summary: Backup Priorities

| Priority | Type | Example | Backup? |
| --- | --- | --- | --- |
| ⭐⭐⭐ Critical | Config | Sonarr settings | YES (daily) |
| ⭐⭐ Important | Databases / Metadata | Plex DB | YES (weekly or snapshot) |
| ⭐ Optional | Logs | radarr.log | NO (rotate) |
| ⭐ Optional | Downloads | temp files | NO |
| ⭐ Optional | Media | movies | OPTIONAL (cold backup if valuable) |
| ⭐ Optional | Image cache | layers | NO (re-pull) |

---

#### ✅ 5. Best Practice: Map folders based on importance

**Config folders:** Stable, small → frequent backup  
**Data folders:** Moderate size → snapshot / weekly backup  
**Media folders:** Huge → backup only if irreplaceable  
**tmp/cache:** Skip backup; clean often

---

#### ✅ Bottom Line:

**Know what’s precious vs disposable.**  
Mount your volumes accordingly.  
Back up only what matters.

This single mindset shift makes your Docker setup:  
✅ Faster  
✅ Leaner  
✅ Easier to maintain  
✅ Nearly bulletproof

### Where to Put Config Files

Config files are **the brain of every container.**  
They store your settings, credentials, paths, plugins, users, preferences—everything that makes an app *your* app.

If you lose your config, you’re basically starting from scratch.

**So the #1 rule of Docker on Synology is this:**

> **Always map `/config` to a safe, organized, backed-up location on your NAS.**

Let’s do it the right way.

---

#### ✅ The Golden Path: `/volume1/docker/config/<app>`

This keeps every app’s configuration in a **predictable, centralized folder.**

Example:

```
/volume1/docker/config/
    ├── sonarr/
    ├── radarr/
    ├── qbittorrent/
    ├── plex/
    ├── overseerr/
    └── npm/
```

**Why this structure is perfect:**  
✅ Human-readable (you know what belongs to what)  
✅ Easy to back up (just back up `/docker/config`)  
✅ Easy to migrate (copy the folder to new NAS/server)  
✅ Easy to edit (you can view or tweak config files directly)  
✅ Prevents DSM from hiding files in system folders  
✅ Keeps configs OUT of container layers (so updates don’t erase them)

---

#### ✅ How to map configs in docker-compose

Every good container image documents where it stores config—often `/config`, `/appdata`, or `/etc/app`.

**LinuxServer.io standard (most popular):** `/config`

Example:

```yaml
services:
  sonarr:
    image: lscr.io/linuxserver/sonarr:latest
    volumes:
      - ${DOCKER_ROOT}/config/sonarr:/config
```

Now Sonarr will store its config in:

```
/volume1/docker/config/sonarr/
```

Same pattern for all \*arr apps, qBittorrent, etc.

---

#### ✅ Other images may use different config paths

Check the image documentation!

Examples:

| App | In-container path | Host path |
| --- | --- | --- |
| MariaDB | /var/lib/mysql | /docker/data/mariadb |
| Nginx Proxy Manager | /data | /docker/config/npm |
| Plex | /config | /docker/config/plex |
| Uptime Kuma | /app/data | /docker/config/uptime-kuma |
| Vaultwarden | /data | /docker/data/vaultwarden |

**Bottom line:** Whatever the image expects—**map it to `/docker/config/<app>` or `/docker/data/<app>` on the NAS.**

---

#### ✅ Why NOT leave configs inside the container?

Bad idea. Here’s why:

❌ Container updates will wipe them  
❌ DSM cleanup or Docker prune can delete them  
❌ You can’t see or edit the files directly  
❌ Migrating to another server becomes painful  
❌ You can’t back up what you can’t find

When configs live *inside* the container filesystem, you’re relying on luck.

---

#### ✅ Big Tip: Create config folders *before* launching

To avoid Docker creating them as `root`, do this:

**SSH or File Station:**

```bash
mkdir -p /volume1/docker/config/sonarr
```

**Then set correct ownership:**

```bash
sudo chown -R PUID:PGID /volume1/docker/config/sonarr
```

(Replace `PUID:PGID` with your actual values.)

Now when the container starts, it sees **a writable folder owned by your user.**

✅ No permission errors  
✅ No root-owned headaches

---

#### ✅ How often should you back up configs?

Configs are small but priceless.  
You should back them up **more often than anything else.**

**Best practice:**

- Daily snapshot or Hyper Backup of `/volume1/docker/config`
- Optional: sync to cloud or another NAS

Lose configs? Spend hours rebuilding.  
Back them up? Restore in minutes.

---

#### ✅ Bottom Line

**Configs = app brains. Don’t lose them.**

✔ Put them in `/volume1/docker/config/<app>`  
✔ Mount them to `/config` (or whatever the image expects)  
✔ Pre-create the folders  
✔ Set correct ownership (PUID/PGID)  
✔ Back up this folder regularly  
✔ Never store config inside the container

Do this, and your containers become:  
✅ Easy to update  
✅ Easy to rebuild  
✅ Easy to migrate  
✅ Nearly impossible to break permanently

### Where to Store Media/Data

Config files are the brain—but **media and data are the content** your apps actually work with. Storing them in the right place is crucial for performance, organization, backups, and overall sanity.

Let’s make this simple and bulletproof.

---

#### ✅ Rule #1: Media and downloads do NOT belong in `/docker`

Your `/docker` folder is for:

- Configs
- App data (DBs, metadata, small persistent files)
- Logs (optional)

**Do NOT put large media or downloads here.**

Why?

- It bloats your backups
- Slows down snapshots
- Pollutes your clean structure
- Makes migrations slower
- Can break performance if stored on slower volumes (or worse: SSD cache)

---

#### ✅ Use dedicated shared folders for media & downloads

**Example best practice structure:**

```
/volume1/media/
    ├── movies/
    ├── tv/
    ├── music/
    └── books/

/volume1/downloads/
    ├── torrents/
    ├── usenet/
    ├── complete/
    └── incomplete/
```

These are **DSM Shared Folders**, not subfolders inside `/docker`.

**Why this is smart:**  
✅ Clean separation of content vs config  
✅ Easy to expose to Plex, Jellyfin, DLNA, etc.  
✅ Can locate on different volumes or RAID levels  
✅ Easy to share with other devices via SMB/NFS  
✅ Keeps your `/docker` folder tidy and backup-friendly  
✅ Gives you total control over performance (HDD vs SSD vs RAID)

---

#### ✅ Map these folders into your containers

In docker-compose:

```
volumes:
  - ${MEDIA_ROOT}/movies:/movies
  - ${MEDIA_ROOT}/tv:/tv
  - ${DL_ROOT}:/downloads
```

**Make sure paths are consistent across all containers.**

If Sonarr thinks downloads are at `/downloads`, then qBittorrent must map it the same way.

✅ Good:

- qBittorrent: `/downloads`
- Sonarr: `/downloads`
- Radarr: `/downloads`

❌ Bad (will break import):

- qBittorrent: `/data/complete`
- Sonarr: `/downloads`

**Consistency is everything.**

---

#### ✅ Read-only vs Read-write mounts

To improve safety and prevent accidents:

- **Media into apps (Plex, Jellyfin):**  
  `/media/movies:/movies:ro`  
  (Media server should NOT modify your files!)
- \**Media into arr apps:*  
  Usually RO (they import via move/copy from downloads)
- \**Downloads into arr apps:*  
  RW (they need to delete/move after import)

**Example:**

```
volumes:
  - ${MEDIA_ROOT}/tv:/tv:ro
  - ${DL_ROOT}:/downloads
```

---

#### ✅ Place media on the right storage

**Typical setup:**

| Folder | Storage | Why |
| --- | --- | --- |
| `/docker/config` | SSD or cached HDD | Fast I/O, small files |
| `/docker/data` | SSD or good HDD | Databases, metadata |
| `/downloads` | HDD or dedicated fast SSD | Heavy writes |
| `/media` | HDD array (RAID) | Large, sequential reads |

**Bonus:** If your NAS supports NVMe caching, avoid caching `/downloads`—it will thrash your SSD. Cache `/config` and `/docker/data` instead.

---

#### ✅ Performance Tip: Separate incomplete vs complete downloads

Many download clients support this:

- Incomplete → SSD for fast unpack
- Complete → HDD array for permanent storage

Example qBittorrent:

```
Temp:   /volume1/downloads/incomplete
Final:  /volume1/downloads/complete
```

Map both into the container if needed.

---

#### ✅ Backup strategy for media/data

| Type | Backup? | Why |
| --- | --- | --- |
| Config | ✅ YES (small, critical) |   |
| Download temp | ❌ NO (temporary) |   |
| Download complete | ❌ Usually NO (re-downloadable) |   |
| Media (movies, shows) | 🤔 Optional (depends on value) |   |

If your media is rare, personal, or painstakingly organized, consider:

- Cold backup (external drive)
- Rclone to cloud storage
- Offline mirror to another NAS/PC

If media can be re-downloaded, skip backup and just protect structure.

---

#### ✅ Bottom Line

**Media/Data best practices:**

✔ Store media in `/volume1/media`, not `/docker`  
✔ Store downloads in `/volume1/downloads`  
✔ Use clear folder structure (movies, tv, complete, incomplete)  
✔ Map consistently across containers  
✔ Use read-only mounts where possible  
✔ Keep temp files separate from final files  
✔ Backup configs, not temp/download data  
✔ Optionally backup media if valuable

---

By separating config from content and mapping volumes intentionally, your system becomes:  
✅ Faster  
✅ Cleaner  
✅ Easier to manage  
✅ Easier to recover  
✅ Much harder to break

### Where to Store Logs

Logs are like the black box of your containers—they tell you what happened, when it happened, and why it broke at 2 AM. But if you don’t manage them properly, they will:

- Eat disk space
- Slow down containers
- Make backups huge
- Fill your Docker system partition
- Cause “low disk space” warnings on your NAS

Let’s store (and tame) logs the right way.

---

#### ✅ Option 1: Let Docker handle logs (default)

By default, Docker stores container logs in:

```
/var/lib/docker/containers/<container-id>/<container-id>-json.log
```

**Pros:**

- No manual setup required
- Easy to view with `docker logs`

**Cons:**

- Grows forever unless you limit it
- Lives inside Docker’s system area (not visible in File Station)
- Harder to back up or export
- Can fill space silently

> **Solution:** Add log rotation per container (HIGHLY recommended)

```yaml
logging:
  driver: "json-file"
  options:
    max-size: "10m"
    max-file: "3"
```

This keeps logs to ~30MB max per container. Do this on every container. Future you will thank you.

---

#### ✅ Option 2: Bind logs to a NAS folder you control

Some container images let you specify a log directory via volume:

```
volumes:
  - /volume1/docker/logs/sonarr:/config/logs
```

Or:

```
volumes:
  - /volume1/docker/logs/npm:/var/log/nginx
```

**Create a dedicated log directory:**

```
/volume1/docker/logs/
    ├── sonarr/
    ├── radarr/
    ├── qbittorrent/
    └── npm/
```

**Benefits:**  
✅ Easy to view/delete in File Station  
✅ Can apply your own rotation (logrotate or manual)  
✅ Keeps logs off system partition  
✅ (Optional) Back up only if needed

---

#### ✅ Option 3: Let the app handle logs

Many apps have built-in log rotation:

- Sonarr/Radarr/Readarr → rotate daily, keep 30 days
- Nginx Proxy Manager → configurable retention
- Plex → logs are rotated automatically

**Check each app’s settings before overcomplicating.**

---

#### ✅ Option 4: Use a central log manager (advanced)

Great if you have LOTS of services or want visibility:

Options:

- Loki + Promtail
- ELK (Elastic + Logstash + Kibana)
- Graylog
- Dozzle (simple real-time log viewer)
- Portainer logs panel

✅ Helpful in complex homelabs  
❌ Overkill for 90% of users

**Tip:** Start simple (Option 1 + rotation). Add central logs later *only if needed.*

---

#### ✅ Should you back up logs?

**Usually NO.**

Logs are:

- For troubleshooting
- For analytics/metrics
- Temporarily useful

If they’re older than a week or two, you’ll almost never need them again.

**Better strategy:**  
Rotate → compress → delete.

---

#### ✅ Pro Tips

##### ✅ 1. Avoid logging to STDOUT at debug level forever

Many images default to INFO. If you enable DEBUG and forget, container logs will explode.

##### ✅ 2. Keep logs separate from config

Config is precious. Logs are not. Don’t mix them in the same folder.

Bad:

```
/docker/config/sonarr/logs/
```

Good:

```
/docker/logs/sonarr/
```

##### ✅ 3. Read-only mounts can protect log folders

For apps that shouldn’t write logs (e.g., Plex reading media), mount as `:ro`.

##### ✅ 4. Use `docker system df` to audit space

```bash
docker system df
```

This shows how much space logs and layers are using.

---

#### ✅ The Clean Logging Strategy

✔ Use Docker’s log driver with rotation  
✔ Or map logs to `/docker/logs/<app>`  
✔ Don’t back up logs  
✔ Rotate or delete regularly  
✔ Avoid debug spam  
✔ Keep config and logs separate  
✔ If you ever need central logging—add it later

---

Once logs are under control, your NAS stays fast, clean, and maintainable.

### Making Everything Backup-Friendly

You can have the cleanest Docker setup in the world—but if you can’t **back it up and restore it easily**, you don’t own your system… your system owns *you*.

Let’s design things so you can:  
✅ Recover from disaster in minutes  
✅ Migrate to a new NAS or server with zero pain  
✅ Sleep peacefully knowing your stack is safe

This is where folder structure and volume mapping **pay off**.

---

#### ✅ 1. Know What You Actually Need to Back Up

Not everything needs to be saved. Focus on the critical stuff:

##### ✅ MUST BACK UP (the “brains”)

**Configs (highest priority!)**

```
/volume1/docker/config/**   ✅ YES
```

This holds all settings, DBs, API keys, users… everything that makes your apps *your apps.*

**docker-compose.yml & .env**

```
/volume1/docker/compose/**  ✅ YES
```

This defines how your apps run. No compose = no reproducibility.

**Optional: /volume1/docker/data/**  
(back up only the data that matters—DBs, metadata, libraries)

---

##### ✅ NICE TO BACK UP (case-by-case)

**Media metadata / Plex metadata**  
Can be huge. Decide if it’s worth it.  
Some people back up just the DB (`com.plexapp.plugins.library.db`) instead of the whole folder.

---

##### ✅ DO NOT BACK UP

❌ /downloads (temporary content)  
❌ /docker/logs (rotate or delete)  
❌ Docker images (just pull again)  
❌ Container layers (recreated on deploy)  
❌ Cache or transcode folders (junk)

---

#### ✅ 2. Keep your stack portable (write once, run anywhere)

Your entire environment is portable as long as you have:  
✅ compose + env files  
✅ config folders  
✅ data folders (for stateful apps)

**Example migration flow:**

1. Install Docker on new machine
2. Copy `/docker/config` and `/docker/compose` to new box
3. Adjust paths if needed in `.env`
4. `docker compose up -d`
5. Done. Everything just works.

This works from:

- Synology NAS → new Synology
- Synology → Unraid
- Synology → Proxmox VM
- Synology → Cloud server
- Synology → Raspberry Pi (if architectures match)

---

#### ✅ 3. Backups should be EASY and AUTOMATED

##### ✅ Best Tools (Synology-native)

- **Hyper Backup** → versioned backups to local, remote, or cloud
- **Snapshot Replication (Btrfs only)** → instant rollback points
- **Shared Folder Sync** → copy to another Synology

##### ✅ Third-party options

- **rsync / rclone** → local or cloud
- **Syncthing** → livesync configs between NAS and mini PC
- **Manual + Git** → commit compose files to GitHub or private repo

---

#### ✅ 4. Best Backup Strategy (Simple + Powerful)

**Daily:**

- Snapshot or backup `/docker/config/**`

**Weekly:**

- Snapshot or backup `/docker/data/**` (if critical)
- Optional: backup media if needed

**Live / as-you-update:**

- Commit changes to `docker-compose.yml` and `.env`

**After big changes:**

- Manual snapshot or Hyper Backup job before `docker compose pull`

---

#### ✅ 5. Test your restore! (Most people skip this… and regret it)

A backup you’ve never tested is a **hope**, not a **plan.**

At least once:

1. Spin up a VM, spare NAS, or test folder.
2. Restore `/docker/config` and `/docker/compose`.
3. Run `docker compose up -d`.
4. Confirm apps start with correct settings.

**If it works:**  
✅ You are bulletproof.

**If it fails:**  
😱 Better to find out now than after a drive dies.

---

#### ✅ 6. Disaster Recovery in 5 Steps

Worst case: NAS failure, full wipe, ransomware, whatever.

You rebuild in minutes:

1. Reinstall DSM + Docker
2. Restore `/docker/compose` and `/docker/config`
3. Adjust `.env` if volume paths changed
4. `cd /docker/compose/<stack>`
5. `docker compose up -d`

Your whole stack comes back to life—**same containers, same settings, same data.**

---

#### ✅ 7. Bonus: Git for instant history + rollback

Initialize Git in your compose folder:

```bash
cd /volume1/docker/compose
git init
git add .
git commit -m "Initial stack"
```

Now every change is tracked:

- Switch versions of an image? Commit.
- Add a service? Commit.
- Break something? Roll back.

Even better: host on GitHub/GitLab (private).  
Now your entire Docker infrastructure lives in version control.

> `.env` should stay local or encrypted—don’t upload secrets unless secured.

---

#### ✅ 8. The Big Payoff: Zero Fear Deployments

Once everything is mapped, backed up, and under version control…

You stop fearing:

- Updates
- Rebuilds
- Migrations
- Container failures
- Hardware upgrades

Because rebuilding your entire environment is **as easy as:**

```
git clone <repo>
docker compose up -d
```

That’s DevOps-level power… on your home server.

---

#### ✅ Making Everything Backup-Friendly

✔ Store config in `/docker/config/<app>`  
✔ Store compose files in `/docker/compose/<stack>`  
✔ Use `.env` to make paths portable  
✔ Back up config + compose regularly  
✔ DON’T back up temp, logs, downloads, or images  
✔ Use snapshots or Hyper Backup  
✔ Use Git for history  
✔ TEST your restore process!

When you build like this, your Docker setup becomes nearly **indestructible.**

## Performance Tips for Docker on Synology

### When to Use SSD Cache (and When NOT to)

SSD cache on Synology can make your Docker containers feel lightning fast—or it can silently destroy performance and lifespan if used incorrectly. The trick is knowing **what SHOULD be cached** vs **what MUST NOT be cached**.

Let’s break it down the smart way.

---

#### ✅ SSD Cache Basics (Quick Refresher)

Synology SSD cache works at the **block level**, not the file level. It automatically stores frequently accessed blocks from HDDs onto SSDs to speed up reads (and optionally writes, if write-back cache is enabled).

Sounds great… but if you cache the **wrong data**, you end up caching garbage or burning out your SSD.

---

#### ✅ Perfect Use Cases (Cache THESE for big speed gains)

These workloads are **read-heavy, small-file, frequently accessed**—exactly what SSD cache loves:

##### ✅ App Config & Databases

- `/docker/config/**`
- `/docker/data/**` (DBs, metadata, state)
- SQLite/SQLite3 databases from \*arr apps
- Plex/Emby Jellyfin metadata libraries
- Overseerr / Tautulli databases
- Nginx Proxy Manager config & SSL certs

✅ Massive speed boost  
✅ Constant reads  
✅ Critical to app responsiveness

---

#### ✅ Plex / Jellyfin / Emby Metadata

- Posters
- Background images
- Metadata scanning
- Index files

These are loaded often and repeatedly → **perfect cache candidates**.

---

#### ✅ docker pull / image layers (indirect benefit)

Frequent container rebuilds? SSD cache speeds up layer retrieval.

---

#### ❌ BAD Use Cases (Do NOT cache these!)

These will trash your SSD or make caching pointless.

##### ❌ /volume1/downloads (torrents, usenet)

- Continuous writes
- Large temporary files
- Constant changes

➡ Thrashes the cache  
➡ Shortens SSD lifespan  
➡ Low cache hit rate (bad ROI)

**Keep downloads on HDDs without cache.**

---

#### ❌ Media libraries (movies, TV, large files)

Movies are read sequentially, usually once at a time. HDDs handle this well.

SSD cache adds almost **zero benefit** and wastes cache space.

**Exceptions:**

- Live TV DVR
- Heavy skipping/scrolling
- Tons of random seeking

Even then, consider direct SSD storage instead of cache.

---

#### ❌ Transcode temp folders

High write, low reuse, pure garbage I/O.

Better options:

- Map transcoding to RAM `/tmp`
- Use a dedicated SSD folder (not cached)
- Use NVMe volume if available

---

#### ❌ Constant churn data

- Log files without rotation
- Temporary build folders
- /tmp inside containers

These files change too often to benefit.

---

#### ⚠️ Write-Back Cache: Dangerous if misunderstood

Write-back cache speeds up writes by caching them in SSD before flushing to HDD.

**If you lose power before the flush… GOODBYE DATA.**

Only use write-back if:  
✅ You have a UPS  
✅ You understand the risk  
✅ You can tolerate brief data loss

Most home users should stick with:  
✅ **Read-only cache = safest, biggest wins**

---

#### ✅ Where to physically place each type of data

| Data Type | Location | Cache? |
| --- | --- | --- |
| `/docker/config` | HDD or SSD | ✅ YES (SSD or cached HDD) |
| `/docker/data` | HDD or SSD | ✅ YES |
| Database files | SSD or cached HDD | ✅ YES |
| Plex metadata | SSD or cached HDD | ✅ YES |
| `/downloads` | HDD (no cache) | ❌ NO |
| Media libraries | HDD (no cache) | ❌ NO |
| Transcode temp | RAM or SSD | ❌ NO (cache off) |
| App logs | HDD (small) | ❌ NO (or rotate) |

---

#### ✅ Want insane speed? Go beyond cache.

Instead of depending on SSD cache, consider:

- Storing config and metadata directly on SSD (no caching needed)
- Using NVMe volume for databases / Plex metadata
- Using RAM cache for transcoding
- Keeping downloads+media on HDD array

**SSD cache is great, but a well-placed SSD volume is even better.**

---

#### ✅ Cache Smart, Not Blind

**USE SSD Cache for:**  
✅ Configs  
✅ Databases  
✅ Plex metadata  
✅ Small hot files

**AVOID Cache for:**  
❌ Downloads  
❌ Media files  
❌ Temp/transcode  
❌ High-churn write data

**Result:**  
⚡ Faster apps  
🧠 Less wear on SSD  
🧹 Cleaner workloads  
💪 Maximum performance where it matters most

### Optimize Container Resources (CPU, Memory, Threads)

Docker gives containers **access to all your CPU and RAM by default**—which sounds convenient… until one misbehaving container hogs everything and your entire NAS slows to a crawl.

Let’s fix that. With a few smart limits and tuning strategies, you can keep containers fast, balanced, and under control—even on modest Synology hardware.

---

#### ✅ Step 1: Understand how Docker uses resources (important!)

By default:

- Containers share **all CPU cores**
- Containers can use **all available RAM + swap**
- Containers **do NOT limit themselves**

So if **Plex transcoding** or **qBittorrent unpacking** goes wild… your other apps (or even DSM UI) might lag or freeze.

---

#### ✅ Step 2: Control CPU usage

You can limit how much CPU a container can use.

In docker-compose:

```yaml
deploy:
  resources:
    limits:
      cpus: "2.0"
```

This container can use **up to 2 cores**, no more.

Or reserve minimum CPU:

```yaml
deploy:
  resources:
    reservations:
      cpus: "0.5"
```

> Note: `deploy:` is not enforced in non-swarm mode, but many UIs (like Portainer) use these values, and some versions of Docker do respect them. For hard enforcement, you can also use `cpuset` or `cpus` under `deploy` or use runtime flags.

**Alternative (hard cap using cpus):**

```
cpus: "2.0"
```

**Use case examples:**

- Limit **Plex** to 2 CPUs
- Limit **qBittorrent/SABnzbd** to 1–2 CPUs
- Leave **Sonarr/Radarr** unrestricted (they’re lightweight)

---

#### ✅ Step 3: Control memory usage

Prevent memory hogs from crashing your NAS.

```yaml
deploy:
  resources:
    limits:
      memory: 4g
```

Now the container can never exceed 4GB RAM.

Add a reservation (optional):

```yaml
deploy:
  resources:
    reservations:
      memory: 512m
```

**Recommendations:**

- **Plex/Emby/Jellyfin:** 2–4GB (depending on metadata size)
- \**Nginx Proxy Manager / Tautulli / arr apps:* 512MB–1GB
- **Downloaders:** 512MB–1GB (to prevent unzip crashes)
- **Databases:** give headroom but don’t let them consume everything

---

#### ✅ Step 4: Optimize threads inside each container

##### ⚡ Plex / Jellyfin

Limit **transcoding threads** in settings:

- Go to Transcoder settings → set max simultaneous jobs
- Enable hardware transcoding (QuickSync/NVIDIA) for HUGE performance boost

##### ⚡ SABnzbd / NZBGet

Limit:

- Max downloads at once
- Post-processing threads
- Enable write buffering carefully (but not onto SSD cache)

##### ⚡ qBittorrent

Limit:

- Max active downloads
- Max upload slots
- Disk cache size (don’t set crazy high)

##### ⚡ Sonarr / Radarr

Limit:

- RSS sync interval (default 15 min is fine)
- Max concurrent imports or renames (reduce spikes)

**Goal:** Smooth performance beats burst performance.

---

#### ✅ Step 5: Avoid DSM swap overload

Synology will start using swap if RAM is low—this **kills performance**.

**Monitor swap usage:**

```
top
```

or in DSM Resource Monitor.

If swap > 0 for long periods:

- Containers are using too much memory.
- You need to add RAM or tighten limits.

**Good rule:**

> If swap is always > 0, you’re overloading your NAS.

---

#### ✅ Step 6: Schedule heavy tasks during off-hours

Examples:

- Plex metadata refresh
- Library scanning
- Arr importing
- Backup jobs
- Docker image pulls

Run them at night or early morning when CPU is free.

---

#### ✅ Step 7: Use hwaccel (hardware acceleration)

If Plex/Emby/Jellyfin supports Intel Quick Sync / NVIDIA GPU, configure it!

Massive benefits:  
✅ 10x faster transcoding  
✅ 10x less CPU load  
✅ No stuttering under load

In compose:

```
devices:
  - /dev/dri:/dev/dri
```

And enable hardware transcoding in the app settings.

---

#### ✅ Step 8: Monitor & Tune Continuously

Tools you can use:

- **Portainer** → shows CPU/RAM per container
- **DSM Resource Monitor** → system-wide view
- **Tautulli** → Plex usage stats
- **Uptime Kuma** → detect slow or failing services

Look for:

- One container consistently over 70% CPU? → limit or optimize
- RAM creeping up over time? → possible memory leak, restart container
- Constant high disk I/O? → move temp or cache to SSD

---

#### ✅ Resource Optimization Playbook

**Limit what needs limits:**  
✔ CPU limits for heavy apps (Plex, qBittorrent, SAB)  
✔ Memory limits for leaky or memory-hungry apps  
✔ Thread limits inside app settings  
✔ Use hardware transcoding where possible

**Monitor performance:**  
✔ Keep an eye on swap  
✔ Use Portainer / DSM monitors  
✔ Spread out heavy jobs

**Design smart:**  
✔ Keep metadata/config on SSD  
✔ Keep downloads on HDD  
✔ Avoid SSD cache for write-heavy tasks  
✔ Restrict runaway containers

**Result:**  
✅ No slowdowns  
✅ No random crashes  
✅ Smoother media playback  
✅ Happier NAS (and happier you)

### Use User-Defined Docker Networks (Avoid Brace Yourself Networking Chaos)

If you’ve ever run a bunch of containers on the default Docker network and suddenly things stopped talking to each other… congratulations, you’ve experienced **Networking Chaos.**

Here’s the truth:

**Using Docker’s default bridge network is fine for 1–2 containers.  
For real stacks, it becomes a mess.**

The solution?  
**User-defined Docker networks.**

They give you clean isolation, predictable communication, better security, and fewer “why can’t Sonarr talk to qBittorrent?” headaches.

Let’s make networking painless and future-proof.

---

#### ✅ The Problem with the Default Bridge Network

When you don’t define a custom network, Docker drops every container onto `bridge`.

**Why that’s bad:**

- All containers share the same network (possible conflicts)
- Name resolution can be unreliable
- Harder to debug
- Harder to secure
- Containers from one stack can “accidentally” talk to others
- Network rules apply globally (messy)

Bottom line: default network becomes the junk drawer of Docker.

---

#### ✅ The Solution: Create a Dedicated Network per Stack

In docker-compose:

```yaml
networks:
  media_net:
    driver: bridge
```

Then assign services:

```yaml
services:
  sonarr:
    networks:
      - media_net

  radarr:
    networks:
      - media_net

  qbittorrent:
    networks:
      - media_net
```

Now these containers:  
✅ Are isolated from other stacks  
✅ Can talk to each other by **service name**  
✅ Will never conflict with apps in other networks  
✅ Are easier to firewall, secure, and troubleshoot

---

#### ✅ Containers Can Talk by Name (No More IP Guessing)

Inside `media_net`, this works:

```
http://sonarr:8989
http://radarr:7878
http://qbittorrent:8080
```

No IPs. No hostnames. Just **container names.**

This becomes huge when you’re configuring:

- Sonarr → qBittorrent
- Radarr → SABnzbd
- Overseerr → Plex
- Proxy → Services

**Stop using `http://192.168.1.50:8989`  
Start using `http://sonarr:8989`**

It’s cleaner, faster, and never breaks when IPs change.

---

#### ✅ Keep the Host Port for External Access Only

Ports in compose:

```
ports:
  - "8989:8989"
```

- Left side (`8989`) = host port (what your browser hits)
- Right side (`8989`) = container port

**But inside the Docker network, don’t use host ports!**  
Use the container port and service name instead.

**Example:**  
Sonarr talking to qBittorrent should use:

```
http://qbittorrent:8080
```

NOT

```
http://NAS_IP:8080
```

Using host IP bypasses Docker’s internal network and causes weird issues.

---

#### ✅ Multiple Stacks? Use multiple networks.

Example:

```
media-stack → media_net
infra-stack → infra_net
tools-stack → tools_net
```

Each stack has its own bubble.

- Media services see each other, but not admin tools.
- Portainer admin UI can access all if you connect it to all networks.
- Traefik/NGINX Proxy Manager can join multiple networks to reverse-proxy everything.

---

#### ✅ Bonus: Custom Subnets (optional)

If you want full control:

```yaml
networks:
  media_net:
    driver: bridge
    ipam:
      config:
        - subnet: 172.28.0.0/16
```

Now you control container IP ranges = easier firewalling, routing, etc.

---

#### ✅ Bonus: Network Aliases

Want to reference a service by multiple names?

```yaml
services:
  sonarr:
    networks:
      media_net:
        aliases:
          - arr-tv
          - tvindex
```

Now `http://arr-tv:8989` and `http://sonarr:8989` both work.

---

#### ✅ Debug Like a Pro

List networks:

```bash
docker network ls
```

Inspect details:

```bash
docker network inspect media_net
```

See which containers are in the network:

```bash
docker network inspect media_net | jq '.[0].Containers'
```

Connect or disconnect manually:

```bash
docker network connect media_net overseerr
docker network disconnect media_net qbittorrent
```

---

#### ✅ Clean Docker Networking

**Avoid this:**  
❌ Everything on default bridge  
❌ Using host IPs between containers  
❌ Random port chaos  
❌ All services visible to each other (unsafe)

**Do this:**  
✅ One custom network per stack  
✅ Containers talk by **service name**, not IP/port  
✅ Only expose ports to host when necessary  
✅ Cleaner configs, easier debugging, more security  
✅ Optional custom subnets and aliases for power users

---

When you organize your networks, your whole stack becomes:  
✅ Faster  
✅ Easier to scale  
✅ Easier to secure  
✅ Less fragile  
✅ Way more professional

### Avoid Excessive Logging (or Rotate Logs)

Uncapped logs are the slow leak that eventually sinks the ship. Containers happily write **forever** unless you tell them not to—chewing CPU, gobbling disk, and making troubleshooting harder (ironically).

Here’s how to keep logs useful but tiny.

---

#### ✅ Set Log Rotation in Compose (do this everywhere)

Add this block to **every** service:

```yaml
logging:
  driver: "json-file"
  options:
    max-size: "10m"
    max-file: "3"
```

**Why it matters**

- Caps each container’s log to ~30MB total
- Prevents `/var/lib/docker` from ballooning
- Makes `docker compose logs` responsive again

> Pro tip: Create a reusable YAML anchor and reference it across services to avoid repetition.

```yaml
x-logging: &default-logging
  driver: "json-file"
  options:
    max-size: "10m"
    max-file: "3"

services:
  sonarr:
    logging: *default-logging
  radarr:
    logging: *default-logging
```

---

#### ✅ Tame App Verbosity

Many apps default to **INFO**. If you ever enable **DEBUG**, set a reminder to turn it off.

Where to look:

- Sonarr/Radarr/Bazarr → Settings → General → Logging
- Nginx Proxy Manager → Access/Error log levels
- Plex/Jellyfin → Debug logging (disable unless diagnosing)

Rule of thumb: **INFO for life, DEBUG for an hour.**

---

#### ✅ Put Chatty Logs in Their Own Folder (Optional)

If the image supports file-based logs, bind them to a place you control:

```
volumes:
  - ${LOG_ROOT}/npm:/var/log/nginx
```

Why:

- Easy to view/delete in File Station
- Keeps noise out of container layers
- Lets you archive or ship logs if you actually need them

---

#### ✅ Quick Cleanups (when you forgot to rotate)

If logs already blew up:

**Show Docker storage usage**

```bash
docker system df
```

**Prune container logs (safe if you set rotation going forward)**

```
# Restart a container to truncate its active log file
docker compose restart <service>
```

**Deeper clean (images, stopped containers, networks, build cache)**

```bash
docker system prune -f
```

> Don’t nuke volumes unless you’re absolutely sure they’re not bind-mounts with real data.

---

#### ✅ Monitor for Runaways

- **Portainer → Containers → Logs size** (quick glance)
- **DSM Storage Analyzer** for large files
- **Uptime Kuma** to alert when services fail (instead of drowning in logs)

---

#### ✅ Bottom Line

- Add **json-file rotation** to every service
- Keep apps at **INFO**, use **DEBUG** only short-term
- Optionally bind logs to `/volume1/docker/logs`
- Prune old junk after successful updates
- Watch for surprise log explosions in proxies and downloaders

### Clean Up Old Images and Unused Containers

Docker is a hoarder by default.  
Every update, every rebuild, every experiment—Docker keeps the old containers and image layers **forever**, quietly consuming gigabytes of storage until your NAS starts throwing low disk space alerts.

Let’s clean up the mess safely and intelligently.

---

#### ✅ Why Docker Eats Space Over Time

Common culprits:

- Old image versions (after container updates)
- Stopped containers you forgot about
- Unused volumes
- Dangling layers (intermediate image pieces)
- Build cache (if you build your own images)
- Logs (if you don’t rotate!)

Just 5–10 containers over a few months can easily eat **tens of gigabytes** unless you clean up periodically.

---

#### ✅ Step 1: See What’s Actually Taking Space

Run this first:

```bash
docker system df
```

Example output:

```
TYPE                TOTAL     ACTIVE    SIZE      RECLAIMABLE
Images              15        5         10GB      5GB (50%)
Containers          10        5         1GB       500MB (50%)
Local Volumes       12        4         8GB       6GB (75%)
Build Cache                                 2GB
```

Now you know where the junk lives.

---

#### ✅ Step 2: Remove Stopped Containers

Stopped containers serve no purpose. Kill them all.

```bash
docker container prune -f
```

> Safe: only removes containers that are **not running**.

---

#### ✅ Step 3: Remove Unused Images (the biggest win)

After updating with:

```bash
docker compose pull && docker compose up -d
```

You can safely delete old image versions:

```bash
docker image prune -f
```

**Caution:** This only deletes **dangling images** (not used by any container).

Want to delete all images not used by any container (running or stopped)?

```bash
docker image prune -a -f
```

**This reclaims massive space**, but make sure you don’t plan to roll back to an older version—have backups or pinned versions first.

---

#### ✅ Step 4: Remove Unused Volumes (careful!)

Volumes hold persistent data. Some are bind-mounted (safe), others are standalone Docker volumes (internal to Docker).

List volumes:

```bash
docker volume ls
```

Remove only those not used by any container:

```bash
docker volume prune
```

✅ This is safe **if you used bind mounts** (`/volume1/docker/...`) for configs and data (as recommended).

❌ Do NOT prune volumes if you let Docker create volumes without mapping — you might delete app data!

---

#### ✅ Step 5: Remove Unused Networks

```bash
docker network prune -f
```

Only networks not used by containers are removed.

---

#### ✅ Step 6: Nuke All Junk at Once (ultimate cleanup)

```bash
docker system prune -f
```

This removes:

- Stopped containers
- Unused networks
- Dangling images
- Build cache

Add `-a` to also remove **all unused** images:

```bash
docker system prune -a -f
```

⚠️ Warning: Make sure all containers you care about are running before doing this.

---

#### ✅ Step 7: Automate Cleanup (if you’re confident)

Create a small script or cron job to clean unused Docker resources weekly or monthly—**only if your stack is stable and you regularly update containers.**

Example script:

```bash
docker image prune -a -f
docker container prune -f
docker network prune -f
docker volume prune -f
```

---

#### ✅ Pro Tips to Prevent Bloat

✔ Always **pin image versions** in compose (avoid `latest`)  
✔ Run `docker system df` monthly to monitor growth  
✔ Prune after each successful update, NOT before  
✔ Don’t leave “test” containers lying around  
✔ Enable log rotation (previous H3)  
✔ Keep configs and data in bind mounts (NOT anonymous volumes)

---

#### ✅ Docker Spring Cleaning

✅ `docker system df` → find the junk  
✅ `docker container prune` → remove stopped containers  
✅ `docker image prune -a` → remove massive old layers  
✅ `docker volume prune` → clear unused internal volumes  
✅ `docker network prune` → clean up orphan networks  
✅ Run cleanup **after updates**, not before  
✅ Bind mount configs/data so pruning is 100% safe

---

Clean Docker = fast Docker = happy NAS.

## Security Best Practices (Don’t Get Hacked)

### Never Expose Containers Directly to the Internet

If you take nothing else away from this entire section, remember this:

> **Opening a port on your router directly to a Docker container is the fastest way to get hacked.**

And I don’t mean *maybe*. I mean **guaranteed**—sooner or later.

Why? Because the internet is constantly being scanned by bots looking for:

- Plex / Jellyfin / Emby
- Sonarr / Radarr / qBittorrent / SABnzbd
- Nginx / Apache / PHPMyAdmin
- Older or misconfigured containers
- Known CVEs (vulnerabilities)
- Default credentials
- Open ports (80, 443, 32400, 8989, 22…)

You are not invisible. A brand new IP with a random forwarded port will get hit **within minutes.**

Let’s break down exactly why this is dangerous, and the safe alternatives you should use instead.

---

#### ❌ Why Direct Exposure Is a Disaster Waiting to Happen

When you forward `32400 → Plex`, or `8989 → Sonarr`, or `5055 → Overseerr`, you are:

- Putting an app directly on the public internet
- Skipping authentication layers
- Bypassing reverse proxies and firewalls
- Exposing internal APIs not meant for the web
- Trusting the app to be perfectly secure (it’s not)
- Making yourself vulnerable to:
  - Brute-force logins
  - CSRF attacks
  - Credential stuffing
  - Zero-day exploits
  - Ransomware bots
  - Crypto miners
  - Script kiddies with copy-paste GitHub exploits

These bots don’t care who you are. They just want a foothold.

---

#### ✅ “But Plex/Sonarr has a login, isn’t that enough?”

**Nope.**  
Most self-hosted apps were never designed to be **internet-facing services.**

They assume:

- You’re on a trusted LAN
- You’re behind a firewall
- You’re not being attacked at scale

A login page ≠ security.  
A reverse proxy or VPN ≠ optional.

---

## ✅ The Safer (and Smarter) Alternatives

Here are three safe ways to access your services remotely:

---

#### ✅ Option 1: Use a VPN (BEST for most users)

**Recommended VPNs:**

- **Tailscale** (insanely easy, free, secure, no port forwarding required)
- **WireGuard** (fast, lightweight, DSM native or Docker image)
- OpenVPN (older, slower but supported)

Benefits:  
✅ Encrypted private tunnel  
✅ Apps stay LAN-only (port 8989 never exposed)  
✅ Access everything anywhere as if you’re at home  
✅ Works on phones, laptops, tablets, etc.  
✅ Zero attack surface to the public internet

This is the gold standard.

---

#### ✅ Option 2: Use a Reverse Proxy (for public-facing apps)

If you **must** make an app publicly available (e.g., Overseerr for friends, Plex remote, dashboards), always hide it behind a **reverse proxy** like:

- DSM Reverse Proxy (built-in, easy)
- Nginx Proxy Manager (Docker UI, popular)
- Traefik (advanced, automation-friendly)
- Caddy (auto HTTPS, minimal config)

The reverse proxy adds:  
✅ HTTPS (Let’s Encrypt)  
✅ Authentication (OAuth, Basic Auth, SSO)  
✅ IP blocking & rate limiting  
✅ Hides real ports  
✅ Acts as a secure gateway

Instead of exposing `http://yourip:8989`,  
you expose:

```
https://overseerr.yourdomain.com
```

And the proxy securely forwards traffic to the container internally.

---

#### ✅ Option 3: Cloudflare Tunnel (Public access, zero open ports)

This is magic: you can expose ANY internal service to the public internet **without opening a single port on your router.**

- Outbound-only connection from your NAS → Cloudflare
- Cloudflare handles DNS, SSL, routing
- You can enable Zero Trust authentication (Google, GitHub, passwords, MFA, etc.)
- Works with dynamic IPs
- Great for CGNAT / ISP blocks

It’s like a reverse proxy, but even safer.

---

#### ✅ “What about Plex Remote Access?”

Plex can auto-setup port forwarding.  
**Disable that.**

Instead, use one of:  
✅ Plex Relay (slower but safer)  
✅ VPN + local access  
✅ Reverse proxy with SSL  
✅ Cloudflare Tunnel + Plex mapping

Plex has been exploited before. Don’t trust automatic UPnP or exposed ports.

---

#### ✅ The ONLY time port forwarding can be safe:

**When you forward a port to a reverse proxy (on port 443 HTTPS) with strict rules, authentication, and hardened config.**

Even then:

- Use strong SSL
- Block bad user agents/IPs
- Use DNS-based access (no raw IP)
- Monitor logs
- Apply fail2ban / WAF rules

In short… still dangerous if you’re not careful.

---

#### ✅ Test Yourself: Am I exposed?

Try this from outside your network:

- Visit `http://your-public-ip:8989`
- Visit `http://yourdomain.com:32400`

If you see any Docker app login screen directly → **you are exposed.**

Or run:

```
https://www.shodan.io/
```

Search your public IP. If Shodan finds something, **so will attackers.**

---

#### ✅ This One Rule Will Save You

❌ Do NOT port-forward apps directly to the internet.  
✅ Do use VPN, reverse proxy, or Cloudflare Tunnel.  
✅ Keep containers LAN-only.  
✅ Hide containers behind authentication and HTTPS.  
✅ Act like every IP is hostile—because it is.

Once you commit to “never expose containers directly,” you immediately eliminate **80% of security risks.**

Everything else in this section builds on this foundation.

### Use VPN or Reverse Proxy Instead of Port Forwarding

Port forwarding directly to containers is the **fastest way to get hacked.**  
So if we’re not opening ports straight to Sonarr, Radarr, qBittorrent, Overseerr, or Plex… how do we access them securely?

Answer: **Use a VPN or a Reverse Proxy.**

These are the two *proper* ways to expose services—each with different strengths depending on what you’re trying to do.

Let’s break down both options in a **practical, homelab-friendly way** so you know exactly which to use and when.

---

#### ✅ Option 1: Use a VPN (BEST for private access)

A VPN (Virtual Private Network) creates an **encrypted tunnel** from your device (phone, laptop, PC) to your home network. Once connected, it’s as if you’re sitting on your couch at home.

You can access **all your apps, without exposing a single port to the public internet.**

#### ✅ Best VPN choices for Synology users:

##### ⭐ Tailscale (Easiest, FREE, insanely good)

- No port forwarding 🎉
- Works through CGNAT
- Zero-config mesh networking
- Install on NAS & your devices
- Uses WireGuard under the hood
- MagicDNS = access containers by name (e.g. `sonarr.tailnet...`)

**The “just works” option.**

##### ⭐ WireGuard (Fast + native support)

- Built directly into DSM 7 (via package)
- Super fast, modern, stable
- Manual setup but reliable
- Lightweight, great for streaming/Plex

**Best for performance and control.**

##### ✅ OpenVPN

- Supported by DSM
- Slower than WireGuard
- Older, heavier—but works fine
- Still better than exposing ports!

---

#### ✅ Why VPN is usually the BEST solution:

✅ Zero attack surface  
✅ Native apps on every device  
✅ Full access to everything (Docker UI, DSM, shares, media apps)  
✅ No SSL headaches  
✅ No reverse proxy config  
✅ Works offline / LAN only  
✅ Perfect for personal/private homelab use

**If the app is only for you or family → Use a VPN.**

---

#### ✅ Option 2: Use a Reverse Proxy (best for sharing or public access)

Sometimes you *want* to securely serve a web app to the internet:

- Plex (for friends)
- Overseerr or Jellyseerr (media requests)
- Nginx Proxy Manager dashboard (with auth)
- Portainer (if secured)
- A self-hosted web app or dashboard

A reverse proxy sits in front of your apps and acts as a **secure gateway**, handling:

✅ Domain names  
✅ HTTPS (SSL/TLS)  
✅ Authentication (OAuth, SSO, Access lists)  
✅ IP filtering / rate limiting  
✅ Hiding internal ports  
✅ Traffic routing to the right container

Instead of:

```
http://yourip:5055
```

You get:

```
https://overseerr.yourdomain.com
```

Much cleaner. Much safer.

---

#### ✅ Reverse Proxy Options

##### ✅ DSM Built-in Reverse Proxy

Location:  
**Control Panel → Login Portal → Reverse Proxy**

Pros:

- GUI-based, simple
- Integrated with DSM certificates
- Good for basic routes (80/443 → internal apps)
- No container needed

Cons:

- Limited advanced features (auth, rewrites, headers)
- Harder to maintain as stack grows

**Great for: small setups, 1–3 apps**

---

##### ✅ Nginx Proxy Manager (Docker)

- Beautiful web UI
- Built-in Let’s Encrypt
- Access Lists (auth)
- Custom domains & SSL per host
- Easy to route multiple apps
- Supports real Nginx config under the hood

**Best balance of power + ease.**

---

##### ✅ Traefik (Advanced / Power Users)

- Declarative (rules in labels, auto config)
- Perfect for docker-compose integration
- Can auto-detect containers
- Wildcard SSL, Let’s Encrypt DNS challenge
- Middleware (auth, rate limiting, headers)
- Ideal for large, dynamic stacks

**If you love automation, Traefik is king.**

---

##### ✅ Caddy (Developer favorite)

- Auto HTTPS by default
- Minimal config
- High performance
- Great if you prefer simple config files over UI

---

#### ✅ Option 3: Cloudflare Tunnel (public access, zero open ports)

This is the **safest way** to share services over the internet without opening any inbound ports.

- Runs a small connector in Docker or DSM
- Creates an outbound-only tunnel to Cloudflare
- You map subdomains → internal services
- Cloudflare handles routing + SSL
- Optional Zero Trust (OAuth, MFA, Access rules)

Perfect for:  
✅ Public apps without exposing your home IP  
✅ ISP port blocking / CGNAT  
✅ Free SSL (Wildcard too!)  
✅ Friend access to Overseerr/Plex interfaces  
✅ Secure dashboards

---

#### ✅ Which Should You Choose?

| Goal | Best Option |
| --- | --- |
| Personal remote access | ✅ VPN (Tailscale/WireGuard) |
| Private apps on LAN only | ✅ VPN or no exposure at all |
| Share apps with friends securely | ✅ Reverse Proxy + SSL + Auth |
| Public access without open ports | ✅ Cloudflare Tunnel |
| Simplest setup | ✅ Tailscale |
| Most control | ✅ WireGuard + Reverse Proxy |
| Huge stack, automation | ✅ Traefik or Cloudflare Zero Trust |

---

#### ✅ VPN vs Reverse Proxy: Can I use both?

**YES.** In fact, most power users do.

Example setup:

- Everything LAN-only by default
- Personal access via **WireGuard/Tailscale**
- Public-facing apps (Overseerr, tiny dashboard) behind **Nginx Proxy Manager or Cloudflare Tunnel**
- Sensitive apps (Portainer, qBittorrent, Sonarr) VPN-only

**That’s professional-level security.**

---

#### ✅ Stop Port Forwarding. Start Doing It Right.

❌ Don’t forward ports directly to containers  
✅ Use VPN for private access  
✅ Use Reverse Proxy + SSL for public access  
✅ Use Cloudflare Tunnel for zero port exposure  
✅ Layer security (SSL + auth + firewall)  
✅ Keep LAN-only apps truly LAN-only

This single shift in mindset upgrades your security from **“I hope I don’t get hacked”** to **“I’m running a fortress.”**

### Enable DSM Firewall Rules

Even if you use VPNs or reverse proxies, your NAS is still a **networked server** sitting on your LAN—and possibly reachable from the outside depending on your router and ISP. That means **DSM itself must be hardened.**

The DSM firewall is your **first line of defense** at the NAS level. It lets you explicitly control which IPs and networks can access which services, and blocks everything else.

Let’s set it up the right way.

---

#### ✅ Step 1: Turn on the DSM Firewall

Go to:  
**Control Panel → Security → Firewall → Enable Firewall**

If the firewall is OFF, your NAS is currently accepting **all connections from anywhere**. Even on local networks, that’s risky—malware on a single device could target your NAS.

---

#### ✅ Step 2: Create a “LAN Allow” Rule (top priority)

Click **Create → Allow**

- **Source IP**: Select “Subnet”
  - Example: `192.168.1.0/24` (your home LAN)
- **Ports**: All (or specific DSM ports like 5000/5001)
- **Action**: Allow

Move this rule to the **top**.

This ensures **you and your home devices don’t get locked out.**

---

#### ✅ Step 3: Block Everything Else (default deny)

After the “Allow LAN” rule, create another:

- **Source IP**: All
- **Ports**: All
- **Action**: Deny

This rule catches *everything that’s not from your LAN*.

If someone tries to access DSM or any open service from outside → **blocked instantly.**

👏 Congratulations, you just eliminated nearly all remote attack attempts.

---

#### ✅ Step 4: Add Exceptions ONLY if Absolutely Necessary

Need to expose DSM login (not ideal)?  
Create a more specific rule:

Allow → from **specific IP only**  
(e.g., your office static IP or a VPN endpoint)

Example:

```
Allow 203.0.113.50 → 5001 (HTTPS only)
Deny all others
```

**Never allow “All IPs” to DSM ports.**

---

#### ✅ Step 5: Apply firewall rules to Docker containers (indirectly)

Even though containers run in their own networks, published ports still go through DSM’s network stack. Therefore:

- If you publish a container port (`ports:` in docker-compose), the DSM firewall **can** block or allow it.
- Keep that “Deny All” rule in place to block outside traffic.
- Your apps will still work inside the LAN or via VPN/reverse proxy.

---

#### ✅ Step 6: Enable Logging (optional but helpful)

In the firewall settings, enable **Log denied traffic**.

Why?

- See if something is trying to brute force your NAS.
- Catch misconfigurations.
- Spot unexpected access attempts.

DSM logs can be found under **Log Center → Connection**.

---

#### ✅ Step 7: Bonus Hardening Tips

✅ Disable unused services in DSM:  
**Control Panel → Services → Turn off what you don’t need.**

✅ Disable UPnP on your **router AND DSM**  
UPnP allows apps (like Plex or Surveillance Station) to auto-open ports without your knowledge.

✅ Force HTTPS on DSM  
**Control Panel → Network → DSM Settings → Automatically redirect HTTP to HTTPS**

✅ Use strong passwords / 2FA for DSM accounts  
**Control Panel → User → Advanced → Enforce 2-factor authentication**

✅ Disable the default “admin” user  
Create your own admin account and disable “admin” entirely.

---

#### ✅ DSM Firewall = Mandatory

✅ Enable DSM firewall  
✅ Allow your LAN subnet  
✅ Block everything else  
✅ Only allow specific external IPs (rarely)  
✅ Disable unused services & UPnP  
✅ Require HTTPS + strong auth  
✅ Monitor logs for blocked attempts

With the firewall properly configured, even if someone discovers your public IP or sniffed domain, **they hit a wall before they ever see a port.**

### Manage Secrets Properly (.env vs DSM Secrets Manager)

Most Docker beginners (and even many “pros”) make the same dangerous mistake:

**They hardcode passwords, API keys, and tokens directly into docker-compose.yml.**

This is fine… until:

- You share your compose file
- You push it to GitHub (even privately)
- You forget where critical secrets are stored
- You accidentally leak credentials in screenshots or logs

Let’s fix that. Managing secrets correctly is easy—if you follow the right pattern.

---

#### ✅ The Wrong Way (Never Do This)

```
environment:
  - DB_USER=admin
  - DB_PASSWORD=SuperSecret123
  - API_KEY=abcdef123456
```

Why this is dangerous:

- Exposed in plain text
- Visible in `docker inspect`
- Shows up in Portainer UI
- Easy to commit to Git by accident
- Impossible to rotate cleanly

---

#### ✅ The Right Way: Use .env Files (Baseline Best Practice)

Instead of hardcoding secrets in compose, store them in a `.env` file:

**.env**

```
DB_USER=admin
DB_PASSWORD=SuperSecret123
API_KEY=abcdef123456
```

**docker-compose.yml**

```
environment:
  - DB_USER=${DB_USER}
  - DB_PASSWORD=${DB_PASSWORD}
  - API_KEY=${API_KEY}
```

Benefits:  
✅ Keeps secrets out of compose  
✅ `.env` is not shared publicly  
✅ Easy to update in one place  
✅ Compose automatically loads it  
✅ Cleaner, safer files

**IMPORTANT:**  
Add `.env` to `.gitignore` so it never ends up in version control.

```
# .gitignore
.env
```

---

#### ✅ Upgrade Option: DSM Secrets Manager (More Secure)

DSM 7 introduced **Secrets Manager**, which stores secrets outside of env files and only reveals them to authorized services.

Great for:

- Highly sensitive data
- Multi-user environments
- Avoiding plaintext files on disk

**Process:**

1. Go to **Control Panel → Security → Secrets**
2. Create a new secret (password, token, etc.)
3. Retrieve the secret in Docker using secret mounting (Docker supports `RUN_SECRETS`, but implementation depends on the image)

**Example (Compose v3 secrets):**

```yaml
secrets:
  db_password:
    file: ./secrets/db_password.txt

services:
  db:
    image: postgres
    environment:
      - POSTGRES_PASSWORD_FILE=/run/secrets/db_password
    secrets:
      - db_password
```

Now the container reads the password from a mounted secret file (not an env var).

✅ Not visible with `docker inspect`  
✅ Not stored in shell history  
✅ Not exposed in logs

---

#### ✅ When to Use Which?

| Method | Use Case |
| --- | --- |
| `.env` file | Most home setups. Easy, clean, good enough. |
| DSM Secrets Manager | Sensitive production-like setups, shared environments, higher security. |
| Docker secrets | When using Swarm or advanced Compose v3 features. |

---

#### ✅ Bonus: Restrict access to `.env`

Lock down file permissions:

```bash
chmod 600 .env
chown <youruser>:<yourgroup> .env
```

Only you (or Docker running as your user) can read it.

---

#### ✅ Avoid Putting Secrets in These Places:

❌ docker-compose.yml  
❌ Public repo  
❌ Portainer stacks with inline env vars  
❌ Screenshots or pastebins  
❌ Docker command history  
❌ DSM Task Scheduler scripts (unless secured)

---

#### ✅ Extra Hardening (for the paranoid or professional)

- Use **password managers** (Bitwarden, 1Password, KeePass) to store master copies of secrets.
- Use **unique passwords** per service—never reuse.
- Rotate API keys periodically.
- Disable unused keys/tokens.
- Use **OAuth or SSO** where supported (Overseerr, Nginx Proxy Manager, etc.).
- Avoid copying secrets via clipboard or plaintext chats.

---

#### ✅Secrets Hygiene Cheat Sheet

**Do:**  
✅ Store secrets in `.env` (secure permissions)  
✅ Reference via `${VAR}` in compose  
✅ Add `.env` to `.gitignore`  
✅ Use DSM Secrets Manager for sensitive apps  
✅ Rotate credentials periodically

**Don’t:**  
❌ Hardcode secrets in compose  
❌ Commit secrets to Git  
❌ Copy/paste secrets in logs or chats  
❌ Expose secrets in container environment unnecessarily

Proper secrets management = no accidental leaks + safer automation + easier scaling.

### Avoid Running Containers as Root

Running a container as **root** might seem harmless—after all, it’s “just inside the container,” right?  
Wrong. This is one of the *most dangerous mistakes* people make with Docker on Synology.

Why? Because **root inside a container = root on the host** if the container ever escapes its sandbox (and containers *do* get compromised).

Let’s break this down and show you the **safe, correct way** to run containers.

---

##### ❌ Why Running as Root Is Risky

When a container runs as root:

- It can modify any mounted folder (including your media / config / system)
- Malware inside the container can infect the host
- A compromised app can delete or encrypt your NAS files (hello ransomware)
- It can install packages inside the container
- It can create or delete network interfaces
- It can escalate privileges or escape the container sandbox entirely

Even worse:  
Some images silently run as root by default without telling you.

---

#### ✅ The Correct Way: Run Containers as *Your* User (PUID/PGID)

This is exactly why PUID/PGID exists.

Most high-quality Docker images (especially from **LinuxServer.io**) support environment variables:

```
environment:
  - PUID=1026
  - PGID=100
```

This tells the container:

> “Run as this Synology user, not root.”

**Result:**  
✅ Container only has access to files your user can access  
✅ Files created by container are owned by you (easy to manage in DSM)  
✅ If compromised, attacker is limited to user permissions  
✅ No more permission hell

---

#### ✅ Alternative Method: Use `user:` in compose

If the image doesn’t support PUID/PGID, you can enforce user at runtime:

```
user: "1026:100"
```

Same effect as PUID/PGID—forces container to run as your DSM user.

---

#### ✅ How to Tell If a Container Is Running as Root

SSH into your NAS and run:

```bash
docker exec -it <container> id
```

**If you see:**

```
uid=0(root) gid=0(root)
```

🚨 This container is running as root. Fix it.

**If you see:**

```
uid=1026(youruser) gid=100(users)
```

✅ Safe.

---

#### ✅ But Some Containers NEED Root, Right?

Yes. A few system-level containers must run as root:

- **Portainer Agent**
- **Traefik (if binding to privileged ports like 80/443 without authbind)**
- **Some VPN containers (OpenVPN/WireGuard)**
- **Docker socket access containers**

Even then:  
✅ Use `read_only: true` when possible  
✅ Use capabilities, not full root:

```
cap_add:
  - NET_ADMIN
```

✅ Drop all others:

```
cap_drop:
  - ALL
```

Only give the capabilities the container actually needs.

---

#### ✅ Prevent Containers from Gaining Privileges

**Never use:**

```
privileged: true
```

This is **root + superpowers + no sandbox.**  
You’ll see tutorials recommending this. Ignore them. They are lazy or dangerous.

---

#### ✅ Use Read-Only Filesystems When Possible

```
read_only: true
```

Now the container cannot write to its own filesystem.  
Combine with bind mounts for data folders.

---

#### ✅ Reduce Risk Even More with User Namespaces (Advanced)

User namespaces remap root inside the container to a **non-root** user on the host.

Example:

- Root in container → UID 100000+ on host

Extra layer of sandboxing. Requires enabling in Docker daemon settings (not DSM-friendly out of the box, but possible).

---

#### ✅ Bonus: Scan Images for Vulnerabilities

Use these tools:

- `docker scan <image>` (built-in in some versions)
- Trivy (`aquasecurity/trivy`)
- Snyk

Keep your base images updated—old images = old root exploits.

---

#### ✅ Don’t Let Containers Be God

**Never:**  
❌ Run containers as root (unless absolutely necessary)  
❌ Use `privileged: true` unless you truly understand the risk  
❌ Bind-mount the entire host filesystem

**Do:**  
✅ Use `PUID` and `PGID` or `user:`  
✅ Limit file system access with bind mounts  
✅ Use `read_only: true` when possible  
✅ Use `cap_add` ONLY for needed permissions  
✅ Regularly update images to patch vulnerabilities  
✅ Test with `docker exec -it <container> id`

### Keep DSM and Docker Updated

Keeping your NAS and Docker engine up to date isn’t just “good hygiene”—it’s one of the **most critical security practices** you can follow. Most successful attacks on self-hosted systems don’t come from flashy zero-days… they come from people running **old, unpatched software with known vulnerabilities.**

Let’s break down exactly **what needs to be updated**, **how often**, and **how to do it safely (without breaking your setup).**

---

#### ✅ 1. Update DSM (Synology Operating System)

DSM is the foundation. If it’s compromised, everything on your NAS is at risk—including Docker containers.

**Why DSM updates matter:**

- Security patches for system services
- Kernel and filesystem protection improvements
- Fixes for vulnerabilities in DSM web portal, SSH, SMB, AFP, NFS, etc.

**Best practices:**

- Enable **Automatic Security Updates**
- Apply **Minor DSM Updates** manually after checking release notes
- Treat **Major DSM Upgrades (e.g., DSM 6 → DSM 7)** with caution:
  - Check Docker compatibility
  - Snapshot `/docker/` folder
  - Read community feedback before proceeding

✅ Tip: Always back up or snapshot before any DSM upgrade.

---

#### ✅ 2. Update the Docker Engine (Container Manager Package)

Docker itself can be vulnerable too. And yes, Synology’s “Container Manager” (formerly Docker) must be updated like any other package.

**Update via:**  
`Package Center → Installed → Container Manager → Update`

**Why it matters:**

- Fixes container runtime exploits
- Improves network isolation and sandboxing
- Ensures compatibility with newer images
- Patches privilege escalation bugs

⚠️ If Docker is too outdated, some images simply won’t run.

---

#### ✅ 3. Keep Container Images Updated (the RIGHT way)

This is where most people fail:  
They install a container once…and never update it again.

Even if you update DSM and Docker, outdated containers can still be vulnerable.

**Safe Update Workflow:**

```bash
docker compose pull
docker compose up -d
```

This pulls the latest **tagged** image and recreates the container using your existing config and volumes.

✅ Zero data loss  
✅ Zero reconfiguration  
✅ Clean and automated

After validating everything works, clean old image layers:

```bash
docker image prune -f
```

---

#### ✅ 4. Stop Using `latest` Tag Blindly

`latest` = whatever the maintainer pushed 10 minutes ago.

Sometimes great.  
Sometimes full of breaking changes.

Best practice:  
Pin versions intentionally:

```
image: lscr.io/linuxserver/sonarr:4.0.3
```

Or use rolling versions:

```
image: lscr.io/linuxserver/sonarr:4.0
```

✅ Predictable behavior  
✅ Easier rollback  
✅ Safer updates

---

#### ✅ 5. Use Watchtower… Carefully

Watchtower can auto-update containers, but **auto-updating without control is dangerous.**

Better option:

- Run Watchtower in **monitor-only mode**
- Get notifications when updates are available
- Update **manually** after checking changelogs

OR use tools like:

- **Portainer** → shows outdated containers
- **LinuxServer.io Update Feed** → reliable weekly updates

---

#### ✅ 6. Backup Before Updating (Simple but vital)

Before pulling new images or updating DSM:  
✅ Snapshot or Hyper Backup `/docker/config`  
✅ Backup `docker-compose.yml` and `.env`  
✅ Optionally snapshot `/docker/data` for DB-based apps

If something breaks?  
You can **roll back instantly.**

---

#### ✅ 7. Test Before Deploying to “Production”

If you’re running a large homelab or critical services:

- Spin up a test stack or VM
- Deploy updates there first
- Check logs and functionality
- Then update main system

Professional homelabbers treat their setup like production. Why? Because it is.

---

#### ✅ 8. Also Update Supporting Services

Don’t forget:

- Reverse proxies (Traefik / NPM)
- VPN containers
- Portainer / Watchtower
- Base images (Alpine, Debian, Ubuntu)
- DNS / SSL services
- Scheduled tasks or scripts

Old support services can be just as dangerous as old apps.

---

#### ✅ 9. Enable Notifications (So You Don’t Forget)

In DSM:  
**Control Panel → Notification**  
Enable alerts for:  
✅ Security updates  
✅ Package updates  
✅ System events

In Docker/containers:  
✅ Enable update notifications in Portainer  
✅ Watchtower monitor mode  
✅ Join update news feeds (e.g., LinuxServer.io RSS)

---

#### ✅ Updating = Security + Stability

**Do this regularly:**  
✅ Keep DSM updated (especially security patches)  
✅ Update Docker engine (Container Manager)  
✅ Pull new container images with `docker compose pull`  
✅ Pin version tags for predictability  
✅ Snapshot or back up before major changes  
✅ Test critical updates in staging or VM  
✅ Prune old images when safe  
✅ Enable notifications so nothing is forgotten

**Never:**  
❌ Let your NAS run years without updates  
❌ Rely on `latest` with blind auto-updates  
❌ Update DSM without backups or research  
❌ Assume “if it ain’t broke, don’t touch it” — stale = vulnerable

## How to Back Up Docker Correctly on Synology

### What You Actually Need to Back Up

Most people back up the wrong things—or worse, they don’t back up the right things. To protect your Docker setup properly, you need to understand one simple rule:

> **You don’t back up containers.  
> You back up the *data behind* the containers.**

Docker containers are disposable. The real value lives in your **configs, databases, compose files, and persistent volumes.** Let’s break down exactly what you MUST save (and what you can ignore).

---

#### ✅ 1. Config Files (HIGHEST PRIORITY – non-negotiable)

This is the brain of every app.

**Location (if you followed best practices):**

```
/volume1/docker/config/<app>/
```

Contains:

- App settings
- API keys & credentials
- Indexers & downloads setup
- User accounts & permissions
- Library paths
- Custom scripts
- Certificates
- Metadata (for many apps)

**If you lose this folder, you are rebuilding the app from scratch.**

✅ BACK THIS UP DAILY  
✅ This is your most critical data

---

#### ✅ 2. docker-compose.yml and .env files

These files define **how** your stack runs.

```
/volume1/docker/compose/<stack>/
```

`docker-compose.yml` holds:

- Container definitions
- Ports
- Volumes
- Networks
- Environment variables

`.env` holds:

- Paths
- PUID/PGID
- API keys
- Version tags (if pinned)

**Without these, you can’t recreate your stack predictably.**

✅ MUST be backed up  
✅ Ideally stored in Git (with `.env` ignored or encrypted)

---

#### ✅ 3. Application Data / Databases (depends on the app)

Some apps store user-specific data outside of `/config`.

Examples:

- Plex metadata database (watch history, posters, user prefs)
- Overseerr / Tautulli databases
- Calibre library data
- Custom app data in `/volume1/docker/data/<app>/`
- MariaDB/Postgres/MySQL databases
- Elasticsearch or Redis data folders

**If losing this data sets you back significantly, back it up.**

✅ Back up weekly or before major updates  
✅ High-value → snapshot or backup  
❓ Some metadata can be rebuilt, but may take time

---

#### ✅ 4. Media Libraries (Optional, but strategic)

```
/volume1/media/
```

Movies, TV shows, music, books, photos, etc.

You have 3 options:

- ✅ If content is rare/hand-curated → BACK IT UP
- 😐 If content is replaceable/automated → MAYBE BACK IT UP
- ❌ If content is temporary or downloaded → SKIP

**Strategy:**

- Back up *structure* and *metadata* if possible
- Use remote/offsite backup for important personal media
- Don’t waste backup space on 50TB of easily re-downloadable movies

---

#### ✅ 5. User-generated content (depends on services)

If you self-host things like:

- Nextcloud / Syncthing
- Photo libraries
- Personal documents
- Custom uploads

These are *critical* to protect.

Location depends on your volume layout. Back them up like any other important data.

---

#### ❌ Things You Do NOT Need to Back Up

Save yourself time and storage:

🚫 Docker containers (can be recreated)  
🚫 Docker images (just pull again)  
🚫 /downloads (usenet/torrents temp data)  
🚫 Logs (rotate or delete)  
🚫 Cache/transcode/temp folders  
🚫 Old containers / stopped containers  
🚫 default Docker volumes (if you bind-mount correctly!)

---

#### 🎯 The Backup Priority Pyramid

**🔺 TOP PRIORITY (MUST backup)**  
✅ `/docker/config/` (all apps)  
✅ `docker-compose.yml` + `.env`

**⭐ IMPORTANT (backup regularly)**  
✅ `/docker/data/` (databases, metadata)  
✅ Critical user-generated content

**➖ OPTIONAL (depends on value)**  
✅ `/media/` (if hard to replace)

**❌ DO NOT BACK UP**  
❌ /downloads  
❌ logs  
❌ containers  
❌ images  
❌ cache/temp files

---

#### ✅ The Rule of Thumb:

> **If it would take more than 5 minutes to recreate manually… back it up.**

Your future self will thank you.

### Tools You Can Use (Hyper Backup, Rsync, Syncthing, Manual)

You know *what* to back up—now let’s talk about **how** to actually do it on Synology the right way.

There’s no single “best” backup tool. The right one depends on how critical your data is, how often you change it, and where you want to store backups (local, NAS-to-NAS, external drive, cloud, etc.).

Here are the **four most effective ways** to back up Docker data on Synology—ranked from most user-friendly to most flexible.

---

#### ✅ 1. Hyper Backup (Best All-Around Option)

**This is the #1 recommended backup method for most users.**

✅ Built into DSM  
✅ Versioned, compressed backups  
✅ Supports encryption  
✅ Works with local drives, remote NAS, rsync server, or cloud (Google Drive, Backblaze B2, S3, etc.)  
✅ Easy to schedule and monitor  
✅ Great for `/docker/config` and `/docker/compose`

**Typical setup:**  
Hyper Backup → Create task → Folders  
Select:

```
/volume1/docker/config
/volume1/docker/compose
(optional) /volume1/docker/data
```

Set schedule (daily is ideal) → Done.

**Bonus:** Hyper Backup Explorer lets you browse, restore individual files, or roll back entire folders.

✅ Easiest, safest, “set it and forget it” option.

---

#### ✅ 2. Btrfs Snapshots + (Optional) Snapshot Replication

If your volume is Btrfs (most new Synology models are), you get an insanely powerful feature: **instant snapshots.**

- Snapshots take **seconds**
- Use almost **no extra space** (copy-on-write)
- Great before risky updates
- You can roll back instantly

**How to use:**  
Storage Manager → Volume → Snapshot  
Or schedule recurring snapshots (e.g. every 12 hours)

**Best for:**

- Fast “oh crap, something broke” recovery
- Rollbacks after bad container updates
- Protecting config and database folders

**Snapshot Replication:** replicate to another NAS for off-device redundancy.

✅ Fastest restore method  
✅ Bare-metal rollback capability

❗ Snapshots are stored on the same volume, so they **don’t protect against drive failure.** Pair with another backup method.

---

#### ✅ 3. Rsync / Syncthing / Rclone (Flexible Sync Solutions)

These tools **sync live data** between devices or to the cloud.

##### ✅ Rsync

- Built into DSM (Shared Folder Sync)
- Great for NAS-to-NAS backups
- Unidirectional (source → destination)
- Can preserve permissions and ownership
- Ideal for offsite mirror of `/docker/config` and `/docker/compose`

##### ✅ Syncthing

- Bi-directional sync (Dropbox-style)
- Great for syncing config/compose files across devices
- Can sync to a mini PC or secondary NAS
- Automatically keeps everything up to date
- Versioning options included

##### ✅ Rclone

- Perfect for cloud backups (Backblaze, Google Drive, S3, etc.)
- CLI tool, highly scriptable
- Supports encryption

✅ Best for advanced users or multi-device homelabs  
✅ Great complement to Hyper Backup or snapshots

---

#### ✅ 4. Manual + Git (For Infrastructure-as-Code Power Users)

Some of your most important Docker data (compose files, env files, scripts) can—and SHOULD—be version-controlled.

##### ✅ Use Git to track:

- `docker-compose.yml`
- `.env` *(do NOT commit this to public repos)*
- Stack-specific config templates
- Reverse proxy rules
- Custom scripts
- Notes / change logs

**Workflow:**

```
git init
git add docker-compose.yml
git commit -m "Initial stack"
```

**Why Git is awesome:**  
✅ Full history of changes  
✅ Easy rollback to previous working version  
✅ Share or migrate your stack instantly  
✅ Encourages clean, well-documented structure  
✅ You can host it privately (Gitea, GitHub, GitLab, Bitbucket)

**Be careful:**  
Add `.env` and secrets files to `.gitignore`:

```
.env
*/config/*
secrets/
```

---

#### ✅ Bonus: External USB Drive Backups (Simple but effective)

Plug in a USB drive → Hyper Backup or rsync to it.  
Store it offsite or swap drives periodically.

✅ Cheapest disaster recovery solution  
❌ Manual drive rotation unless automated

---

#### ✅ Which Tool Should You Use? (Cheat Sheet)

| Goal | Best Tool |
| --- | --- |
| Set it and forget it | ✅ Hyper Backup |
| Instant rollback | ✅ Btrfs Snapshots |
| Clone to another NAS | ✅ Snapshot Replication or Rsync |
| Cloud backup | ✅ Hyper Backup or Rclone |
| Multi-device sync | ✅ Syncthing |
| Track changes to compose files | ✅ Git |
| Full disaster recovery | ✅ Hyper Backup + Snapshots |
| Air-gapped backup | ✅ USB + Hyper Backup |
| Bare-metal restore | ✅ Snapshot or Hyper Backup |

---

#### ✅ Pro Move: Use TWO Layers

Most pros combine tools:

✅ DAILY: Btrfs snapshot of `/docker/config`  
✅ WEEKLY: Hyper Backup offsite  
✅ CONTINUOUS: Git for compose + env changes

This gives you:

- Rollback safety
- Offsite protection
- Version control
- Disaster recovery

---

#### ✅ Bottom Line

**At minimum:**  
✅ Hyper Backup OR Rsync your `/docker/config` and `/docker/compose`

**Better:**  
✅ Add Btrfs snapshots for instant rollback

**Best:**  
✅ Snapshots (fast) + Hyper Backup (safe) + Git (versioned)

### How to Restore a Docker Stack from Backup

A Docker stack is only as safe as your ability to **rebuild it from scratch**. The good news?  
If you set things up the *right* way using docker-compose, restoring is incredibly easy.

Here’s the golden rule:

> **If you can rebuild your stack with one command (`docker-compose up -d`), your setup is bulletproof.**

Let’s walk through the exact steps to restore a stack from backup.

---

#### ✅ Step 1: Restore Your Folder Structure

Make sure your backup includes the following directories:

```
/docker/
   ├── compose/       ← docker-compose.yml files
   ├── config/        ← app configs (e.g., Sonarr, Radarr settings)
   ├── data/          ← media, databases, downloaded files
   ├── .env           ← environment variables (passwords, ports, paths)
```

Simply copy these back to the NAS in the same locations.

---

#### ✅ Step 2: Reinstall Container Manager or Docker Engine

If you’ve reset your NAS or moved to a new one:

1. Open Package Center
2. Install **Container Manager** (formerly “Docker”)
3. Confirm it’s running

This gives you the Docker Engine needed for compose.

---

#### ✅ Step 3: (Optional) Reinstall docker-compose

Synology doesn’t always bundle docker-compose by default. If it’s missing, run this over SSH:

```bash
sudo curl -L https://github.com/docker/compose/releases/download/v2.24.1/docker-compose-`uname -s`-`uname -m` -o /usr/local/bin/docker-compose
sudo chmod +x /usr/local/bin/docker-compose
```

Test it:

```bash
docker-compose --version
```

---

#### ✅ Step 4: Navigate to Your Stack Folder

Use SSH to go to the directory where your `docker-compose.yml` is stored. Example:

```bash
cd /volume1/docker/compose/media-stack
```

---

#### ✅ Step 5: Pull Images (optional but recommended)

This ensures you have the latest versions of each image:

```bash
docker-compose pull
```

---

#### ✅ Step 6: Rebuild the Stack (Main Event!)

```bash
docker-compose up -d
```

That’s it. Docker will:

- Recreate the containers
- Reattach them to your volumes
- Apply your environment variables
- Use your previous config files
- Start everything in the correct order

---

#### ✅ Step 7: Confirm Everything Is Running

Use any of the following:

```bash
docker ps
```

or in the Synology GUI:

- Open **Container Manager**
- Check status, logs, networks, volumes

---

#### ✅ Step 8: Test Key Services

Check each container in your browser:

- Plex → http://NAS-IP:32400/web
- Sonarr → http://NAS-IP:8989
- Radarr → http://NAS-IP:7878
- Overseerr → http://NAS-IP:5055
- Etc.

If configs were backed up correctly, everything should be exactly as before.

---

#### ✅ BONUS: Restore From Another NAS or Different Device

Moving stacks to a new Synology? Or into a homelab server? No problem.

As long as:

- Paths match (or you update them in compose)
- User IDs (PUID/PGID) match or are updated
- Docker is installed

You can migrate your entire stack with **copy/paste + one command**.

---

#### ✅ This Is Why docker-compose Matters

If you had set everything up manually in the Synology GUI:

- You’d have to recreate every container… by hand.
- Re-enter every variable… by hand.
- Re-add every port… by hand.
- Reattach every folder… by hand.

**That’s hours of work—per container.**

With docker-compose?  
You’re done in minutes. Automated. Repeatable. Clean.

---

#### ✅ Pro Tip: Test Your Restore BEFORE You Need It

Most people never test their backup until disaster strikes. Don’t be most people.

Best practice:

- Spin up a spare machine (old PC or VM)
- Install Docker
- Copy your compose + env + config + data
- Run `docker-compose up -d`
- Verify everything works

If it does, you’ve achieved **bulletproof self-hosting**.

### ✅ Testing Your Restore Process (Most People Skip This!)

Most people **think** they have backups.  
Almost nobody knows if those backups actually work.

And when disaster hits—corruption, failed drive, botched update—they discover the horrible truth:

> **A backup you haven’t tested is not a backup.  
> It’s a false sense of security.**

Let’s fix that.

---

#### 🎯 Why Testing Matters

Here’s what often goes wrong when people try restoring for the first time:

- Config files missing or outdated
- docker-compose.yml no longer accurate
- Wrong PUID/PGID = permission denied errors
- Volumes don’t attach properly
- Services won’t start
- Apps load… but all settings are gone 😬

You don’t want to discover this when everything is already broken.

---

#### ✅ How to Properly Test Your Restore

##### **✅ Best Method: Restore on a Different Device**

Use any of the following:

- A second Synology NAS
- An old PC or laptop
- A cheap mini PC / NUC
- A Virtual Machine (Proxmox, ESXi, VirtualBox)

**Steps:**

1. Install Docker (and docker-compose if needed)
2. Copy your `docker/`, `compose/`, `.env`, and `config/` folders from backup
3. Run: `docker-compose up -d`
4. Visit each service in a browser
5. Confirm all settings, media libraries, and integrations work exactly as before

✅ This is a **full disaster simulation**  
✅ This proves you can recover from *anything*

---

##### **✅ Good Method: Test On the Same NAS (Isolated)**

If you don’t have another device, test locally in a safe way:

**Option A: Use different ports**

- Duplicate your stack
- Change ports (e.g., Sonarr 8989 → 8899)
- Run the duplicate stack
- Make sure it launches and behaves correctly

**Option B: Use a temporary data path**

- Copy your docker-compose.yml and .env to a test folder
- Point volumes to `/docker/test-data/`
- Spin up the stack
- Validate basic functionality

✅ Not perfect, but still catches most issues

---

##### **✅ Quick Check: Validate Your Compose File**

Run this command:

```bash
docker-compose config
```

This will:

- Merge docker-compose.yml + .env
- Validate syntax
- Show the final stack structure
- Catch errors before deployment

✅ Takes 5 seconds  
✅ Prevents painful debugging later

---

#### 🧪 Restore Test Checklist

Use this list during testing:

- ✅ Containers start without errors
- ✅ No port conflicts
- ✅ PUID/PGID permissions correct
- ✅ Apps load in browser
- ✅ All previous settings are still there
- ✅ Media libraries show correctly
- ✅ Automation tools (Sonarr/Radarr/etc.) still function
- ✅ Reverse proxy / domain routing still works
- ✅ No missing volumes
- ✅ No orphaned containers

If everything checks out…  
🎉 Your setup is **disaster-proof.**

---

#### 🔁 Pro Tip: Test Regularly

Your server evolves. New containers. New configs. New integrations.  
Your restore process needs to evolve too.

**Best practice:**  
✅ Run a restore test every 3–6 months  
✅ Or after major upgrades (DSM, Docker, Plex, media stack changes)

It only takes about 30–60 minutes.  
It can save **days of panic** and **years of data.**

---

#### ✅ The Goal: Zero-Fear Recovery

Once you’ve tested your backup and restore process, you gain confidence most people never have.

You’ll know:

- Your data is safe
- Your system is portable
- You can recover from any disaster
- Your homelab is built like a pro

**Most people skip this step.  
That’s why their setups break—  
and yours won’t.**

## Updating Containers Safely

### ⚠️ Why the `latest` Tag Is Dangerous

When pulling Docker images, many people do this:

```
image: linuxserver/sonarr:latest
```

It feels convenient.  
It feels future-proof.  
It feels like “always up-to-date.”

**In reality, it’s one of the riskiest things you can do.**

Here’s why:

---

#### ❌ Problem 1: `latest` is not a version

“latest” doesn’t mean:

- newest safe release
- stable release
- or even tested release

It just means: **the most recently pushed image.**  
That could be alpha, beta, or completely broken.

---

#### ❌ Problem 2: You get silent updates

You might restart a container or reboot your NAS and suddenly—boom—Sonarr/Radarr/Plex behaves differently.

Why?  
Because Docker re-pulled `latest` without you realizing.

---

#### ❌ Problem 3: You can’t roll back

Imagine Plex stops working after an update.  
With version tags:

```
image: linuxserver/plex:1.32.5
```

You can roll back by changing one line.

With `latest`?

You have **no idea** what version you had before.  
You can’t easily go back.  
You’re stuck.

---

#### ❌ Problem 4: Every container may update at a different time

If you use `latest` across multiple containers in a stack:

- Some update sooner
- Some later
- Some change dependencies
- Others don’t

➡️ Your system becomes a **Frankenstein stack** where components are out of sync.

---

#### ❌ Problem 5: Breaks automation and long-term stability

If you ever want to:

- Rebuild your stack
- Move to a new NAS
- Share your setup
- Reproduce an environment

…you can’t.  
Because `latest` = unpredictability.

---

#### ✅ The Fix: Always Use Versioned Tags

Good example:

```
image: lscr.io/linuxserver/sonarr:4.0.0.646
```

Better example:

```
image: lscr.io/linuxserver/sonarr:4.0.0
```

Even this is fine:

```
image: lscr.io/linuxserver/sonarr:4.0
```

As long as **you control the version**, you control your stack.

---

#### 🧠 Pro Tip: How to Find the Right Tag

Go to Docker Hub → Find the container → Tags  
Look for:  
✅ Version numbers  
✅ “Stable” or “LTS” tags  
✅ Avoid anything marked “dev” or “beta” unless you know why

---

#### ✅ Summary: Why You Should Never Use `latest`

**`latest` = random, fragile, unplanned updates**  
**Version tags = control, stability, easy rollback, reproducibility**

**Docker Rule #1:  
If you care about uptime, NEVER use `lates`**t

### Manual Update Method (docker-compose pull + up)

If you care about **stability, control, and stress-free rollbacks**, this is the **#1 safest and most professional** way to update Docker containers on Synology.

No guessing. No surprise breakages. No “Why did my stack suddenly die?”

This method is clean, predictable, and easy.

---

#### 🔥 Why This Method Is the Best

Using `docker-compose pull + up` gives you:

✅ Full control  
✅ Safe updates  
✅ Easy rollback  
✅ Repeatable deployments  
✅ Zero GUI clicking  
✅ DevOps-level reliability

This is exactly how **production servers** are managed.

---

#### ⚠️ Before You Update: DO NOT Use `latest` Tags

Make sure your `docker-compose.yml` uses **version tags**, NOT `latest`:

✅ **GOOD**

```
image: lscr.io/linuxserver/sonarr:4.0.0.646
```

❌ **BAD**

```
image: lscr.io/linuxserver/sonarr:latest
```

**Why?**  
`latest` = random surprise updates  
Version tags = control + easy rollback

---

#### ✅ Step-by-Step: The Safe Update Workflow

##### ✅ Step 1 (Optional, but clean): Stop your stack

```bash
docker-compose down
```

Stops containers **without touching data or volumes.**  
Keeps things tidy before rebuilding.

---

##### ✅ Step 2: Pull the new image(s)

```bash
docker-compose pull
```

Docker downloads the new container versions based on the tags you specified.

- No containers are restarted yet
- Nothing breaks yet
- You’re just preparing

---

##### ✅ Step 3: Recreate and start containers

```bash
docker-compose up -d
```

This:

- Rebuilds containers with new images
- Preserves data + configs
- Applies env variables
- Starts everything in detached mode (`-d`)

✅ Your apps come back online almost instantly.

---

##### ✅ Step 4: Verify everything works

Check container status:

```bash
docker ps
```

Then visit each service:

- ✅ Plex loads your library?
- ✅ Sonarr/Radarr settings intact?
- ✅ Overseerr still connects?
- ✅ Indexers & automations working?

If all good → ✅ update successful!

---

#### 🧠 Pro Tip: Update ONE Container at a Time

Instead of updating the entire stack, you can update just one service:

```bash
docker-compose pull sonarr
docker-compose up -d sonarr
```

**Benefits:**

- Isolate risk
- Easier debugging
- Faster rollback

This is how pros update critical services.

---

#### 🔁 Rollback in Seconds (The Magic of Version Tags)

Something broke? No panic.

1. Edit `docker-compose.yml`  
   → Change image version back (e.g. `4.0.0.646`)
2. Run:

```bash
docker-compose pull
docker-compose up -d
```

🎉 Boom. You’re back to the last stable release.

Try doing THAT when you used `latest`…

---

#### 📊 Why This Beats Every Other Update Method

| Update Method | Stability | Control | Rollback |
| --- | --- | --- | --- |
| **docker-compose (manual)** | ✅ Best | ✅ Full | ✅ Instant |
| Docker GUI “Update” | ⚠️ Medium | ❌ Low | ❌ None |
| Watchtower | ⚠️ Medium | ❌ Low | ❌ Hard |
| `latest` tag | ❌ Worst | ❌ None | ❌ Impossible |

---

#### ✅ When to Use Manual Updates

Use this method for:  
✅ Plex / Sonarr / Radarr / Overseerr / Databases  
✅ Production or mission-critical apps  
✅ After long periods between updates  
✅ Before major feature releases  
✅ Anytime uptime matters

---

#### 🎯 Bottom Line

**This one command is your best friend:**

```bash
docker-compose pull && docker-compose up -d
```

✔ Safe  
✔ Controlled  
✔ Rollback-ready  
✔ Professional

**This is how you update Docker the RIGHT way.**

### Using Watchtower (Pros and Cons)

Watchtower is a Docker container that **automatically updates your other containers** when new versions are available.

Sounds perfect… right?

**Automatic updates! No effort! Always up to date!**

Not so fast.

Watchtower can be incredibly useful—or it can nuke your stack overnight.  
Let’s break down exactly what it does and when (or IF) you should use it.

---

#### ✅ What Watchtower Actually Does

Every time it runs, Watchtower will:

1. Check if a newer image version exists
2. Pull the new image
3. Stop your existing container
4. Recreate it with the same settings
5. Start the updated container

**No manual work needed.**

---

#### 💚 Why People Love Watchtower (Pros)

✅ **Automatic updates** — zero manual commands  
✅ **Great for simple or low-risk containers**  
✅ **Easy to deploy** — it’s just another container  
✅ **Supports notifications** (email, Discord, Slack, etc.)  
✅ **Can target only certain containers** using labels  
✅ **Keeps your system from getting outdated**

For small, low-risk apps, Watchtower is AWESOME.

---

#### ⚠️ Why Watchtower Can Be Dangerous (Cons)

❌ **Updates without your approval**  
You might wake up to broken apps.

❌ **Bad timing**  
It might restart Plex in the middle of movie night.

❌ **Breaks dependencies**  
Example: Prowlarr updates before Sonarr → integration breaks.

❌ **Hard to roll back**  
You won’t know which version was working before.

❌ **Disaster with `latest` tags**  
Watchtower + `latest` = 💣

❌ **Your entire stack can become unstable overnight**

---

#### 🔍 Real Talk: Most Home Server Apps Break on Update

High-risk apps like:

- Plex / Jellyfin / Emby
- Sonarr / Radarr / Lidarr / Readarr
- Overseerr
- Prowlarr / Indexers
- Databases (MariaDB, Postgres, etc.)

…often require **manual migration steps, backups, or config changes.**

Auto-updating these is asking for trouble. 😬

---

#### 🧠 PRO TIP: Watchtower Doesn’t Have to Update Everything

You can **enable or disable Watchtower per container** using labels.

```yaml
services:
  sonarr:
    image: lscr.io/linuxserver/sonarr:4.0.0
    labels:
      com.centurylinklabs.watchtower.enable: "false"

  uptime-kuma:
    image: louislam/uptime-kuma:1.23.0
    labels:
      com.centurylinklabs.watchtower.enable: "true"
```

✅ Critical apps stay stable  
✅ Simple apps auto-update safely

Best-of-both-worlds approach!

---

#### ✅ When Watchtower Is a Good Idea

Use Watchtower on:

- ✅ Non-critical apps
- ✅ Internal tools (Uptime Kuma, Dozzle, Glances)
- ✅ Simple stateless containers
- ✅ Test/staging environments
- ✅ Services you don’t mind recreating

---

#### ❌ When You Should Avoid Watchtower

Never use Watchtower on:

- ❌ Plex / Jellyfin / Emby
- ❌ Sonarr / Radarr / Overseerr / Prowlarr
- ❌ Databases (MariaDB, Postgres, Redis)
- ❌ Anything with custom configs
- ❌ Anything exposed to the internet
- ❌ Mission-critical services

These apps can break:

- After schema changes
- When dependencies change
- When API versions shift
- When configurations move

They require **intentional, manual updates.**

---

#### 🤝 Best Practice: Hybrid Strategy (Highly Recommended)

✅ Let Watchtower auto-update **safe containers**  
✅ Disable Watchtower on **critical apps**  
✅ Still use **version tags** (never `latest`)  
✅ Schedule Watchtower for **off-hours**  
✅ Perform manual updates periodically on important containers

This approach gives you:  
✅ Convenience  
✅ Control  
✅ Stability  
✅ Peace of mind

---

#### 📊 Quick Summary: Should You Use Watchtower?

| Situation | Use Watchtower? |
| --- | --- |
| Simple tools | ✅ Yes |
| Monitoring / dashboards | ✅ Yes |
| Test / staging environment | ✅ Yes |
| Mission-critical apps | ❌ No |
| Plex / media automation | ❌ No |
| Databases | ❌ No |

---

#### 🎯 Bottom Line

**Watchtower is powerful — but dangerous if misused.**

✅ Use it selectively  
❌ Do NOT let it auto-update your entire stack  
✅ Pair it with version tags  
✅ Maintain manual control over important apps

**Smart Watchtower use = convenience + stability  
Dumb Watchtower use = chaos**

### 🔄 Rolling Back to Previous Versions (Your Safety Net When Things Break)

Even if you update carefully, **something will eventually go wrong**.

A new container version might:

- Break compatibility
- Corrupt a database
- Change APIs or file structure
- Introduce bugs (it happens more than you think)

When that day comes…  
**Your ability to instantly roll back is what separates a stable server from chaos.**

Let’s make sure you’re ready.

---

#### ✅ Rule #1: You CANNOT Roll Back If You Use `latest`

If your `docker-compose.yml` has:

❌ `image: linuxserver/sonarr:latest`  
❌ `image: plexinc/pms-docker:latest`

Then rolling back is nearly impossible—you don’t know what version you were running before.

**Solution:** Always use version tags.

✅ `sonarr:4.0.0.646`  
✅ `radarr:5.2.0.8120`  
✅ `plex:1.32.5.7349`

**Version tags = control + reversibility.**

---

#### ✅ How to Roll Back in 3 Easy Steps

Let’s say an update broke Sonarr. Here’s the recovery process:

##### ✅ Step 1: Open `docker-compose.yml`

Change this:

```
image: lscr.io/linuxserver/sonarr:4.0.1.650
```

Back to the previous version:

```
image: lscr.io/linuxserver/sonarr:4.0.0.646
```

---

##### ✅ Step 2: Pull the old image

```bash
docker-compose pull sonarr
```

(This fetches the older version if it’s not already cached.)

---

##### ✅ Step 3: Recreate the container

```bash
docker-compose up -d sonarr
```

🎉 **Done. You’re back to a working version.**

---

#### 🧠 Pro Tip: Docker Usually Keeps Old Images Cached

You can often see previous versions still on your system:

```bash
docker image ls sonarr
```

If the old version is still there, rollback is instant—no download needed.

---

#### ✅ Track “Known Good” Versions (This Is Pro-Level)

Add a comment in your compose file:

```
# Last stable: 4.0.0.646
image: lscr.io/linuxserver/sonarr:4.0.0.646
```

Or keep a simple `VERSIONS.md` file in your stack folder.

Takes 10 seconds.  
Saves hours of debugging.

---

#### ✅ BONUS: Test Updates Before You Risk Your Main Stack

Want bulletproof reliability? Create a mini staging environment:

1. Duplicate your compose file
2. Change container names & ports
3. Launch test containers
4. Verify everything works
5. THEN update production containers

**This is exactly how production servers are managed.**

---

#### ⚠️ Important: Some Updates Change Databases

Be extra careful with apps like:

- Plex
- Sonarr / Radarr / Overseerr / Prowlarr
- MariaDB / Postgres / MySQL
- Home Assistant
- Nextcloud

They sometimes **upgrade internal schemas or databases**.

If you update:

- The app may modify the DB structure  
  If you then roll back:
- Old version may not understand the new database

✅ Always back up config/data BEFORE updating these apps.

---

#### ✅ Summary: Rolling Back Is Easy… IF You Plan Ahead

To make rollback painless:  
✅ Use version tags (never `latest`)  
✅ Keep previous image versions (Docker does this automatically)  
✅ Use docker-compose (not GUI)  
✅ Document your working versions  
✅ Back up configs and data before major updates  
✅ Test updates when possible (staging environment)

---

#### 🎯 Bottom Line

**Anyone can update.  
Professionals make rollback easy.**

A real home server pro isn’t someone who never breaks things…  
It’s someone who can fix everything in **under 60 seconds.**

And now—you’re that person. ✅

### Consider Staging vs Production Stacks

One of the biggest differences between a fragile DIY setup and a rock-solid, professional-grade home server is this simple principle:

**Don’t test changes on the same stack your family relies on every day.**

That’s where the concept of **staging vs production** comes in. It sounds “enterprise,” but it’s actually incredibly practical—even for a single Synology NAS.

---

#### What Are “Staging” and “Production”?

Think of them as two environments with different purposes:

- **Production** = Your real, live stack. Plex, Sonarr, Radarr, Overseerr… everything your household uses daily. It must stay stable.
- **Staging** = A safe testing area. You experiment with new containers, updates, configurations, and integrations—without risking downtime.

---

#### Why You Should Use a Staging Stack

Using staging may feel like extra work, but it actually **saves you time and headaches** in the long run.

**Key benefits:**

- Test updates safely before you risk breaking everything
- Try new apps or features without messing with your main system
- Validate docker-compose changes, ports, volumes, and networks
- Debug issues in isolation
- Learn through experimentation without fear

---

#### How to Create a Staging Environment (Several Options)

You don’t necessarily need a second NAS—although that’s ideal. Here are common approaches:

##### ✅ Option 1: Duplicate Containers on the Same NAS

- Copy your `docker-compose.yml`
- Change container name and ports (e.g., Radarr from 7878 → 8787)
- Point volumes to `/staging/config/...` or `/test/...`
- Run both stacks side by side

This is the easiest and most common method.

##### ✅ Option 2: Use Another Machine or VM

- Old laptop
- Mini PC / Intel NUC
- Virtual machine (Proxmox or VirtualBox)
- Even a Raspberry Pi for lightweight apps

This gives total isolation—perfect for testing major changes.

##### ✅ Option 3: Use Compose Profiles or Separate Compose Files

You can have:

- `docker-compose.prod.yml`
- `docker-compose.staging.yml`

And choose which one to run. This approach is more advanced but extremely clean.

---

#### Example Workflow (This Is Pro-Level)

1. Update Sonarr in **staging**
2. Test:
   - Does the container start?
   - Are settings intact?
   - Do indexers still work?
   - Does it find/download media?
3. Everything working? ✅ Update **production**
4. Something broke? ❌ Delete staging and wait for a fix

**Result: Production stays stable. Your family never notices.**

---

#### Low-Risk Testing Tips

To avoid interfering with your main data:

- Use a different downloads folder
- Disable automation in staging
- Point apps to dummy media libraries
- Only test functionality (UI, connections, settings)

You don’t need full downloads to confirm something works.

---

#### Why Most Home Servers Break (And Yours Won’t)

Most people treat their home server like a toy:

- They apply updates directly on production
- They “wing it” on config changes
- They experiment live
- They hope nothing breaks…

And then Plex dies during movie night.  
Or Sonarr loses the database.  
Or Overseerr stops talking to Plex.  
Or Radarr refuses to start.

**Your home server might be personal—but it’s still a production environment.**

Treat it like one.

---

#### Bottom Line

Using a staging environment gives you:

✅ Safer updates  
✅ Faster troubleshooting  
✅ Zero downtime  
✅ Confidence to experiment  
✅ Long-term reliability

**Staging is not overkill.  
Staging is the reason your system will last for years without meltdowns.**

Once you get comfortable with this workflow, you’ll realize:  
**This is the moment your setup goes from “just working” to “bulletproof.”**

## Troubleshooting Common Docker Issues on Synology

### “Permission Denied” (PUID/PGID or File Permissions)

This is **the #1 most common Docker issue on Synology**—and the most frustrating if you don’t understand why it happens.

It usually looks like this:

- Sonarr/Radarr can’t import or move files
- Plex can’t see media
- Configs don’t save
- Logs show `Permission denied`, `EACCES`, or read-only filesystem
- Everything “looks” correct in the UI… but it just won’t work

Let’s fix it the right way.

---

#### ✅ Why This Happens

Docker containers run as a **specific user ID** (UID) and **group ID** (GID).

If the container’s user doesn’t have permission to access the mounted folder on your NAS, **Docker will block it**—even if the folder “looks” open in DSM File Station.

Synology adds extra complexity because:

- Each DSM user has a unique UID/GID
- Docker often defaults to `root` or an internal user
- Linuxserver.io and other images require PUID/PGID to be set manually

---

#### ✅ Step 1: Find Your Synology User’s PUID/PGID

SSH into your NAS and run:

```bash
id <your-username>
```

Example output:

```
uid=1026(andrew) gid=100(users) groups=100(users), 101(docker)
```

- **PUID = 1026**
- **PGID = 100**

These are the values your containers should run as.

---

#### ✅ Step 2: Set PUID and PGID in docker-compose

```
environment:
  - PUID=1026
  - PGID=100
```

This tells the container:  
“Run as the same user that owns the files on the NAS.”

---

#### ✅ Step 3: Make Sure That User OWNS the Folders

This is the part most people skip.

You must **give ownership** of the relevant folders to the SAME user as your PUID/PGID.

```bash
sudo chown -R <username>:users /volume1/docker/config
sudo chown -R <username>:users /volume1/media
```

Now the container user and the folder owner MATCH—no more permission errors.

---

#### ✅ Step 4: Set Proper Folder Permissions (755 or 775)

```bash
sudo chmod -R 755 /volume1/docker/config
```

- 7 = full access for owner
- 5 = read/execute for everyone else

If you still have issues, try:

```bash
sudo chmod -R 775 /volume1/docker/config
```

This allows group write access (safer than 777).

---

#### ✅ Step 5: Double Check DSM Permission Settings

In DSM:

1. Control Panel → Shared Folder
2. Select folder (e.g., `docker`, `media`)
3. Edit → Permissions
4. Make sure your user has **Read/Write**

⚠️ Important:  
Even if the Linux permissions are correct, DSM-level restrictions can still block access.

---

#### ✅ Step 6: Watch Out for Root-Owned Files

If you ever ran a container as `root` (common when using the GUI), it may have created files that only root can access.

You’ll see this if `ls -l` shows `root:root` ownership.

Fix it by re-owning:

```bash
sudo chown -R <username>:users /volume1/docker/config/<app>
```

---

#### ✅ Bonus: Reset All Permissions (Nuclear Option)

If everything is a mess and nothing works:

```bash
sudo chown -R <username>:users /volume1/docker
sudo chmod -R 755 /volume1/docker
```

This brings all docker-related files back under your control.

---

#### ✅ Quick Checklist (Fix 95% of cases)

- Set PUID/PGID in docker-compose
- Confirm `id <username>` matches those values
- Ensure user owns the folders (`chown`)
- Set proper permissions (`chmod 755` or `775`)
- DSM shared folder: Read/Write for your user
- No root-owned leftover files

Do these and your containers will stop fighting your file system.

---

#### 🎉 Result:

**No more “Permission Denied.”**  
Sonarr can import, Radarr can move, Plex can read, configs save… life is good again.

This single concept—PUID/PGID—solves **90% of home server headaches** once you master it.

### “Port Already in Use” (How to Find and Fix Conflicts)

This is one of the most common Docker errors on Synology—especially when running multiple apps or rebuilding stacks.

You start a container, and Docker says something like:

> `Error: Ports are not available: listen tcp :7878: bind: address already in use`

Translation: **Another service is already using that port.**

Let’s fix it the clean and reliable way.

---

#### ✅ Step 1: Understand How Port Mapping Works

In `docker-compose.yml`:

```
ports:
  - "7878:7878"
```

Format = `HOST:CONTAINER`

- Left side = port on your NAS
- Right side = port inside the container

**The LEFT side must be unique.**  
If any other container (or DSM service) is already using that port, your new container will fail to start.

---

#### ✅ Step 2: See Which Container Is Using the Port

Run:

```bash
docker ps --format "table {{.Names}}t{{.Ports}}"
```

Example output:

```
NAME        PORTS
radarr      0.0.0.0:7878->7878/tcp
```

Boom—now you know which container is blocking that port.

---

#### ✅ Step 3: Stop or Remove the Conflicting Container (If You Don’t Need It)

```bash
docker stop radarr
docker rm radarr
```

Now the port is free again.

---

#### ✅ Step 4: If the Port Is Used by DSM (NOT a Docker container)

Some services built into Synology use popular ports:

- 5000 / 5001 = DSM Web UI
- 32400 = Plex (if installed via Package Center)
- 80 / 443 = Web Station / Reverse Proxy
- 6690 = Synology Drive
- 21 = FTP

Check DSM here:  
**Control Panel → Login Portal → Applications**

You may need to:

- Disable the built-in service
- Or change its port
- Or choose a different port for your container

---

#### ✅ Step 5: Use Command Line to Find ANY Process Blocking a Port

If you’re not sure what’s listening:

```bash
sudo netstat -tulpn | grep :7878
```

Or (newer Synology models):

```bash
sudo ss -tulpn | grep :7878
```

This shows:

- The process name
- The PID
- What’s using that port

---

#### ✅ Step 6: Easiest Fix — Change the HOST Port

If the container **requires** a certain internal port (like Radarr always uses 7878 inside the container), just change the left side (host):

```
ports:
  - "8787:7878"
```

Now you access Radarr at `http://NAS-IP:8787` instead of `7878`.

**Clean. Simple. No conflicts.**

---

#### ✅ Step 7: Avoid Future Conflicts with a Port Map

Keep a simple list or spreadsheet of ports in use on your NAS.  
Example:

| App | Port |
| --- | --- |
| Plex | 32400 |
| Sonarr | 8989 |
| Radarr | 7878 |
| Prowlarr | 9696 |
| Overseerr | 5055 |
| qBittorrent | 8080 |

This one tiny habit prevents 90% of port headaches.

---

#### ✅ Step 8: Bonus Tip — Use Reverse Proxy Instead of Ports Everywhere

Rather than remembering dozens of ports, you can use subdomains:

- `http://sonarr.yourdomain.com`
- `http://radarr.yourdomain.com`
- `http://overseerr.yourdomain.com`

Behind the scenes, each can run on any port you want.

Reverse proxy solves:  
✅ Port conflicts  
✅ Ugly URLs  
✅ External access  
✅ SSL certificates

---

#### ✅ Quick Troubleshooting Flow

**Container won’t start → “address already in use”?**

Run this checklist:

- Run `docker ps` → is another container using it?
- Check DSM services (Login Portal → Applications)
- Run `netstat` or `ss` to see OS-level port usage
- Change the HOST port in compose
- Stop/remove old containers
- Consider using reverse proxy + subdomains

### Container Won’t Start (Logs and Healthchecks)

A container failing to start is one of the most frustrating issues—but it’s also one of the easiest to solve once you know **where to look** and **what to check**.

Most people try random fixes or keep clicking “restart” in the GUI.  
**Don’t guess. Diagnose.** Docker gives you all the tools you need.

Let’s walk through the correct process.

---

#### ✅ Step 1: Don’t Rely on the DSM GUI Alone

Synology’s Container Manager will often just say:

> “Exited (1)” or “Restarting…”

Not helpful.  
We need **real** information—so we go to the command line.

---

#### ✅ Step 2: Check Container Logs (Your First and Best Clue)

Run:

```bash
docker logs -f <container_name>
```

`-f` = follow the logs in real-time.

Look for:

- Missing environment variables
- Permission denied errors
- Port binding issues
- Database connection failures
- Invalid config files
- Python/node exceptions
- Anything in ALL CAPS with ERROR or FATAL

**90% of startup failures are obvious in the logs.**

---

#### ✅ Step 3: Check docker-compose logs (for multi-container stacks)

If the container is part of a stack:

```bash
docker-compose logs -f --tail=200
```

This shows recent logs for **all** services in the stack.

Helpful for:

- Dependencies not starting in time
- Circular waits (e.g., app waiting for DB, DB waiting for app)
- Chained errors between services

---

#### ✅ Step 4: Inspect Health Status (Is it “healthy” or “unhealthy”?)

Some containers include healthchecks.

```bash
docker inspect --format='{{.State.Status}} / {{.State.Health.Status}}' <container>
```

Output examples:

- `running / healthy` ✅
- `running / unhealthy` ⚠️
- `exited / <nil>` ❌

If it’s **unhealthy**, look for the container’s healthcheck command in its documentation.  
Maybe it’s checking a URL like `/health` and failing to get a valid response.

---

#### ✅ Step 5: Use `docker inspect` for deeper detail

```bash
docker inspect <container> | less
```

Look for:

- **Mounts** → Are your volumes mapped to the right locations?
- **Env** → Did your environment variables load correctly?
- **State.ExitCode** → Exit code might hint at the failure type.
- **NetworkSettings** → Is it on the right network?
- **Config.Image** → Are you actually running the tag/version you think?

---

#### ✅ Step 6: Typical Causes and Fixes

| Problem | How to Spot It | How to Fix It |
| --- | --- | --- |
| Missing env vars | Logs show “variable not set” | Check `.env` and `docker-compose.yml` |
| Port conflict | Logs or container immediately exits | Change host port or stop conflicting container |
| Permission denied | Logs show EACCES | Set correct PUID/PGID and folder ownership |
| Wrong paths | Logs show “file not found” | Fix volume paths in compose file |
| Dependency down (e.g., DB) | Logs show “connection failed” | Ensure DB container is up first |
| Bad image version | App crashes repeatedly | Roll back to previous known-good tag |
| Syntax error in config | App crashes loading config.json | Fix config format / restore backup |

---

#### ✅ Step 7: Rebuild Cleanly (Fix 50% of weird issues)

Sometimes the container has stale layers or broken caches. Rebuilding solves it.

```bash
docker-compose down
docker-compose pull
docker-compose up -d
```

This ensures:

- Fresh image
- Clean container
- Correct env and volume mappings

---

#### ✅ Step 8: Use Minimal Reproduction (Isolation Method)

If you’re still stuck, create a barebones container to rule out Docker itself:

```bash
docker run --rm -p 8080:80 nginx
```

If **this** doesn’t run, the problem is with Docker or Synology—not your app.

If it works, the issue is in your original container config (compose, env, volumes, etc.).

---

#### ✅ Step 9: Check for Startup Loops

Does the container start… then crash… then restart… endlessly?

Run:

```bash
docker ps --format "table {{.Names}}t{{.Status}}"
```

If you see `Restarting (1)`, it means the container starts, hits an error, dies, and Docker keeps trying.

**Solution:** Fix the root cause in logs—don’t just increase restart count.

---

#### ✅ Step 10: Still stuck? Rollback fast.

If it’s a new update and nothing works:

- Revert to the previous image version
- Rebuild the stack:

```bash
docker-compose pull
docker-compose up -d
```

**Your ability to roll back is your safety net.** (This is why version tags matter!)

---

#### ✅ Bottom Line: Don’t Guess. Follow the Signals.

When a container won’t start, follow this order:

1. **Check logs**
2. Add missing env or fix config
3. **Check ports and folders**
4. Fix permissions (PUID/PGID)
5. **Inspect container + health**
6. Rebuild cleanly
7. Roll back if necessary

### Disk Space Problems (Prune Images and Volumes)

Docker is incredibly powerful—but it’s also a silent hoarder.

Over time, your NAS will collect:

- Old container images
- Stopped containers
- Unused volumes
- Orphaned layers
- Gigabytes of logs

Eventually, you’ll see:

- **Downloads fail**
- **Containers won’t start**
- **DSM warnings about low space**
- **“No space left on device” errors when pulling images**

Let’s clean it up the right way—without accidentally deleting your data.

---

#### ✅ Step 1: See What’s Actually Taking Space

Start with a quick overview:

```bash
docker system df
```

This shows:

- Image sizes
- Container sizes
- Volume sizes
- Build cache

You’ll be shocked how much is just… junk.

---

#### ✅ Step 2: Remove Stopped Containers (Safe)

```bash
docker container prune
```

This deletes **containers that are not running**.

✅ No data loss  
✅ Completely safe  
✅ First thing you should try

---

#### ✅ Step 3: Remove Unused Images (Also Safe)

Old images stick around forever—even after you update.

```bash
docker image prune -a
```

- Removes images not used by any container
- Keeps only the ones currently running

> Pro tip: The `-a` is important. Without it, Docker only removes “dangling” layers.

---

#### ✅ Step 4: Remove Unused Volumes (Use with Caution!)

Volumes can hold configs, databases, and downloaded files.  
Don’t delete blindly.

First, list volumes:

```bash
docker volume ls
```

See which are unused:

```bash
docker volume ls -f dangling=true
```

Then prune safely:

```bash
docker volume prune
```

**Only deletes volumes not attached to any container.**

✅ Safe if you use mapped host folders (e.g., `/volume1/docker/config/...`)  
⚠️ Dangerous if you rely on anonymous Docker volumes

---

#### ✅ Step 5: Clean Up Build Cache (Often Huge)

```bash
docker builder prune
```

Or everything at once:

```bash
docker system prune -a
```

This removes:

- Stopped containers
- All unused images
- Unused networks
- Build cache

Add `-f` for no confirmation:

```bash
docker system prune -a -f
```

⚠️ Warning: This is the “deep clean.”  
Make sure your important containers are running first—Docker won’t delete anything in use.

---

#### ✅ Step 6: Locate Docker’s Storage on Synology

Docker stores internal data here:

```
/var/lib/docker
```

This includes image layers, overlay file systems, and container metadata.  
You normally **shouldn’t touch this directly**, but it’s good to know where it lives.

---

#### ✅ Step 7: Check Which Folders Are Really Huge

```bash
df -h
```

Shows free space per volume.

Then:

```bash
du -h /volume1/docker | sort -h | tail
```

Finds the biggest dirs in your Docker folder.

OR get a top-level view:

```bash
du -sh /volume1/*
```

---

#### ✅ Step 8: Control Docker Log Size (Hidden Space Hog!)

Docker keeps container logs in:

```
/var/lib/docker/containers/<container-id>/*.log
```

Some logs grow to **gigabytes** if not rotated.

Fix it with log rotation in `docker-compose.yml`:

```yaml
logging:
  driver: "json-file"
  options:
    max-size: "10m"
    max-file: "3"
```

Now logs will auto-trim.

---

#### ✅ Step 9: Prevent Future Bloat

Best practices:

- Use **version tags**, not `latest` (limits image churn)
- Run `docker image prune -a` monthly
- Limit container logs
- Delete unused stacks
- Map volumes to clear host paths (not anonymous Docker volumes)
- Keep media/download folders separate from config folders
- Avoid storing large data inside `/var/lib/docker`—map it externally

---

#### ✅ Quick Cleanup Cheat Sheet

Safe commands to run regularly:

```bash
docker container prune
docker image prune -a
docker volume prune
docker system prune -a
```

---

#### ✅ Storage Optimization Bonus (Synology-Specific)

- Check DSM Recycle Bin (it often holds **deleted media** you thought was gone)
- Clear package logs: `/var/log/`
- Monitor storage with Storage Analyzer
- Move downloads to another volume or external drive

---

#### 🎉 End Result:

You free **gigabytes of space**, improve performance, and prevent crashing or failed updates.

Once you add pruning and log rotation to your maintenance routine, **Docker on Synology stays lean, fast, and reliable—forever.**

### Where to Check Logs (Docker + DSM System Logs)

When something goes wrong with a container, **logs are your best friend**. They tell you exactly what happened, when it happened, and often how to fix it.

Most people ignore logs and guess.  
**Pros read logs and solve problems in minutes.**

Here’s where to find them—both in Docker and DSM.

---

#### ✅ 1. Docker Container Logs (Your First Stop)

Every container writes its own logs.

To see them:

```bash
docker logs <container_name>
```

To follow live logs:

```bash
docker logs -f <container_name>
```

Use this when:

- Container won’t start
- App crashes or restarts
- Something suddenly stops working

**Look for:**  
❌ Errors  
❌ Warnings  
❌ Missing environment variables  
❌ Permission issues  
❌ Port binding errors  
✅ Success messages

---

#### ✅ 2. docker-compose Logs (For Multi-Container Stacks)

If you’re using `docker-compose`:

```bash
docker-compose logs -f --tail=200
```

Why this is powerful:

- Shows logs for *all* services in the stack
- Lets you see which container fails first
- Helps with inter-container issues (e.g., app can’t reach DB)

---

#### ✅ 3. Inspect Container Details (Health, Mounts, Env, Errors)

Sometimes you need more than just logs.

```bash
docker inspect <container_name>
```

This gives a **full JSON breakdown** of the container.

Look at:

- `"State"` → Is it `running`, `exited`, `restarting`?
- `"State.Health"` → `healthy` or `unhealthy`?
- `"Mounts"` → Are volumes mapped to the right paths?
- `"Config.Env"` → Did environment variables load correctly?
- `"HostConfig.NetworkMode"` → On correct network?

**Pro tip:** To quickly check health:

```bash
docker inspect --format='{{.State.Status}} / {{.State.Health.Status}}' <container>
```

---

#### ✅ 4. Docker Engine Logs (When Docker Itself Has Issues)

If containers won’t start at all or Docker is acting strange, the **Docker service logs** can help.

SSH into your NAS and check:

```bash
sudo journalctl -u docker
```

(If `journalctl` isn’t available, check `/var/log/` files)

---

#### ✅ 5. DSM Log Center (NAS-Level Events)

Some problems aren’t caused by Docker—Synology itself may be blocking something.

Go to:  
**DSM → Log Center**

Look for:

- Permission denials
- Firewall blocks
- Service crashes
- Disk/volume errors
- System warnings

**Tip:** Filter by “Error” or “Warning” for faster debugging.

---

#### ✅ 6. DSM Security & Firewall Logs

If a container is unreachable or ports seem blocked…

Check:  
**Control Panel → Security → Firewall**

- Is the firewall enabled?
- Did DSM auto-block something?
- Are there rules blocking local Docker traffic?

Also check **Auto Block** settings in Security → Account.

---

#### ✅ 7. DSM Reverse Proxy Logs (Login Portal → Reverse Proxy)

If you’re using custom domains (e.g., `sonarr.mydomain.com`), your traffic may be going through Synology’s reverse proxy.

Reverse proxy issues can cause:

- 502 Bad Gateway
- 404 Not Found
- SSL handshake failures
- Wrong port forwarding internally

Fixes often involve correcting:

- Source/target ports
- Hostnames
- SSL settings
- WebSocket compatibility

**Logs help confirm the issue.**  
Sadly, DSM doesn’t show these directly in the UI, but misconfigurations show up in app-level logs (Nginx/Traefik) or fail to load.

---

#### ✅ 8. App-Specific Logs in Mapped Config Folders

Many containers write their own internal log files.

Examples:

- `/config/logs/sonarr.txt`
- `/config/Logs/radarr.txt`
- `/config/Library/Application Support/Plex Media Server/Logs/`

Since you mapped `/config` to a folder on your NAS, you can open these files directly in File Station or SSH.

**These often contain SUPER detailed errors** — far more helpful than basic Docker logs.

---

#### ✅ 9. Use the GUI as a Quick Peek (But Don’t Rely on It)

Synology’s Container Manager has a “View Logs” option.  
It’s fine for a quick glance… but:

❌ It truncates logs  
❌ It lags behind real-time  
❌ It doesn’t show health status or environment variables  
✅ Use the CLI for anything serious

---

#### ✅ 10. Combine Logs for Full Story

Sometimes you need to look in multiple places:

| Problem | Check These Logs |
| --- | --- |
| Container won’t start | `docker logs`, `docker-compose logs`, `docker inspect` |
| Permission denied | App logs + DSM Log Center |
| Port conflict | Docker logs + netstat/ss command |
| Reverse proxy issues | App logs + DSM reverse proxy settings |
| Network issues | `docker inspect` + DSM firewall |
| Docker engine crash | `journalctl -u docker` + DSM system logs |

---

#### ✅ Pro Debugging Mindset

When fixing issues:  
**Follow the trail from top to bottom:**

1. App UI (symptom)
2. App logs (what went wrong)
3. Docker logs (container-level issue)
4. Docker inspect (details: env, mounts, status)
5. DSM logs (system-level issues)
6. Firewall / reverse proxy / network settings

Don’t skip steps. Each layer tells part of the story.

---

#### 🎯 Bottom Line:

**Logs are not scary.  
Logs are cheat codes.**

Every time something breaks, your Docker or DSM logs are sitting there with the answer.

Once you get comfortable reading them, you’ll solve problems in **minutes instead of hours**—and you’ll feel like a container wizard. 🧙‍♂️

### How to Debug Step-by-Step Instead of Guessing

When something breaks, resist the urge to click around randomly. Slow down, gather signals, change one thing at a time, and verify. Here’s a battle-tested workflow that turns chaos into clean, reproducible fixes.

---

#### 1) Start with the symptom (what the user sees)

- What exactly fails? UI won’t load? Downloads don’t import? 502 from reverse proxy?
- Capture the **exact error text** and the **timestamp**. Those two details drive the rest of the investigation.

---

#### 2) Read the container’s logs (primary evidence)

Follow logs in real time:

```bash
docker logs -f <container>
```

For a whole stack:

```bash
docker-compose logs -f --tail=200
```

Look for:

- `permission denied`, `EACCES`, `read-only file system`
- `address already in use` or `bind: ... in use`
- `connection refused`, `timeout`, `could not connect to database`
- Missing env var messages (`ENV_VAR not set`)
- Stack traces (Python/Node/Java errors)

> If you don’t see an error here, you’re probably looking at the wrong container or the issue is outside the app (firewall, reverse proxy, DNS).

---

#### 3) Validate your compose + .env (catch typos instantly)

Merge and sanity-check:

```bash
docker-compose config
```

This command expands your `docker-compose.yml` with `.env`, validates YAML, and reveals missing env vars or bad indentation—**before** you restart anything.

---

#### 4) Check health status (running ≠ healthy)

Quick status probe:

```bash
docker inspect --format='{{.State.Status}} / {{.State.Health.Status}}' <container>
```

- `running / healthy` → issue likely upstream/downstream (proxy, DNS, permissions).
- `running / unhealthy` → read image docs for the healthcheck endpoint and fix root cause.
- `exited` → go back to logs; you’ll usually see the crash reason.

---

#### 5) Verify ports and conflicts (the quiet assassins)

List mappings and spot collisions:

```bash
docker ps --format "table {{.Names}}t{{.Ports}}"
```

If you suspect a conflict on port 7878:

```bash
sudo ss -tulpn | grep :7878
```

Fix by changing the **host** port in compose, stopping the conflicting service, or updating DSM’s Login Portal / Reverse Proxy settings.

---

#### 6) Confirm mounts and paths (most “it can’t find my files” issues)

Inspect mounts:

```bash
docker inspect <container> | grep -A3 Mounts
```

Checklist:

- Do host paths exist?
- Are they correct (no hidden typos like `/docker/configs` vs `/docker/config`)?
- Do they point to the intended volume (e.g., `/volume1/...`)?

---

#### 7) Fix permissions methodically (PUID/PGID)

- Get IDs: `id <your-username>`
- Set env in compose: `environment: - PUID=1026 - PGID=100`
- Re-own target dirs: `sudo chown -R <your-username>:users /volume1/docker/config/<app> sudo chmod -R 755 /volume1/docker/config/<app>`

---

#### 8) Recreate cleanly (eliminate stale state)

```bash
docker-compose down
docker-compose pull
docker-compose up -d
```

This flushes stale containers, pulls the specified image version, and rebuilds with the correct env/volumes.

---

#### 9) Isolate with a minimal reproduction (prove Docker works)

Run a known-good image:

```bash
docker run --rm -p 8080:80 nginx
```

- If **this** fails, the problem is Docker/DSM/network—not your app.
- If **this** works, the issue is your container’s config (compose, env, paths, perms).

---

#### 10) Roll back fast if it broke after an update

- Switch image tag back to your last known good version.
- Recreate: `docker-compose pull && docker-compose up -d`

If rolling back fixes it, compare release notes or diff configs to find the breaking change.

---

#### 11) Check DSM layers (when Docker looks fine but traffic fails)

- **Log Center** → errors, warnings, blocked services
- **Security → Firewall** → rule blocking internal ports?
- **Login Portal → Reverse Proxy** → target host/port mismatch, SSL, headers
- **Certificates** → expired/misapplied certs causing 400/SSL errors

---

#### 12) Change one thing at a time (and take notes)

Tweak → test → observe → log the outcome. Don’t shotgun changes. Keep a simple `NOTES.md` in your stack folder with:

- What failed (symptom + timestamp)
- What you tried (in order)
- What fixed it (final state)

Future-you will thank past-you.

---

#### Quick Decision Table

| Symptom | First Check | Likely Fix |
| --- | --- | --- |
| UI won’t load | `docker logs -f <container>` | Fix env/path; resolve port conflicts |
| 502/404 behind reverse proxy | Reverse proxy target & app logs | Correct target host/port, SSL, headers |
| Imports fail / cannot write | Logs show `EACCES` | PUID/PGID + `chown`/`chmod` on mapped dirs |
| Starts then restarts | `docker ps` status + logs | Bad config/env; dependency not ready; incorrect tag |
| Works locally, not externally | DSM firewall / router / RP | Open/forward right ports; use VPN/RP; fix rules |
| Pull/build fails with no space | `docker system df` | `image prune -a`, `container/volume prune` |

---

#### Mindset that wins

- Evidence over hunches
- Small, reversible changes
- One variable at a time
- Always be able to roll back
- Write down what worked

Do this, and “mystery breakage” turns into five predictable minutes of sleuthing—then back to streaming movie night like nothing happened.

## Advanced: Organizing Multiple Compose Projects

### Single docker-compose.yml vs Multiple Files

As your self-hosted setup grows, you’ll eventually ask:

**“Should I keep everything in one big `docker-compose.yml`… or split it into multiple files?”**

Great question—and the answer depends on how complex your stack is and how much control you want.

Let’s break down both approaches so you can pick the right one for your setup.

---

#### ✅ Option 1: Single `docker-compose.yml` (All-in-One)

Everything lives in **one file**, like this:

```
docker-compose.yml
```

**Pros:**  
✅ Simple to start with  
✅ Easy to read at a glance  
✅ One command to manage everything (`up`, `down`, `pull`, `logs`)  
✅ Best for small setups (5–10 containers)

**Cons:**  
❌ Gets messy fast as you add more services  
❌ Harder to organize (media apps, utilities, databases all mixed)  
❌ Harder to update one service without touching others  
❌ One typo can break the entire stack

**Best for:** Beginners or small setups

---

#### ✅ Option 2: Multiple Compose Files (Organized by Function)

You split your stack into separate files by category, for example:

```
/compose/
   media-stack.yml     (Plex, Sonarr, Radarr, Prowlarr, etc.)
   utility-stack.yml   (Portainer, Dozzle, Watchtower)
   download-stack.yml  (qBittorrent, SABnzbd, NZBGet)
   misc-stack.yml      (Vaultwarden, Uptime Kuma, etc.)
```

**Pros:**  
✅ Cleaner organization  
✅ Easier to update specific services  
✅ Restart one stack without affecting others  
✅ Faster debugging  
✅ Great for staging vs production separation  
✅ Better long-term scalability

**Cons:**  
❌ Slightly more setup work  
❌ Need to remember multiple commands (or use aliases)  
❌ You must manage shared networks across files (easy once you know how)

**Best for:** Medium to large setups (10+ containers)

---

#### ✅ Option 3: One Main File + Override Files (Advanced Control)

You can load multiple compose files at once:

```bash
docker-compose -f docker-compose.yml -f production.yml up -d
```

This allows:

- Base config in `docker-compose.yml`
- Environment-specific overrides in `production.yml` or `staging.yml`
- Secret values or resource limits in separate files

This is powerful for:  
✅ Staging vs production  
✅ Testing new versions  
✅ Adding advanced settings without cluttering the main file

---

#### 🧠 Pro Tip: You Can Still Manage All Stacks Together (If You Want)

Even if you split files, you can create a simple **bash script or Makefile** to update everything at once:

Example:

```bash
docker-compose -f media-stack.yml pull && docker-compose -f media-stack.yml up -d
docker-compose -f utility-stack.yml pull && docker-compose -f utility-stack.yml up -d
```

Or define aliases:

```
alias dcm="docker-compose"
alias dcm-media="docker-compose -f media-stack.yml"
alias dcm-utils="docker-compose -f utility-stack.yml"
```

---

#### ✅ Which One Should YOU Use?

**Go with a SINGLE file if:**  
✔ You’re just starting  
✔ You have fewer than ~7 containers  
✔ You prefer simplicity over control

**Go with MULTIPLE files if:**  
✔ You have 10+ containers  
✔ You run different categories (media, utility, databases, etc.)  
✔ You want faster updates and troubleshooting  
✔ You plan to build a long-term, scalable home server

**Go with MAIN + OVERRIDES if:**  
✔ You’re comfortable with compose  
✔ You want staging/production environments  
✔ You want advanced flexibility

---

#### ✅ Real-World Example (What Most Pros Do)

Most power users end up with something like:

```
/compose/
   media.yml        # Plex, Sonarr, Radarr, etc.
   downloads.yml    # qBittorrent, SABnzbd
   tools.yml        # Portainer, Watchtower, Glances
   auth.yml         # Vaultwarden, Authelia
```

Each stack has a dedicated `.env` and clean folder structure.

**Result:**  
Easier to maintain.  
Easier to debug.  
Easier to scale.  
No more “monster compose file.”

---

#### 🎯 Bottom Line:

**Start simple → evolve to multiple files as your stack grows.**

Your future self will thank you for staying organized.

This one decision can turn your home server from a tangled mess into a well-structured, professional-grade system.

### Separating Stacks by Category (Media, Tools, Services)

Once your home server grows beyond a handful of containers, one giant `docker-compose.yml` turns into chaos—slow to load, hard to search, risky to edit, and painful to debug.

A better approach?  
**Group your containers into logical categories (stacks) based on purpose.**

This is how pros keep their setups clean, modular, and easy to manage.

---

#### ✅ Why Separate Stacks?

**Benefits:**  
✅ Faster troubleshooting (you know where to look)  
✅ Restart/update only what you need (no Plex downtime while updating Portainer)  
✅ Cleaner folder structure  
✅ Easier to scale and reorganize  
✅ Ideal for staging vs production environments  
✅ More readable compose files  
✅ Safer changes—no single file controlling everything

---

#### ✅ Common Stack Categories (Real-World Examples)

Here’s a battle-tested way to organize stacks:

##### 🟦 1. Media Stack (Your Entertainment Core)

Containers focused on media automation and streaming:

- Plex / Jellyfin / Emby
- Sonarr
- Radarr
- Lidarr / Readarr
- Prowlarr
- Overseerr
- Bazarr
- Tautulli

**Why separate?**  
These services work together and often depend on each other—but don’t need to be restarted when you update tools or utilities.

---

##### 🟨 2. Download Stack (Heavy I/O Workloads)

Containers that handle downloading and extraction:

- qBittorrent or Transmission
- SABnzbd / NZBGet
- Unpackerr
- Flood, Deluge, etc.

**Why separate?**  
Download containers often use lots of CPU and disk. Keeping them separate makes resource monitoring and updates cleaner.

---

##### 🟩 3. Tools / Utility Stack (Management + Monitoring)

Containers that help you manage your server:

- Portainer (Docker GUI)
- Overseerr (if not in media)
- Dozzle (log viewer)
- Watchtower (auto updates)
- Glances / Netdata / Homer dashboards
- Speedtest-tracker
- FileBrowser

**Why separate?**  
These tools are low-risk and mostly independent. They also don’t need to restart when media apps do.

---

##### 🟪 4. Core Services / Infrastructure Stack

Containers that provide foundational services:

- Reverse Proxy (Traefik, Nginx Proxy Manager, Caddy)
- Authelia / OAuth / SSO
- Vaultwarden (self-hosted Bitwarden)
- DNS / Pi-hole
- VPN (WireGuard, Tailscale, OpenVPN)
- Redis / MariaDB (shared databases)

**Why separate?**  
These are mission-critical. You want to manage and monitor them separately. Often need controlled startup order.

---

##### 🟥 5. Apps / Miscellaneous Services

Anything that doesn’t fit above:

- Home Assistant
- Nextcloud
- Calibre-web
- Photoprism
- Internal dashboards

**Why separate?**  
Better to isolate apps that you experiment with frequently or share with others.

---

#### ✅ Example Folder Structure

```
/docker/
   /compose/
      media.yml
      downloads.yml
      tools.yml
      core.yml
      apps.yml
   /config/
      plex/
      sonarr/
      radarr/
      qbittorrent/
      portainer/
      ...
   /data/
      media/
      downloads/
      db/
   /logs/
```

Each compose file manages its own set of containers, but they can still share networks and volumes if needed.

---

#### ✅ Benefits in the Real World

##### 💡 Faster updates

Update just Radarr?  
Run:

```bash
docker-compose -f media.yml pull radarr && docker-compose -f media.yml up -d radarr
```

No need to restart your entire stack.

---

##### 💡 Easier debugging

Sonarr broken?  
You know it lives in `media.yml` — not buried in a 1,000-line file.

---

##### 💡 Safer changes

Try a new version of Overseerr?  
Test in media stack only. If it fails, tools and core services remain untouched.

---

##### 💡 Staging vs Production becomes trivial

- `/compose/media.yml` = production
- `/compose/media-staging.yml` = test environment

Same architecture. Different file.

---

#### ✅ Pro Tip: Share Networks Between Stacks

Just define the same Docker network in each compose file:

```yaml
networks:
  t2_proxy:
    external: true
```

Now Radarr (media.yml) can still talk to qBittorrent (downloads.yml), even though they live in different files.

---

#### ✅ Why This Matters

**Separating stacks isn’t just organization—it’s power.**

It gives you:  
✅ Clarity  
✅ Control  
✅ Reliability  
✅ Scalability  
✅ Peace of mind

As your setup grows, this one change is the difference between “I hope it keeps working” and “I can manage ANYTHING.”

---

#### 🎯 Bottom Line:

**Group containers by purpose.  
Manage them like modular building blocks.  
Your home server will become easier to update, debug, and evolve than ever before.**

### Custom Docker Networks for Cleaner Communication

By default, Docker throws all your containers into a giant “bridge” network—like a messy LAN party where every app can talk to every other app… even when they shouldn’t.

That might work for small setups, but as soon as you have multiple stacks (media, downloads, tools, services), **network chaos begins.**

**The fix? Create custom Docker networks.**  
This gives you **cleaner communication, better security, easier troubleshooting, and more control.**

Let’s break it down.

---

#### ✅ Why Use Custom Networks?

**Benefits:**  
✅ Containers can communicate by name (no hardcoded IPs)  
✅ Isolates groups of apps (media vs tools vs core services)  
✅ Prevents unwanted cross-talk between stacks  
✅ Improves security (only allow what you intend)  
✅ Required for reverse proxies (Traefik, Nginx Proxy Manager)  
✅ Makes staging vs production much easier  
✅ More organized and professional setup

---

#### ✅ Example: The *Wrong* Way (Default Bridge Network)

```bash
docker network ls
```

You’ll see:

```
bridge
host
none
```

If you do nothing, **all containers** end up on `bridge`, competing for resources and visibility. Any misconfigured container can talk to everything else. Not great.

---

#### ✅ The *Right* Way: Create Your Own Networks

Let’s create one:

```bash
docker network create media_net
```

Or define it in `docker-compose.yml`:

```yaml
networks:
  media_net:
    driver: bridge
```

Now attach containers to it:

```yaml
services:
  sonarr:
    networks:
      - media_net
  radarr:
    networks:
      - media_net

networks:
  media_net:
    driver: bridge
```

**Now Sonarr and Radarr can reach each other at:**  
`http://sonarr:8989`  
`http://radarr:7878`

No IPs. No guessing. Beautiful.

---

#### ✅ Pro Tip: Share Networks Across Multiple Compose Files

Let’s say Sonarr (media.yml) needs to talk to qBittorrent (downloads.yml).

Do this in BOTH compose files:

```yaml
networks:
  t2_proxy:
    external: true
```

And create it once:

```bash
docker network create t2_proxy
```

Now containers in different stacks can communicate by name across files.

✅ Perfect for reverse proxies (all apps on one network)  
✅ Keeps stacks separate *and* compatible

---

#### ✅ Common Network Strategies (Real-World Setup)

**Media Stack Network:**

- Sonarr, Radarr, Lidarr, Prowlarr, Overseerr, Plex
- Allows media automation apps to talk to each other

**Downloads Network:**

- qBittorrent, SABnzbd, Unpackerr
- Keeps heavy I/O traffic isolated

**Proxy Network:**

- Traefik or Nginx Proxy Manager
- Exposes services via subdomain (e.g. `sonarr.mydomain.com`)
- All web apps join this network to be discovered by the proxy

**Tools Network (Optional):**

- Portainer, Dozzle, Watchtower
- Management tools grouped together

---

#### ✅ Advanced Tip: Multiple Networks per Container

You can attach a container to more than one network:

```yaml
services:
  sonarr:
    networks:
      - media_net
      - proxy_net
```

This means:

- On `media_net`, Sonarr talks to Radarr/Prowlarr
- On `proxy_net`, Sonarr can be exposed at `sonarr.mydomain.com`

**Best of both worlds.**

---

#### ✅ Debugging Made Easier

List networks:

```bash
docker network ls
```

Inspect one:

```bash
docker network inspect media_net
```

You’ll see all connected containers and their internal IPs.

**This is GOLD for diagnosing communication problems.**

---

#### ✅ Security Bonus: Isolate What Doesn’t Need to Talk

Does Plex need DB access?  
Does qBittorrent need to reach Vaultwarden?  
Does Portainer need to talk to Overseerr?

No?  
Then don’t put them on the same network.

**Custom networks = built-in firewall.**

---

#### ✅ Summary: Why Custom Networks Matter

| Default Bridge | Custom Networks |
| --- | --- |
| Everything talks | Only what you allow |
| Harder to debug | Easy to see relationships |
| One giant mess | Organized per stack |
| Less secure | Naturally isolated |
| Poor scaling | Built to grow |

---

#### 🎯 Bottom Line

**Custom Docker networks are the backbone of a clean, secure, scalable home server.**

They let you:  
✅ Organize stacks by function  
✅ Enable clean service-to-service communication  
✅ Improve security by isolation  
✅ Simplify reverse proxy use  
✅ Take full control of your environment

### Using Labels for Portainer, Traefik, Watchtower

Docker labels are one of the most **powerful and underrated features** in your entire stack.  
They let you **attach metadata directly to containers** so that other services (like Portainer, Traefik, Watchtower, Ouroboros, etc.) can automatically detect, configure, and manage them—without you writing extra config files.

**Think of labels as invisible instructions glued to your containers.**

Let’s break down why they’re insanely useful and how to use them correctly.

---

#### ✅ Why Use Labels?

Labels let you:  
✅ Automatically expose containers with a reverse proxy (Traefik, NPM)  
✅ Enable/disable auto-updates (Watchtower) per container  
✅ Control healthchecks, authentication, redirects  
✅ Tag containers for Portainer grouping or stacks  
✅ Store custom metadata for scripts/monitoring  
✅ DRY (don’t repeat yourself) – avoid separate config files

**Labels = central control.**

---

#### ✅ 1) Using Labels with Traefik (Reverse Proxy Routing)

Traefik uses labels on containers to route traffic based on hostnames, paths, SSL, and more.

**Example:**

```yaml
services:
  sonarr:
    image: lscr.io/linuxserver/sonarr:4.0.0.646
    labels:
      - "traefik.enable=true"
      - "traefik.http.routers.sonarr.rule=Host(`sonarr.mydomain.com`)"
      - "traefik.http.routers.sonarr.entrypoints=https"
      - "traefik.http.routers.sonarr.tls.certresolver=letsencrypt"
```

**Result:**  
No manual config file.  
Traefik reads labels and auto-creates routing.

---

#### ✅ 2) Using Labels with Watchtower (Enable or Disable Auto-Updates)

By default, Watchtower updates every running container.  
**Dangerous.**  
Instead, use labels to control exactly which containers can update.

**Enable auto-update for a safe container:**

```
labels:
  com.centurylinklabs.watchtower.enable: "true"
```

**Disable auto-update for critical apps:**

```
labels:
  com.centurylinklabs.watchtower.enable: "false"
```

This gives you a **hybrid strategy**:  
✅ Automatic updates for low-risk apps  
✅ Manual control for critical apps

---

#### ✅ 3) Using Labels with Portainer (Organization & Metadata)

Portainer doesn’t require labels, but they make your stack easier to manage.

You can use labels to:  
✅ Group containers by stack  
✅ Add descriptions  
✅ Hide internal containers from the UI  
✅ Mark certain containers as “system” or “core”

**Example:**

```
labels:
  io.portainer.accesscontrol.teams: "media"
  io.portainer.container.displayName: "Sonarr (TV Automation)"
```

Some Portainer setups also use labels to determine:

- Who can access which container
- Which containers appear in certain views
- Role-based access control (RBAC)

---

#### ✅ 4) BONUS: Other Tools That Rely on Labels

Labels also help with:

**Caddy Proxy:**

```
labels:
  caddy: sonarr.mydomain.com
  caddy.reverse_proxy: "{{upstreams 8989}}"
```

**Dozzle (log viewer):**  
Auto-discovers containers via labels.

**Custom scripts:**  
Use `docker ps --filter "label=..."` to target certain containers for backups, monitoring, etc.

**Monitoring tools:**  
Labels help identify critical containers, environments, and owners.

---

#### ✅ 5) Best Practice: Labels in docker-compose (Nice and Tidy)

Always define labels inside the service like this:

```yaml
services:
  sonarr:
    image: lscr.io/linuxserver/sonarr:4.0.0
    labels:
      com.centurylinklabs.watchtower.enable: "false"
      traefik.enable: "true"
      traefik.http.routers.sonarr.rule: Host(`sonarr.example.com`)
      io.portainer.accesscontrol.teams: "media"
```

Feels like a lot?  
Don’t worry—with copy/paste and templates, it’s easy.

---

#### ✅ 6) Pro-Level Labeling Strategy

Use labels to define:  
✅ What the container is (purpose)  
✅ How it’s exposed (reverse proxy)  
✅ Whether it should auto-update  
✅ Which team/user owns it  
✅ Which stack it belongs to  
✅ Any extra metadata (version, environment, region)

**You are basically documenting and automating your entire stack right inside the compose file.**

---

#### ✅ 7) Why Labels = Future-Proofing

As your stack grows, labels make it:  
✅ Easier to maintain  
✅ Easier to scale  
✅ Easier to automate  
✅ Easier to migrate  
✅ Easier to share (others can understand your setup fast)

**This is how homelabs turn into clean, production-style environments.**

---

#### 🎯 Bottom Line

Labels are the **glue** between containers and your management tools.

They allow:  
✅ Traefik to route traffic  
✅ Watchtower to update safely  
✅ Portainer to organize stacks  
✅ Your scripts to target specific containers  
✅ Your setup to become self-documenting and maintainable

**Once you start using labels correctly, your Docker environment becomes cleaner, smarter, and almost self-managing.**

### Example Advanced Folder Layout

As your home server evolves, the **structure of your folders becomes just as important as your docker-compose files.**  
A clean, well-organized layout makes everything easier:

✅ Updating  
✅ Debugging  
✅ Backups  
✅ Permissions  
✅ Scaling  
✅ Migrating to new hardware

Let’s walk through a **battle-tested folder structure used by serious homelab and self-hosting pros.**

---

#### ✅ The Goal: Separation of Concerns

Each type of data should live in its own place:

- **Compose files** (how containers are defined)
- **Config files** (settings, databases, metadata)
- **Data/storage** (media, downloads, user files)
- **Logs** (diagnostics, history)
- **Backups** (safety net)
- **Scripts / utilities** (helpers, cron tasks, maintenance)

When these are separated, your system becomes predictable and maintainable—no more “where did this file go?” nightmares.

---

#### ✅ Recommended Advanced Folder Layout

Here’s a clean, scalable layout you can use or adapt:

```
/volume1/docker/
├── compose/             # All docker-compose files
│   ├── media.yml
│   ├── downloads.yml
│   ├── tools.yml
│   ├── core.yml
│   └── apps.yml
│
├── config/              # App configuration (persistent settings)
│   ├── sonarr/
│   ├── radarr/
│   ├── prowlarr/
│   ├── overseerr/
│   ├── qbittorrent/
│   ├── sabnzbd/
│   ├── plex/
│   ├── portainer/
│   ├── traefik/
│   └── vaultwarden/
│
├── data/                # App data & libraries
│   ├── media/           # Plex/Jellyfin libraries
│   │   ├── movies/
│   │   └── tv/
│   ├── downloads/
│   │   ├── incomplete/
│   │   └── complete/
│   ├── db/              # Databases (MariaDB, Postgres, etc.)
│   └── cache/
│
├── logs/                # Centralized logs (optional but helpful)
│   ├── sonarr/
│   ├── radarr/
│   ├── traefik/
│   └── system/
│
├── backups/             # Exported backups and snapshots
│   ├── configs/
│   ├── database/
│   └── media-metadata/
│
└── scripts/             # Automation, cron jobs, maintenance scripts
    ├── update.sh
    ├── backup.sh
    └── prune.sh
```

---

#### ✅ Why This Layout Works

##### ✅ 1. Each stack has its own compose file

- Easier to maintain
- Can start/stop/update stacks independently
- Clean staging vs production setup

##### ✅ 2. All configs live in one place

- Easy backups (config ≈ your entire setup)
- No hunting through random folders
- Prevents accidental deletion

##### ✅ 3. Data is isolated from config

- Media and downloads don’t clutter config
- Databases get special attention
- Faster restores (restore config ≠ reimport media)

##### ✅ 4. Logs are centralized

- Troubleshoot issues from one place
- Keep container logs clean with rotation
- Optionally forward logs to tools like Loki or Dozzle

##### ✅ 5. Scripts automate everything

- One-click updates
- Scheduled backups
- Cleanup (prune images, clear temp files, rotate logs)

---

#### ✅ Example: Mapping Volumes in docker-compose

Here’s how your `media.yml` might map to this structure:

```yaml
services:
  sonarr:
    image: lscr.io/linuxserver/sonarr:4.0.0
    volumes:
      - /volume1/docker/config/sonarr:/config
      - /volume1/docker/data/media/tv:/tv
      - /volume1/docker/data/downloads/complete:/downloads
```

**Clean. Consistent. Human-readable.**

---

#### ✅ Pro-Level Enhancements

You can take this even further:

##### ✅ Add subfolders inside config to separate app data types

```
/config/appname/
   ├── config.json
   ├── logs/
   ├── db/
   ├── cache/
```

##### ✅ Organize data by content type

```
/data/
   ├── media/
   │   ├── movies/
   │   └── tv/
   ├── ebooks/
   └── photos/
```

#### ✅ Use symbolic links for flexible storage

If you add more volumes or SSDs, symlinks let you redirect storage **without changing compose paths.**

---

#### ✅ Benefits Over Time

This layout makes it incredibly easy to:  
✅ Add new apps  
✅ Upgrade NAS or move to a mini PC  
✅ Migrate to Proxmox, Unraid, TrueNAS  
✅ Restore from backup  
✅ See everything at a glance  
✅ Scale like a true homelab architect

---

#### 🎯 Bottom Line

**A great folder structure is “infrastructure as information.”**

It makes:

- Your docker-compose files cleaner
- Your updates safer
- Your data easier to manage
- Your home server feel like a professional system

Once you move to a layout like this, you’ll wonder how you ever lived without it.

## When to Go Beyond Synology (Scaling Your Homelab)

### When Synology Hardware Isn’t Enough

Synology NAS devices are amazing as an all-in-one storage + lightweight app platform. But eventually, many home server enthusiasts hit the wall and realize:

**“My NAS is holding me back.”**

It’s not that Synology is bad—it’s just designed first as a **storage appliance**, not a **high-performance compute server.**

Here’s how to recognize when your NAS has reached its limit, and what to do next.

---

#### ✅ Signs Your Synology Is Struggling

##### 🚨 1. High CPU usage… all the time

If Plex transcoding, Sonarr upgrades, or Docker containers regularly push CPU to 80–100%, your NAS is begging for help.

**Why?**  
Most Synology units use low-power Intel Celerons or ARM CPUs. Great for storage. Not great for heavy apps.

---

##### 🚨 2. Docker containers feel slow or laggy

Web UIs take forever to load… automation tasks stall… queries hang…  
That’s a sign the CPU and RAM are bottlenecking every container.

---

##### 🚨 3. Plex transcoding stutters or fails

If you see:

- Buffering
- “Server not powerful enough” errors
- 4K or multiple 1080p streams dropping

…your CPU/GPU can’t keep up.

---

##### 🚨 4. RAM is constantly maxed out

DSM uses a ton of memory on its own.  
Add Docker, media apps, databases, reverse proxies… you run out FAST—especially if you’re capped at 4–8GB.

---

##### 🚨 5. You avoid running new services

You *want* to self-host more stuff, but you’re afraid to stress the NAS.  
That’s a clear sign you’ve outgrown it.

---

##### 🚨 6. DSM updates scare you

When you start worrying that a DSM update might break your entire Docker stack…  
…it’s time to separate storage and compute.

---

#### ✅ Why Synology Struggles at Scale

Synology is designed for:  
✅ Reliable storage  
✅ RAID management  
✅ User-friendly interface  
✅ Basic apps (File Station, Drive, Photos)

Not for:  
❌ Heavy CPU workloads  
❌ Docker stacks with 15+ services  
❌ Databases and automation  
❌ Multiple users streaming + transcodes + downloads simultaneously  
❌ GPU acceleration (except on a few models)

---

#### ✅ The Smarter Upgrade Path: Keep Synology… Add a Real Server

The answer is **not** “sell your NAS.”

The answer is:  
👉 Let Synology do what it does best: **Storage**  
👉 Offload heavy apps to a separate **Compute Server**

This is called **separating storage and compute**—and it’s how professionals build scalable systems.

---

#### ✅ What You Can Add (Better Compute Options)

##### 💡 Option 1: Mini PC (Intel NUC, Beelink, etc.)

- Small, power-efficient
- 4–8 cores
- 16–64GB RAM
- Perfect for Docker stacks, media apps, automation

##### 💡 Option 2: Used Enterprise Server (Dell/HP/Lenovo)

- Insane power for cheap
- ECC RAM, redundant PSU
- Can be loud and power-hungry
- Great for Proxmox, VMs, Kubernetes

##### 💡 Option 3: Custom Build / Homelab Tower

- Full control (CPU, GPU, RAM)
- Add GPU for Plex transcoding
- Future-proof

##### 💡 Option 4: Virtual Machine on existing PC

- Low cost if you already have hardware
- Perfect test environment

---

#### ✅ How to Connect NAS + Server (Best Practices)

Synology = **Storage**

- Share media via NFS or SMB
- Expose volumes over network
- Let apps read/write data over LAN

Server = **Apps + Processing**

- Run Docker, VM, Kubernetes, automation
- Use Synology shares as persistent storage
- Heavy lifting done on powerful CPU/GPU hardware

**Result:**  
✅ Plex runs smooth  
✅ Sonarr, Radarr, Overseerr are instant  
✅ Fast indexing and scanning  
✅ Zero CPU spikes on NAS  
✅ NAS stays rock-solid and cool

---

#### ✅ Bonus: Your System Becomes Modular

Need more compute? Add another mini PC.  
Need more storage? Add another NAS or expansion bay.  
Need GPU power? Drop in a graphics card.  
Want high availability? Use multiple nodes.

This turns your homelab into a **real infrastructure.**

---

#### ✅ When It’s Time to Scale

You know it’s time when:  
✔ You’re hitting CPU or RAM limits regularly  
✔ Plex buffering becomes a family crisis  
✔ You can’t add new containers without slowing everything  
✔ You want true staging vs production environments  
✔ You’re excited to learn more advanced setups (reverse proxy, VMs, clustering)  
✔ You want to future-proof your stack for the next 5–10 years

---

#### 🎯 Bottom Line

**Synology is the perfect foundation—but it’s just the beginning.**

Use it for:  
✅ RAID  
✅ Backups  
✅ File storage  
✅ Snapshot replication  
✅ Data safety

Offload to bigger hardware for:  
✅ Containers  
✅ Plex transcoding  
✅ Databases  
✅ Heavy automation  
✅ Virtual machines  
✅ Future scalability

**When you treat your NAS as storage and move compute to real hardware, your home server becomes unstoppable.**

### Offloading Heavy Containers to a Mini PC or Server

Once your Docker stack grows or your Synology starts struggling, the smartest upgrade isn’t replacing your NAS—it’s **adding a dedicated compute machine** and offloading heavy containers to it.

This one move gives you:  
✅ Way more CPU power  
✅ Way more RAM  
✅ Optional GPU support  
✅ Faster performance for apps  
✅ Zero strain on your NAS  
✅ Huge boost in stability and scalability

Let’s break down how (and why) to do it properly.

---

#### ✅ Why Offload Containers at All?

Synology is *excellent* at storage.  
But most models are **terrible at running lots of apps.**

Offloading containers solves:

- High CPU usage from Sonarr/Radarr upgrades
- Plex transcoding stutter
- Slow downloads/indexing
- Slow web UIs (Overseerr, Bazarr, Calibre, etc.)
- Memory limits (DSM + Docker + containers = RAM death)
- DSM freezing or crashing under load

Offloading = **separate compute from storage** (professional architecture).

---

#### ✅ What Hardware Works Best?

Here are the most popular options (based on real homelab setups):

##### 💡 1. Mini PC (Best balance: power + efficiency)

Examples: Intel NUC, Beelink SER, MinisForum, HP EliteDesk, Lenovo Tiny

**Why it’s great:**

- 4 to 8 cores (vs 2 in many NAS units)
- 16–64GB RAM
- Low power (10–40W idle)
- Silent or very quiet
- Small footprint
- Easy to hide near NAS

Perfect for Docker + Plex + automation workloads.

---

##### 💡 2. Used Business Desktops (Budget powerhouse)

Examples: Dell OptiPlex, HP EliteDesk, Lenovo ThinkCentre

Benefits:

- Super cheap ($100–$300)
- i5/i7 CPUs with 4–8 cores
- Upgradeable RAM to 32GB+
- Often support Quick Sync / iGPU
- Easy to add SSD/NVMe

Fantastic value per dollar.

---

##### 💡 3. Homelab Server / Tower (Max power)

Examples: Custom build, rack server, gaming PC repurposed

Benefits:

- Custom CPU (Ryzen, Xeon, i5/i7/i9)
- 64GB+ RAM
- Add NVIDIA GPU for Plex transcoding
- Run VMs and Docker simultaneously
- True enterprise-level performance

Downside: higher power, louder if not optimized.

---

##### 💡 4. Virtual Machine on Existing PC

If you already have a beefy desktop running 24/7:

- Install Proxmox, VMware, VirtualBox, Hyper-V, or Docker directly
- Create a VM for containers
- Use NAS for storage mounts

**Zero new hardware needed.** Great entry step!

---

##### ✅ How to Connect Server + NAS (Storage Over LAN)

Your NAS still stores media and configs.  
Your mini PC/server only *runs* the apps.

Mount NAS storage to the server using:

- **NFS (Recommended)** – best performance, native to Linux
- SMB/CIFS – works but slower
- iSCSI – block-level, advanced users
- rsync/syncthing – optional for syncing or replicating

Your containers on the server will use the NAS shares just like local folders.

---

#### ✅ What Containers to Offload First (Biggest Gains)

Move the CPU-hungry containers first:

🔥 Plex / Jellyfin / Emby (especially transcoding)  
🔥 Radarr / Sonarr / Lidarr / Readarr (heavy library scans & updates)  
🔥 Prowlarr (indexer syncing)  
🔥 Overseerr (web UI + API requests)  
🔥 qBittorrent / SABnzbd (disk I/O + unpacking)  
🔥 Tautulli (analytics)  
🔥 Reverse proxy (Traefik / Nginx Proxy Manager)  
🔥 Anything with a database (MariaDB, Postgres, Redis)

**These apps will instantly feel faster.**

---

#### ✅ What Stays on Synology?

Things that are light or already DSM-integrated:  
✔ NAS storage  
✔ Backups (Hyper Backup, Snapshot Replication)  
✔ File Station / Drive / Photos  
✔ DNS / DHCP (optional)  
✔ Very light containers (maybe Portainer, Dozzle)

---

#### ✅ Bonus: Massive Benefits After Offloading

✅ DSM stays snappy (no more CPU spikes)  
✅ Updates no longer slow the entire server  
✅ Plex can transcode multiple streams smoothly  
✅ Docker on the mini PC is WAY faster (no DSM overhead)  
✅ You can finally add more containers without fear  
✅ You gain full control (root access, custom kernel modules, GPU passthrough, etc.)

---

#### ✅ Even Better: You Can Grow Over Time

Start small (1 mini PC).  
Later add:

- GPU box
- Dedicated DB server
- Proxmox cluster
- Secondary NAS for backup
- Load balancer / reverse proxy host

**You’re no longer locked into Synology hardware limitations.**

---

#### ✅ Migration is EASY with docker-compose

Your containers are defined in YAML.  
You can literally copy your stack to the new machine and run:

```bash
docker-compose up -d
```

Update volume paths, PUID/PGID (match new system), and done.

**This portability is your superpower.**

---

#### 🎯 Bottom Line

**Offloading heavy containers to a mini PC or server is the single biggest performance upgrade you can make.**

Your NAS becomes a rock-solid storage hub.  
Your apps fly.  
Your family stops complaining.  
Your homelab becomes modular and scalable like a real production system.

**This is how you go from “just a NAS” to a true self-hosted infrastructure.**

### Using NFS/iSCSI for Shared Storage

Once you start running containers on **both your Synology NAS and an external server or mini PC**, you need a fast, reliable way to share storage between them—especially for media libraries, downloads, and databases.

The two best options for this are **NFS** and **iSCSI**. Both let your server access storage **directly from the NAS over the network**, but they work differently and are best used in different scenarios.

Let’s break down what they are, when to use them, and how to choose the right one.

---

#### ✅ Option 1: NFS (Network File System) – Best for Most People

**NFS = network-based shared folders (Linux-native).**  
It behaves just like mounting a local directory… but the files physically live on your NAS.

##### ✅ Why NFS is awesome:

- Native to Linux (works perfectly with Docker)
- Fast and lightweight (better than SMB/CIFS)
- Easy to mount on boot via `/etc/fstab`
- Great for media, downloads, configs, backups
- Multiple clients can access the same share (read/write)

##### ✅ Perfect for:

✅ Plex (media libraries)  
✅ Sonarr/Radarr (reading & writing media)  
✅ Download clients (qBittorrent, SABnzbd)  
✅ General shared folders  
✅ Docker bind mounts

##### ✅ How to mount NFS:

On Synology:

- Control Panel → File Services → NFS → Enable
- Shared Folder → Edit → NFS Permissions

On your server:

```bash
sudo mount -t nfs 192.168.1.10:/volume1/media /mnt/media
```

Add to `/etc/fstab` for auto-mount:

```
192.168.1.10:/volume1/media /mnt/media nfs defaults 0 0
```

---

#### ✅ Option 2: iSCSI – Block-Level Storage (Act Like a Local Disk)

**iSCSI = Synology gives your server a “virtual hard drive” over the network.**  
To the server, it looks like a raw disk (e.g., /dev/sdb), not a network share.

##### ✅ Why iSCSI is powerful:

- Extremely fast for sequential reads/writes
- Acts like a local drive (you can format it ext4, xfs, etc.)
- Great for databases, VM disks, Docker volumes
- Dedicated performance (single client owns the disk)
- DSM handles RAID/data protection underneath

##### ✅ Perfect for:

✅ Databases (MariaDB, Postgres, MySQL)  
✅ Virtual machines (Proxmox, ESXi, Hyper-V)  
✅ High IOPS workloads  
✅ Persistent Docker volumes (fast I/O)

##### ⚠️ Warning:

❌ Only ONE client can use an iSCSI LUN at a time  
❌ More complex to manage than NFS  
❌ Not ideal for shared media folders  
❌ If the server crashes, filesystem recovery may be needed

---

#### ✅ NFS vs iSCSI — Quick Comparison

| Feature | NFS | iSCSI |
| --- | --- | --- |
| Type | File-level share | Block-level disk |
| Setup Difficulty | Easy | Moderate |
| Docker bind mounts | ✅ Yes | ⚠️ Need extra config |
| Multiple clients | ✅ Yes | ❌ No |
| Good for media | ✅ Yes | ❌ Not ideal |
| Good for databases | ⚠️ OK | ✅ Excellent |
| Good for VMs | ❌ No | ✅ Perfect |
| Performance | Good | Excellent |

---

#### ✅ Best Practice: Use Both (for the right jobs)

**Use NFS for:**

- `/media`
- `/downloads`
- `/config`
- General Docker bind mounts
- Plex, Sonarr, Radarr, qBittorrent, Overseerr

**Use iSCSI for:**

- Dedicated database volumes
- VM storage (Proxmox, ESXi)
- High-performance apps
- Anything that benefits from being on a “local disk”

---

#### ✅ Docker + NFS Example (clean and simple)

```yaml
services:
  sonarr:
    image: lscr.io/linuxserver/sonarr
    volumes:
      - /mnt/media/tv:/tv
      - /mnt/downloads/complete:/downloads
```

`/mnt/media` and `/mnt/downloads` are mounted from the Synology NAS using NFS—Docker doesn’t even know it’s remote.

---

#### ✅ Docker + iSCSI Example (for databases)

1. Map iSCSI LUN to server
2. Format it (ext4 or xfs)
3. Mount it (e.g., `/mnt/database`)
4. Use in docker-compose:

```yaml
services:
  mariadb:
    image: mariadb:10.11
    volumes:
      - /mnt/database/mysql:/var/lib/mysql
```

Now the database gets **native disk performance**—but the storage is still safely on the NAS (RAID + snapshots + backup).

---

#### ✅ Performance Tips

- Use **1 Gbps or 2.5 Gbps Ethernet minimum**
- If possible, run both NAS and server on a **dedicated switch or VLAN**
- For high loads, enable **Jumbo Frames (MTU 9000)** on both ends
- Use **NFSv3** (faster) or **NFSv4** (secure + locking)
- Avoid SMB for heavy workloads (it’s slower and more CPU-intensive)

---

#### ✅ Bonus: DSM Makes It Easy

Synology has built-in support for both:

- **NFS** (enable in File Services)
- **iSCSI Manager** (GUI to create LUNs/targets)

You get enterprise-level storage features with zero manual config:  
✅ RAID5/6/SHR  
✅ Snapshots  
✅ Thin provisioning  
✅ Replication  
✅ Backups

---

#### 🎯 Bottom Line

**If you move apps to a more powerful machine, don’t move your data.**  
Let Synology handle storage (it’s amazing at it).  
Mount the storage to your server with **NFS or iSCSI** and enjoy the best of both worlds.

✅ Fast  
✅ Reliable  
✅ Scalable  
✅ Professional-grade architecture

**This is exactly how large-scale systems are built—just miniaturized for your homelab.**

### Adding GPU Transcoding (Intel QuickSync, NVIDIA)

If you run **Plex, Jellyfin, or Emby**, GPU transcoding is one of the **biggest performance upgrades you can make.**  
Instead of hammering your CPU every time someone watches a video in the “wrong” format, a GPU can transcode video **10–20x faster** using way less power.

Let’s break down how to add GPU transcoding the *right* way—whether you’re on Synology or an external server.

---

#### ✅ Why GPU Transcoding Is a Game-Changer

Without a GPU:

- Plex uses CPU to transcode
- High CPU usage = buffering, stuttering
- Multiple streams = impossible
- 4K = forget it

With GPU transcoding:  
✅ 10x+ faster conversions  
✅ Smooth 1080p and even 4K  
✅ Low CPU usage  
✅ Multiple streams at once  
✅ Lower power draw  
✅ Happier family 🙂

---

#### ✅ Option 1: Intel Quick Sync (BEST for Most Users)

**Best choice** if you have:

- Intel iGPU (most 7th gen and newer)
- Synology Plus series NAS (e.g. DS920+, DS1522+, DS1621+ with certain CPUs)
- Mini PC or custom server with Intel CPU

**Why Quick Sync rocks:**

- Built into the CPU (no extra hardware)
- Excellent H.264 and H.265 support
- Super efficient
- Supported by Plex, Jellyfin, Emby
- Zero cost

**Enable it in Plex:**  
Settings → Transcoder → “Use hardware acceleration”

**Docker Requirements:**

- Pass `/dev/dri` device into the container

Example docker-compose:

```
devices:
  - /dev/dri:/dev/dri
```

That’s it! Plex/Jellyfin will detect your GPU automatically.

---

#### ✅ Option 2: NVIDIA GPU (More Power, More Formats)

Best if you:

- Want rock-solid 4K HEVC transcoding
- Run multiple simultaneous streams
- Have an older Intel CPU with weak iGPU
- Want the most flexible option

**Pros:**  
✅ Strong performance (especially HEVC/H.265)  
✅ NVENC / NVDEC supported by Plex/Jellyfin  
✅ Great for heavy multi-user servers  
✅ Works on Linux and Docker with ease

**Cons:**  
❌ Requires discrete GPU  
❌ More power usage  
❌ Requires NVIDIA Docker runtime

**Popular Cards for Plex:**

- NVIDIA GTX 1050 Ti (cheap, efficient)
- GTX 1650 (no external power, supports HEVC)
- Quadro P2000 (legendary Plex GPU – no session limits!)
- RTX 3050 / 3060 (modern, powerful)

---

#### ✅ Enabling NVIDIA in Docker (Server / Mini PC)

1. Install NVIDIA drivers on host machine
2. Install NVIDIA Docker Toolkit:

```bash
sudo apt install -y nvidia-docker2
sudo systemctl restart docker
```

1. Add runtime to docker-compose:

```
runtime: nvidia
devices:
  - /dev/nvidia0:/dev/nvidia0
  - /dev/nvidiactl:/dev/nvidiactl
  - /dev/nvidia-uvm:/dev/nvidia-uvm
environment:
  - NVIDIA_VISIBLE_DEVICES=all
  - NVIDIA_DRIVER_CAPABILITIES=compute,video,utility
```

1. Enable hardware acceleration in Plex/Jellyfin settings.

---

#### ✅ Option 3: Can Synology Use NVIDIA? (Only Some Models)

Synology only supports NVIDIA GPUs on **XS / XS+ / rackmount** models with PCIe slots.

If your model supports it:

- Install GPU into PCIe slot
- DSM → Control Panel → Hardware & Power → Enable GPU
- Confirm with `nvidia-smi` (SSH)

But **most consumer Synology NAS units (Plus series) CANNOT use discrete GPUs.**

---

#### ✅ Option 4: External Server + NAS Storage (Best of Both Worlds)

The **ultimate setup**:  
✅ Synology = storage (media, configs, backups)  
✅ Mini PC / custom server = runs Docker + GPU transcoding

Mount NAS shares via NFS/SMB/iSCSI → Plex reads files → GPU transcodes → smooth streaming

This setup gives you:  
✅ Performance  
✅ Flexibility  
✅ Expandability  
✅ True homelab power

---

#### ✅ Bonus: Avoid GPU Session Limits (Plex Tip)

Some NVIDIA GPUs limit the number of simultaneous hardware streams (e.g., 2 or 3 max).

**Solution:** Use workstation cards (Quadro P2000, P400, etc.)  
These have **no session limits.**

Or apply the “unofficial patch” (exists… but use at your own risk).

---

#### ✅ Monitoring GPU Usage

### Intel:

```bash
sudo apt install intel-gpu-tools
intel_gpu_top
```

### NVIDIA:

```
nvidia-smi
```

You’ll see active transcodes in real time!

---

#### ✅ What About Jellyfin?

Jellyfin (and Emby) fully support both Quick Sync and NVIDIA via hardware acceleration.  
Often more transparent than Plex.

---

#### ✅ 4K HDR? Extra Tip!

For 4K HDR tone mapping:

- Plex can use Intel or NVIDIA for hardware tone mapping (latest Plex Pass builds)
- NVIDIA GPUs do better HDR → SDR conversion
- Quick Sync can work, but some CPUs struggle with HDR

---

#### 🎯 Bottom Line

**If you run Plex/Jellyfin, adding GPU transcoding is the single most impactful upgrade you can make.**

✅ Intel Quick Sync = free, efficient, great for most users  
✅ NVIDIA GPU = powerhouse for 4K + multiple streams  
✅ External server + GPU + NAS storage = ultimate setup  
✅ Docker makes GPU access easy with the right runtime and volume mappings

**Result:**  
No buffering.  
No CPU spikes.  
No fan noise.  
Happy family.  
Happy server.  
Massive upgrade.

### Docker Swarm or Kubernetes (Optional Future Upgrade)

Once your self-hosted setup grows beyond a single machine and a handful of containers, you may start wondering:

**“Is it time to go beyond basic Docker and move to something more powerful… like Docker Swarm or Kubernetes?”**

The short answer: **Maybe… but don’t rush.**  
Let’s break down what these tools do, when they make sense, and how they fit into a home server or homelab setup.

---

#### ✅ First: What Problem Are You Actually Solving?

Before thinking about Swarm or Kubernetes, ask yourself if you truly need:

✅ Multi-node container clustering  
✅ Automatic container failover  
✅ Load balancing between servers  
✅ Rolling updates with zero downtime  
✅ Service replicas for high availability  
✅ Self-healing containers  
✅ Centralized secrets and config management

If these sound like problems you WANT to solve… now you’re thinking like a pro.

---

#### 🟦 Option 1: Docker Swarm (Lightweight & Easier)

**What it is:**  
Docker Swarm turns multiple machines into a **single virtual Docker host.**

**Why it’s appealing:**  
✅ Built into Docker (no extra install on Synology or servers)  
✅ Much easier than Kubernetes  
✅ Great for 2–5 nodes  
✅ Replicated services with `--replicas`  
✅ Basic load balancing (built-in)  
✅ Rolling updates built-in  
✅ Almost no learning curve if you already use docker-compose

**Swarm even supports deploying using compose files:**

```bash
docker stack deploy -c docker-compose.yml mystack
```

**Perfect if:**  
✔ You have 2+ machines (NAS, mini PC, old desktop, VPS, etc.)  
✔ You want high availability and scaling without deep complexity  
✔ You want to stay in the Docker ecosystem

---

#### 🟪 Option 2: Kubernetes (K8s) – The Big Leagues

**What it is:**  
The **industry standard** for container orchestration. Powers Netflix, Google, Shopify, and massive production systems.

**What it gives you:**  
✅ Auto-scaling  
✅ Auto-healing  
✅ Service discovery  
✅ Ingress controllers  
✅ Secrets management  
✅ Config maps  
✅ Persistent volumes  
✅ Rolling updates  
✅ Canary deployments  
✅ True cloud-native architecture

**But…**  
❌ Steep learning curve  
❌ Way more moving parts (pods, deployments, services, ingress, config maps, CRDs, operators, etc.)  
❌ YAML complexity (multiple files per service)  
❌ Best used with Proxmox or bare metal clusters  
❌ Overkill for most home servers

---

#### ✅ When Kubernetes **Makes Sense** in a Homelab

Kubernetes is worth exploring IF:

✅ You love enterprise-level tools  
✅ You want to master real-world infrastructure skills  
✅ You plan to manage 20+ containers across multiple machines  
✅ You want self-healing + rolling updates + declarative EVERYTHING  
✅ You’re building a true multi-node cluster (Proxmox, mini PCs, old servers, cloud VMs)

**K3s** (lightweight Kubernetes) is a fantastic entry point.

---

#### 🔄 Docker Swarm vs Kubernetes (Quick Comparison)

| Feature | Swarm | Kubernetes |
| --- | --- | --- |
| Setup Difficulty | Easy | Hard |
| Built into Docker | ✅ Yes | ❌ No |
| Multi-node support | ✅ Yes | ✅ Yes |
| Load balancing | ✅ Yes | ✅ Yes (with Ingress) |
| Rolling updates | ✅ Yes | ✅ Yes |
| Auto-healing | ⚠️ Limited | ✅ Advanced |
| Secrets management | ✅ Yes | ✅ Yes |
| Declarative configs | ✅ Compose | ✅ YAML files |
| Community/industry | ⚠️ Smaller | ✅ Massive |
| Overhead | Low | High |
| Best for | Small clusters | Large/complex systems |

---

#### ✅ Recommended Path (If You’re Growing)

Here’s the **natural upgrade path** for most self-hosters:

1️⃣ Single machine + Docker  
2️⃣ Docker Compose + multiple stacks  
3️⃣ Add another machine (NAS + mini PC)  
4️⃣ Shared storage (NFS/iSCSI)  
5️⃣ Reverse proxy + authentication  
6️⃣ Start using custom networks + labels  
7️⃣ Add redundancy & load balancing  
8️⃣ **Move to Docker Swarm (2–4 nodes)**  
9️⃣ If you outgrow Swarm → **Kubernetes (K3s, k0s, or full K8s)**

---

#### ✅ Why This Matters

At some point, your self-hosted setup becomes more than “just a server.” It becomes your **private cloud platform.**

When that happens, tools like Swarm or Kubernetes let you:  
✅ Scale effortlessly  
✅ Survive hardware failures  
✅ Deploy apps like a pro  
✅ Automate everything  
✅ Own your infrastructure—truly

---

#### 🎯 Bottom Line

**You do NOT need Swarm or Kubernetes to build a powerful home server.**  
But if you ever dream of:

- 24/7 uptime
- Multiple nodes
- Auto-scaling
- Zero-downtime deploys
- Enterprise-grade resiliency
- Or working in DevOps/cloud professionally…

**Then Docker Swarm is the perfect first step.**  
**Kubernetes is the ultimate endgame.** (Optional—but incredibly rewarding if you go there.)

## Conclusion

### Recap: Why Doing Docker the Right Way Matters

After all of this, you might be thinking:  
“Is it *really* worth putting in the extra effort to set up Docker properly on my Synology?”

**Yes. 1000% yes.**  
Because the difference between “it works… for now” and “this thing runs flawlessly for years” comes down to *how* you build it.

Let’s recap why doing Docker the **right** way absolutely matters.

---

#### ✅ 1. Stability > Constant Break/Fix Cycles

Bad Docker setups feel like this:

- Random outages
- Container resets after DSM updates
- Plex breaks during movie night
- Sonarr/Radarr stop importing
- “Where did my config go?!”

Good setups are:  
✅ Predictable  
✅ Boring (in a good way)  
✅ Low maintenance  
✅ Solid even after DSM updates  
✅ Trusted by everyone using them

---

#### ✅ 2. Easy Updates Instead of “Please Don’t Break…”

With a proper setup:  
✅ You use version tags (not `latest`)  
✅ You update with one simple command (`docker-compose pull && docker-compose up -d`)  
✅ You can roll back instantly  
✅ Nothing breaks unexpectedly

Updating becomes **routine—not a gamble.**

---

#### ✅ 3. Clean Folder Structure = Zero Guesswork

When configs, data, media, and compose files are logically organized:

- You know exactly where everything lives
- You avoid accidental deletion or overwriting
- You can migrate or back up easily
- You can hand off the system to someone else (or Future You) with no confusion

This is **long-term maintainability.**

---

#### ✅ 4. Proper Permissions = No More “Permission Denied”

By using PUID/PGID correctly:  
✅ Containers actually read/write files  
✅ No weird Synology ACL conflicts  
✅ No more silent failures  
✅ Download/import automation works 24/7  
✅ Everything plays nicely with DSM

This solves 90% of beginner issues.

---

#### ✅ 5. docker-compose = Superpowers

When you use compose (instead of clicking in the UI):  
✅ Your entire setup is defined in code (infrastructure-as-code)  
✅ One file = recreate entire stack  
✅ You can rebuild in minutes—even on new hardware  
✅ Share, version, backup easily  
✅ You become unstoppable

This is the **#1 skill upgrade** in self-hosting.

---

#### ✅ 6. Backups and Disaster Recovery Become EASY

Doing it right means:  
✅ You know exactly what to back up (config + compose + .env)  
✅ You can restore in minutes  
✅ You can fully test your restore process (most people *never* do this)  
✅ You will never fear losing your setup again

**Confidence > hope.**

---

#### ✅ 7. Performance and Scalability

When you build your stack with best practices:  
✅ Containers are isolated but can communicate cleanly  
✅ Resources are used efficiently  
✅ You can offload to faster hardware later  
✅ You can scale to mini PC, server, or full homelab  
✅ You’re future-proof

You’re not just setting up apps—you’re building infrastructure.

---

#### ✅ 8. Security is Baked In (Not an Afterthought)

Doing Docker right means:  
✅ No exposed ports to the open internet  
✅ VPN or reverse proxy handles access  
✅ Firewall rules are clear and minimal  
✅ Secrets stored properly  
✅ Containers don’t run as root

Sleep better at night.

---

#### ✅ 9. You Level Up From “User” to “Architect”

Anyone can click “Run” in Container Manager.  
**You are building a platform.**

When you understand how Docker actually works—networks, volumes, stacks, labels, permissions, isolation—you unlock the ability to design your own reliable, automated, private cloud.

This is not just a setup—  
**It’s a skillset.**

---

#### 🎯 The Big Picture

Doing Docker the lazy way =  
🚫 Fragile  
🚫 Stressful  
🚫 Time-wasting  
🚫 Constant band-aids

Doing Docker the right way =  
✅ Stable  
✅ Scalable  
✅ Secure  
✅ Effortless to maintain  
✅ EASY TO RESTORE  
✅ Future-ready  
✅ Actually fun to build

### Your Next Steps (Link to docker-compose advanced / media stack article)

You now understand **how to build Docker on Synology the right way**—with proper structure, permissions, docker-compose, backups, security, and performance in mind.

So what’s the smartest next move?

Simple:  
**Start turning this solid foundation into a fully automated, self-hosted media server powerhouse.**

Here’s the recommended path forward:

---

#### ✅ Step 1: Master docker-compose (Advanced Techniques)

Even if you’re already using docker-compose, the **advanced features** will take your stack from “it works” to “this is pure wizardry.”

In the next article, we’ll cover:

- Environment variable files (.env)
- Multiple compose files (modular stacks)
- Labels for reverse proxy, Watchtower, Portainer
- Healthchecks (auto-restart broken containers)
- Profiles & overrides (staging vs production)
- Automatic dependency order
- Secrets and configs (safer than env vars)
- Smart restart policies (stop infinite crash loops)

**This turns docker-compose into REAL DevOps power.**

---

#### ✅ Step 2: Build the Ultimate Media Automation Stack

Once docker-compose is dialed in, it’s time to assemble the *dream team* of self-hosted media apps:

🔥 Plex / Jellyfin / Emby (media server)  
🔥 Sonarr / Radarr / Lidarr / Readarr (media automation)  
🔥 Prowlarr (indexer manager)  
🔥 SABnzbd / qBittorrent / NZBGet (downloaders)  
🔥 Unpackerr (auto extract)  
🔥 Bazarr (subtitles)  
🔥 Overseerr (requests + user management)  
🔥 Tautulli (analytics)  
🔥 Calibre / Audiobookshelf / Readarr (ebooks)  
🔥 And more…

We’ll walk through:  
✅ The correct order to deploy everything  
✅ Folder structure for downloads/media/configs  
✅ Volume mappings done right  
✅ Network isolation for clean communication  
✅ Handling PUID/PGID across the entire stack  
✅ Real-world docker-compose example (copy + adapt)  
✅ Optional: Offload heavy apps to a mini PC/server  
✅ Optional: Add reverse proxy + SSL + domain name  
✅ Optional: Add GPU transcoding support

By the end… your server runs itself. 🎯

---

#### ✅ Step 3: Add Reverse Proxy + HTTPS + Remote Access (Safely)

Once your apps are running, you’ll want:

- Clean URLs (sonarr.yourdomain.com)
- Automatic SSL certificates
- Centralized access control
- Secure public access (VPN or Auth)

Next-level topics:  
✅ Traefik or Nginx Proxy Manager  
✅ Auto SSL with Let’s Encrypt  
✅ Zero Trust access with Authentik or Authelia  
✅ Tailscale or WireGuard for secure remote use  
✅ Central dashboard (Homer, Organizr, Heimdall)

---

#### ✅ Step 4: Implement True Backup + Restore Testing

You already know how important this is.

In the dedicated backup & restore article we’ll cover:  
✅ What to back up (not everything—just what matters)  
✅ Hyper Backup vs rsync vs Syncthing vs rclone  
✅ Versioned config backups  
✅ Database-specific backup strategies  
✅ Automated backup scripts  
✅ The **most important part**: Restore testing (with real examples)

---

#### ✅ Step 5: Scale to a Real Homelab (Optional but insanely fun)

If you want to go deeper:  
✅ Offload heavy containers to a mini PC or server  
✅ Use NFS/iSCSI to mount Synology storage  
✅ Add GPU transcoding  
✅ Deploy Docker Swarm or K3s (lightweight Kubernetes)  
✅ Build high-availability media infrastructure  
✅ Turn your home server into a private cloud

### Encourage Experimentation and Ownership

Here’s the most important mindset shift:

**This is YOUR server.**  
Your rules. Your data. Your infrastructure.  
You don’t have to ask permission. You get to create.

Don’t treat your NAS or Docker setup like a fragile toy.  
Treat it like a **sandbox for learning, experimenting, and building cool things.**

---

#### ✅ Try new containers just to see what they do

- Curious about Home Assistant? Spin it up.
- Want a personal cloud (Nextcloud, Immich, Paperless)? Try it.
- Want Grafana dashboards? Run it.
- Want to self-host YouTube (Piped, invidious, Jellyfin plugin)? Let’s go.

Every experiment = new skill.

---

#### ✅ Break things on purpose (in staging!)

Want to understand how something works?  
Change it. Tweak it. Misconfigure it. Break it… and then fix it.

**The fastest way to master Docker is to fail safely and recover confidently.**

---

#### ✅ Fork other people’s compose files and improve them

Don’t just copy-paste—**make them yours.**

- Rename services
- Add labels
- Reorganize folders
- Customize networks
- Clean them up

Suddenly you’re not just “using” Docker—you’re **designing** your stack.

---

#### ✅ Share your setup, teach others, document your journey

Nothing solidifies your knowledge like explaining it.

- Blog it
- Post it on GitHub
- Help someone in a forum or Discord
- Write notes for Future You (this alone is gold)

---

#### ✅ Own your data. Own your tools. Own your stack.

Cloud services change, break, get expensive, get sold, get shut down.  
But **your self-hosted stack is forever—because YOU control it.**

This isn’t just software.  
It’s digital independence.

---

#### 🎉 Final Thought

You didn’t just learn how to “install apps in Docker.”

You learned how to **think like a system architect.**  
How to build infrastructure that’s:  
✅ Resilient  
✅ Reproducible  
✅ Scalable  
✅ Yours

And the best part?  
**You’re just getting started.**

Keep experimenting.  
Keep building.  
Keep owning it.

**This is your home server.  
Make it legendary.** 🚀
