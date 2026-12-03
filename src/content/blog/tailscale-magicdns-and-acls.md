---
title: "Tailscale, MagicDNS, and ACLs for the homelab"
description: "A past Tailscale setup. I don't run it on the homelab now. Remote HTTP is a Cloudflare Tunnel. Kept as a draft, in case a mesh is what you want."
pubDate: 2026-12-03
tags:
  - Tailscale
  - homelab
  - networking
draft: true
---

Draft. This isn't how the homelab works now.

I used Tailscale here for a while. I don't run it anymore. Remote HTTP is a Cloudflare Tunnel, and I SSH from the LAN. Tailscale is still a good mesh if that's what you want. The notes below are the old setup. The policy is a template, not a live tailnet.

The [homelab repository](https://github.com/theaielwaste/homelab) still talks about Tailscale like it's current. That README is behind this site. TODO: update the homelab repo so they match.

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

When I used this, DSM and SSH stayed off a port forward. That part is still true, but the path is the LAN now, and remote HTTP is a Cloudflare Tunnel. This draft is the mesh option, not the diagram on the projects page.

Before this leaves draft:

- [ ] Fill in the MagicDNS name only if it should be public.
- [ ] Replace the example grant with a redacted description, or with the real policy if I am comfortable publishing it.
- [ ] State package versus container for Tailscale on the DS218+.
- [ ] State whether tailnet DNS points at Pi-hole.
