---
title: "Locking down SSH on the DS218+"
description: "Key-based SSH on DSM, no port forward, and a firewall rule that allows the SSH port from a single address."
pubDate: 2026-10-16
tags:
  - Synology
  - security
  - homelab
draft: true
---

Draft for review. The account name, the port, and the single allowed address are TODOs. Synology’s own key-pair steps are the source for the key setup; the password-disable step is the part DSM does not put in the GUI, and it needs a re-check after updates.

I use SSH on the DS218+ for the things the Docker guide assumes: compose, permissions, and looking at a container when the GUI is the long way around. The lock is three controls, in this order.

1. SSH is not reachable from the internet.
2. The DSM firewall allows that port from one address.
3. After a key works, password login is turned off.

Changing the port number is optional and is not one of the three. A scanner does not care that 22 moved.

## No port forward

The router does not forward 22, or whatever port SSH is moved to. I reach the NAS from the LAN, from WSL on the desktop. Remote HTTP, when I publish a service, is a Cloudflare Tunnel. I used Tailscale for reachability before. It is a solid alternative for a mesh, and it is not how this NAS is reached now.

If a port forward for SSH exists from an older setup, delete it before spending time on keys. A key-only daemon that is still published on the WAN is a smaller problem than a passworded one, and it is still the wrong place for this service.

## Keys, the way DSM documents them

Synology’s article [“How do I sign in to DSM with key pairs via SSH?”](https://kb.synology.com/en-us/DSM/tutorial/How_to_log_in_to_DSM_with_key_pairs_as_admin_or_root_permission_via_SSH_on_computers) applies to DSM 6.2.4 and newer, which covers a DS218+ on DSM 7. The parts I follow:

- SSH is enabled only at **Control Panel → Terminal & SNMP**. Telnet stays off. Synology’s own help text treats SSH as something you turn on because you need it.
- **Control Panel → User & Group → Advanced → User Home** is enabled, so an admin has a `home` share. The `homes` share keeps its default permissions. Non-admin users do not get access to it.
- I log in as a user in the local administrators group. I do not make a habit of SSH as `root`. If a command needs root, that is `sudo -i` after I am already in, which is what DSM’s terminal help describes.
- The public key lands in `~/.ssh/authorized_keys` for that admin user.

On the client:

```bash
ssh-keygen -t ed25519 -C "TODO-a-label-for-this-key"
```

Synology’s article demonstrates an RSA key. Current OpenSSH on DSM 7 accepts ed25519. TODO: if this DSM build rejects the key, follow the KB and use RSA instead of arguing with it. The private key gets a passphrase. The public key is the only file that goes to the NAS.

Then, once, with the password, from a machine that can already reach SSH:

```bash
mkdir -p ~/.ssh
chmod 700 ~/.ssh
# public key already uploaded into home, or pasted:
cat ~/id_ed25519.pub >> ~/.ssh/authorized_keys
chmod 600 ~/.ssh/authorized_keys
```

The KB’s admin path uses `cat id_rsa.pub >> authorized_keys` and does not dwell on `chmod`. I still set `700` and `600`, because a group-readable `authorized_keys` is a common reason the key is ignored and the password prompt comes back. TODO: my admin username. It is not printed here.

Open a second terminal and confirm the key works before changing anything else:

```bash
ssh -i ~/.ssh/id_ed25519 TODO-admin@TODO-nas-name
```

The DSM webpage is the recovery path if this test fails. Do not close the working session.

## Password login off, with a caveat

DSM has no checkbox for “keys only.” The change is in `/etc/ssh/sshd_config`:

```
PasswordAuthentication no
```

Copy the file aside first (`sudo cp /etc/ssh/sshd_config /etc/ssh/sshd_config.bak`). Then toggle SSH off and on in **Control Panel → Terminal & SNMP** so `sshd` reloads. From a third terminal, a password attempt should fail with `Permission denied (publickey)`.

Caveat, and the reason this stays a draft until I have checked it on my DSM version: DSM has a history of regenerating or partly ignoring `sshd_config` across updates. TODO: the DSM version I verified, and a note to re-test password login after the next update. If an update turns passwords back on, the firewall rule and the missing port forward are what still hold.

I am not documenting a root-login setup. The KB has a root section. I do not need it for compose.

## Firewall: one source address

**Control Panel → Security → Firewall.** Turn the firewall on if it is not. Synology evaluates rules from the top and stops at the first match, so order is the whole feature.

For the SSH port:

1. Allow that port from one source IP.
2. Deny that port from everything else, or rely on a final deny, depending on how the rest of the policy is written.

The source I want is stable. A home public IP changes, so the allow rule is the desktop's LAN address, not a public one. TODO: keep that address in a private note, not in this post. If the desktop uses DHCP, reserve it. Do not write the real address into git. Use a placeholder like `192.168.x.x` if an example is required.

Do this while a DSM session is already open. A deny rule that also catches TCP 5001 will lock the browser out of DSM, and SSH will not save you if the key path is the thing you are in the middle of changing. Allow the DSM HTTPS port from the networks you still use before you tighten SSH. TODO: confirm that allow is in place on my policy.

Auto Block (failed-login blocking) is a DSM extra. It is not a substitute for any of the three controls.

Before this leaves draft:

- [ ] Confirm there is no SSH port forward on the router.
- [ ] Record the admin user, the key type that this DSM accepted, and the SSH port.
- [ ] Record the single firewall source address.
- [ ] Re-test `PasswordAuthentication no` and write down the DSM version.
- [ ] Confirm DSM is still reachable from a known network after the firewall change.
