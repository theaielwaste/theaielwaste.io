---
title: "Hardening SSH on Synology DSM 7.2"
description: "Key login from WSL, why DSM's sshd wants ChallengeResponseAuthentication, and a firewall that allows one desktop then denies SSH. Check the config before you restart sshd, and keep a second session open."
pubDate: 2026-10-11
tags:
  - Synology
  - SSH
  - homelab
draft: true
---

Draft. The desktop address and the DSM username stay out of this file. Commands below say `USER` and `NAS_IP` on purpose.

DSM 7.2 on the DS218+. I administer it over SSH from WSL on the desktop, on the LAN. The home router does not forward port 22. Remote HTTP, for the services I publish, is a Cloudflare Tunnel. I used Tailscale for reachability before. It is a solid alternative if you want a mesh. It is not how I reach this NAS now.

The homelab repo has the longer checklist and `scripts/reapply-sshd-hardening.sh`. Cloning that repo does not change the NAS. This note is the time the lockout almost happened, and the order that avoided it.

## Symptoms

Password login was still on. A key I had generated in WSL was ignored. After I edited `sshd_config` the first time, `sshd` would not start cleanly, and the error named a keyword this DSM build does not know. The firewall page was a separate trap: one rule in the wrong order, and the session I was using was the one the new rule denied.

## Cause

Three separate things, and I had treated them as one.

The key is ignored when `~/.ssh` is not mode `700`, `authorized_keys` is not mode `600`, or the home directory is group-writable. OpenSSH skips the file. It does not print a friendly reason in the client. It just asks for a password.

DSM 7.2’s OpenSSH accepts `ChallengeResponseAuthentication`. It does not accept `KbdInteractiveAuthentication`. That second name is what current OpenSSH docs call the same idea. Putting it in this `sshd_config` makes `sshd -t` fail. A failed test is the good outcome. Restarting `sshd` on a file that does not parse is how you lose the daemon.

The DSM firewall is first match wins. The default for traffic that matches nothing is allow. An “allow SSH from the desktop, then deny SSH from everyone” pair only works in that order. A deny written above the allow drops the desktop too. Leaving the default policy on allow is what keeps DSM, SMB, and the container ports working. The SSH deny is the restriction. A deny-all default is a different, broader change, and I did not make it.

## Fix

Keep two sessions the whole time. One SSH session that already works. One DSM browser session. Do the test login in a third window. Do not close the first two until the third has a shell and you have run a command.

On WSL, make an ed25519 key. This does not disable passwords yet.

```bash
ssh-keygen -t ed25519 -a 100 -f ~/.ssh/id_ed25519 -C "wsl-to-ds218"
```

Install the public key as the DSM user, not as root. `ssh-copy-id` is the short version. The manual version is the same files.

```bash
ssh-copy-id -i ~/.ssh/id_ed25519.pub USER@NAS_IP
```

```bash
ssh USER@NAS_IP 'mkdir -p ~/.ssh && chmod 700 ~/.ssh'
cat ~/.ssh/id_ed25519.pub | ssh USER@NAS_IP 'cat >> ~/.ssh/authorized_keys && chmod 600 ~/.ssh/authorized_keys'
```

On the NAS, as that user, the home directory must not be group-writable. `~/.ssh` is `700`. `authorized_keys` is `600`. Both are owned by the DSM user.

```bash
chmod go-w ~
chmod 700 ~/.ssh
chmod 600 ~/.ssh/authorized_keys
ls -ld ~ ~/.ssh ~/.ssh/authorized_keys
```

Prove the key in a new window before you touch `sshd_config`:

```bash
ssh -o PreferredAuthentications=publickey -o PasswordAuthentication=no USER@NAS_IP
```

If that shell doesn't open, stop. Passwords are still the way back in. TODO: the DSM username, in a private note. TODO: which log this DSM build writes SSH failures to. I'm not publishing the desktop's real address. If I need an example it's `192.168.x.x`, and the real value stays off git. Reserve that address if the desktop uses DHCP.

Edit the live config with `sudo -e`, not an editor running as root against the real file. Then test. Do not add `KbdInteractiveAuthentication`.

```bash
sudo -e /etc/ssh/sshd_config
sudo /usr/bin/sshd -t
```

Set these, and leave any `KbdInteractiveAuthentication` line out:

| Directive | Value |
| --- | --- |
| `PubkeyAuthentication` | `yes` |
| `PasswordAuthentication` | `no` |
| `ChallengeResponseAuthentication` | `no` |
| `PermitRootLogin` | `no` |

`sshd -t` has to exit clean before anything restarts `sshd`. The homelab script runs that test and puts the previous file back if the test fails. Restart only after the test passes, and only while the other session is still open:

```bash
sudo /usr/bin/sshd -t && sudo systemctl restart sshd
```

DSM does not always expose an `sshd` systemd unit. The script falls back to `synosystemctl restart sshd` when `systemctl cat sshd` fails. Use the one that exists on this box. TODO: confirm which unit this build actually has, and write that here.

From the third window, again:

```bash
ssh -o PreferredAuthentications=publickey -o PasswordAuthentication=no USER@NAS_IP
```

A normal `ssh USER@NAS_IP` should no longer offer a password. The sessions you already had stay up across the restart. That is why they were open.

The firewall is a DSM page, changed from the browser session, with SSH still up.

**Control Panel → Security → Firewall.** Profile: all interfaces. Order:

1. Allow SSH (TCP, the SSH port) from the desktop’s LAN address.
2. Deny SSH from all.
3. Leave the default policy at allow, so everything that is not SSH still matches the default.

Unmatched traffic is allowed. Do not flip the profile to deny-all to “finish” the SSH change. Apply, and confirm the session you already have still works. From a second device, SSH should be refused, and DSM should still answer.

TODO: the allow-rule address, in a private note, not here. A rule for `192.168.x.x` won't match some other address that same desktop might use later. I'm not putting a Tailscale address in this rule. I don't reach the NAS that way anymore.

## What I still need to write down

- TODO: DSM user, SSH port if it is not 22, and the desktop address. None of those belong in git.
- TODO: which of `systemctl` or `synosystemctl` restarted `sshd` on this build.
- TODO: the log file this build uses when a key is refused.
