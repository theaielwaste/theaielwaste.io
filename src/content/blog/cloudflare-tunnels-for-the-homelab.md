---
title: "Exposing homelab services with Cloudflare Tunnels"
description: "How Cloudflare Tunnels publish a homelab hostname from the DS218+ without a port forward, and what I keep off the tunnel."
pubDate: 2026-11-01
tags:
  - Cloudflare
  - homelab
  - networking
draft: true
---

Draft for review. Hostnames and the list of published services are TODOs. Nothing below is a claim about which names are live.

`cloudflared` is part of the stack in the [homelab repository](https://github.com/theaielwaste/homelab). The résumé line is the short version: Cloudflare Tunnels and DNS, for secure external access. This note is the shape of that setup. Docker itself — networks, compose, where the container’s config lives — is in [Docker on my Synology DS218+, the way I actually run it](/blog/transform-your-synology-nas-with-docker-the-ultimate-guide/).

## What the tunnel actually does

`cloudflared` on the NAS opens outbound connections to Cloudflare. A hostname on a zone I control is attached to that tunnel in the Cloudflare dashboard. Cloudflare terminates TLS at the edge and sends the request down the tunnel to an origin URL on my side.

There is no inbound port forward. The router does not learn a public port for DSM, SSH, or a container. That is the property I care about. A tunnel is not “safer” because the dashboard looks tidy. It is safer because the NAS is not listening on the internet.

When a public hostname is added, Cloudflare creates the DNS record: a proxied CNAME at `<tunnel-id>.cfargotunnel.com`. I do not hand-write that CNAME unless the dashboard failed to. TODO: the zone those records live in. I am not putting the hostname list in this draft yet.

## Where the connector runs

On this NAS the connector is a container, which matches the homelab README. It should sit on a user-defined Docker network with any service I intend to publish, so the origin can be `http://service-name:port` instead of a LAN IP that changes or a host port I then have to firewall.

The remotely managed form is a token:

```yaml
services:
  cloudflared:
    image: cloudflare/cloudflared:latest
    container_name: cloudflared
    restart: unless-stopped
    command: tunnel run
    environment:
      TUNNEL_TOKEN: ${TUNNEL_TOKEN}
    networks:
      - TODO-network
```

TODO: the network name, and the service hostnames I actually point at. The token stays in an env file or a Synology secret, not in git. TODO: confirm the token is not committed in the homelab repo before this post is public. A locally managed tunnel uses a credentials JSON instead of `TUNNEL_TOKEN`. I should say which of the two I run, and not describe both as if I run both.

The origin URL is HTTP on the Docker network. TLS for the public name is Cloudflare’s certificate. I do not need to terminate a public certificate on the container for that to work. If I later set the zone’s SSL mode to Full (strict), the origin needs a certificate Cloudflare trusts, which is a different setup. TODO: the SSL mode the zone uses today.

## What does not go on a tunnel

These stay on the LAN. I do not publish them through the tunnel:

- DSM, on 5000/5001
- SSH
- Pi-hole’s admin UI, and Pi-hole’s DNS port
- qBittorrent’s web UI

I used Tailscale as the private path before. It's still a good option if you want a mesh. On this NAS, admin stays on the LAN, and remote HTTP is a Cloudflare Tunnel.

A media server is the usual exception people argue about, because Plex already has its own accounts. That is still a choice. TODO: which of my services, if any, have a public hostname, and which of those sit behind Cloudflare Access.

Access is the extra gate. A public hostname with no Access application is reachable by anyone who can find the name; the tunnel does not add a login of its own. For an admin UI, I would put an Access application on the hostname and require an identity I control. For something that is supposed to be open, I would not pretend the tunnel is an authentication layer.

## DNS, without inventing records

“DNS routing” on the résumé is the hostname-to-tunnel mapping above, plus whatever other records the zone needs. I am not listing them here. A record that points at the tunnel is proxied (orange-cloud). A record I create by hand to a raw IP would skip the tunnel, which is the opposite of this setup.

The Synology firewall still matters for the LAN. It does not need an inbound allow for a tunneled hostname, because that traffic arrives from `cloudflared`, not from the router’s WAN. I do not turn the firewall off to “let the tunnel work.”

Before this leaves draft:

- [ ] Name the zone, or decide not to.
- [ ] List published hostnames and their origins, or explicitly say the list stays private.
- [ ] Say token versus local credentials, and confirm the token is not in git.
- [ ] Say which hostnames use Cloudflare Access.
- [ ] Confirm the Docker network name the connector shares with those origins.
