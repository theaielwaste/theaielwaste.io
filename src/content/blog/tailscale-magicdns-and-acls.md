---
title: "Tailscale, MagicDNS, and ACLs for the homelab"
description: "How I think about Tailscale on the homelab: MagicDNS names, ACLs instead of a flat allow-all, and reaching the DS218+ without a port forward."
pubDate: 2026-12-03
tags:
  - Tailscale
  - homelab
  - networking
draft: true
---

Draft for review. The policy below is a template. It is not the live tailnet policy.

Tailscale is the mesh in front of the homelab. The [homelab repository](https://github.com/theaielwaste/homelab) lists the devices on it: macOS, Windows, Linux, iOS, and the Synology DS218+. MagicDNS and device ACLs are the two features I actually rely on. The NAS and its containers stay reachable from those machines, and SSH is not forwarded from the router.

## MagicDNS

MagicDNS is a toggle in the Tailscale admin console, under DNS. Once it is on, a device is a name instead of a `100.x` address. From a machine on the tailnet I can SSH to the NAS by that name, and I can bookmark a container UI the same way, as long as the port is one the ACL allows.

The name has two parts I still need to write down here:

- TODO: the MagicDNS hostname of the DS218+.
- TODO: the tailnet DNS name (`something.ts.net`).

I am not publishing either until I decide they belong in a public note. Both are enough for someone on the internet to know what to look for if they ever land on the tailnet.

Pi-hole also runs on this NAS. Pointing Tailscale’s DNS at Pi-hole is a separate decision: the admin console can override local DNS and send tailnet clients at the Pi-hole IP. TODO: whether I do that, or whether MagicDNS and Pi-hole stay independent. I do not publish Pi-hole through Cloudflare. It is a resolver for networks I trust, not a public service.

## ACLs

A new personal tailnet is often wide open: members can reach members. That is a reasonable default for a laptop and a phone. It is a weak default once the NAS is on the same tailnet and a container is listening on a port I would not want every future device to open.

Tailscale’s policy file is in the admin console. The current form is `grants`. The older `acls` key still works. I should match whichever one the console is already showing me, not mix in a syntax the editor is not using.

This is a shape, not my policy. Every TODO stays a TODO until I replace it on purpose.

```json
{
  "tagOwners": {
    "tag:nas": ["autogroup:admin"]
  },
  "grants": [
    {
      "src": ["TODO-my-user"],
      "dst": ["tag:nas"],
      "ip": ["TODO-ssh-port", "TODO-service-ports"]
    }
  ]
}
```

What that is trying to say:

- The NAS is tagged, so the rule targets a role instead of one hostname I might rename.
- `src` is me, not `autogroup:member`, unless I have decided every device I own should reach those ports.
- `ip` is the short list of ports I actually use. SSH, and the container UIs I use from a laptop. Not “all ports.”

Tagging a Synology means the node is tagged in the Tailscale admin console (or via an auth key that applies the tag). TODO: the tag I use, if I use one, and the user identity `src` should name.

The older equivalent, if the console still shows `acls`, looks like this. Same intent.

```json
{
  "acls": [
    {
      "action": "accept",
      "src": ["TODO-my-user"],
      "dst": ["tag:nas:TODO-ssh-port"]
    }
  ]
}
```

I will not paste the real policy into this post without reading it again. A public ACL can reveal more than a hostname: who the user is, which ports are open, and which tags exist.

## How the NAS joins

Tailscale publishes a package for DSM, and `cloudflared` is already a container, so it is easy to assume Tailscale is a container too. TODO: say which one the DS218+ actually runs. The homelab README says the NAS is on the mesh. It does not say package versus container. I should write the one I use and delete the other from my head, not from this draft until I check.

Subnet routing is a different feature. I do not need it for “my laptop reaches the NAS.” I need it only if a device that is not running Tailscale has to be reached through the NAS. TODO: I am not claiming I advertise a subnet route.

## What this is for

The point of the mesh is that management stays off the public internet. DSM and SSH are reached over Tailscale (or from the LAN), not through a port forward. Cloudflare Tunnels, when I use them, are for a specific hostname and a specific service, not for the admin plane.

Before this leaves draft:

- [ ] Fill in the MagicDNS name only if it should be public.
- [ ] Replace the example grant with a redacted description, or with the real policy if I am comfortable publishing it.
- [ ] State package versus container for Tailscale on the DS218+.
- [ ] State whether tailnet DNS points at Pi-hole.
