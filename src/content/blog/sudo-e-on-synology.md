---
title: "Editing root-owned files on Synology without breaking permissions (sudo -e)"
description: "On the DS218+, sudo nvim can hand a file to root. sudo -e edits it and puts the original owner and mode back. sudoedit itself is not on DSM."
pubDate: 2026-12-03
tags:
  - Synology
  - permissions
  - homelab
draft: true
---

Draft for review. Paths below are this NAS. `id` on another box will not match.

DSM 7.2 on the DS218+. The compose file is `/volume1/docker/appdata/docker-compose.yml`. `.env` has `DOCKERCONFDIR=/volume1/docker/appdata`, `PUID=1027`, `PGID=65536`, `TZ=America/Chicago`. The files under `/volume1/docker` and `/volume1/data` are owned `dockerlimited:dockergroup`. Container Manager runs the project from that compose file. I edit the file over SSH.

## What `sudo nvim` does to the file

The containers run as `1027:65536`. If I open the compose file with `sudo nvim`, the editor is root. On the way out, the file is often owned by root, or the mode is no longer what it was. The next container start is then a permission problem, not a YAML problem.

The fix I used was a hammer. After every edit:

```bash
sudo chown -R dockerlimited:dockergroup /volume1/data /volume1/docker
sudo chmod -R a=,a+rX,u+w,g+w /volume1/data /volume1/docker
```

`a=` clears the mode. `a+rX` puts read back, and execute only on directories. `u+w,g+w` gives write to the owner and the group. It works. It also rewrites every file under both shares because one compose file got saved wrong. That is not an edit. That is a repair, and I was running it as the save step.

## `sudoedit` is not there. `sudo -e` is.

```bash
sudoedit /volume1/docker/appdata/docker-compose.yml
```

DSM says `sudoedit: command not found`. The binary is not shipped. The flag on `sudo` is:

```bash
SUDO_EDITOR=nvim sudo -e /volume1/docker/appdata/docker-compose.yml
```

`sudo -e` copies the file, opens that copy as me in nvim, and writes the result back onto the original path. Owner and mode stay `dockerlimited:dockergroup` and whatever mode the file already had. I check with `ls -l` before and after the first time I trust it. The owner field should not say `root`.

nvim will still throw that away if it saves by renaming a temp file into place. The new inode is owned by whoever saved it. Tell nvim to write over the existing file:

```vim
set backupcopy=yes
```

In Lua:

```lua
vim.opt.backupcopy = "yes"
```

That keeps the owner and the mode on an in-place write. Without it, `sudo -e` did its job and nvim undid it on save.

If `SUDO_EDITOR` is unset, sudo falls through to `VISUAL`, then `EDITOR`, then vi. I set the editor in the command so I am not guessing.

Alias, in `~/.bashrc` on the account I SSH in as:

```bash
alias sudoedit='SUDO_EDITOR=nvim sudo -e'
```

Then:

```bash
sudoedit /volume1/docker/appdata/docker-compose.yml
```

Open a new shell or `source ~/.bashrc` before expecting the alias to exist. Alias expansion does not happen in scripts. The long form is the one I put in anything but an interactive shell.

## If I don't want sudo for the edit at all

The files are group-writable (`g+w`) and the group is `dockergroup`. If the SSH user is in `dockergroup`, I can open a group-writable file with nvim and no sudo. DSM: **Control Panel → User & Group → the group → edit members**, or `synogroup` if I am already on the CLI. Log out of SSH and back in so the group list refreshes. `id` should show `dockergroup` before I trust it.

That group is `dockergroup`, not `docker`. The `docker` group can talk to `/var/run/docker.sock`, which is root. I am not putting my login there just so I can edit a compose file.

That only covers files the group can already write. A root-owned `644` file is still not mine to save. `sudo -e` is the path for those. The group is the path for the files that are already `664` and `dockerlimited:dockergroup`.

## Creating a file as dockerlimited, not as root

`sudo nvim newfile` creates it as root. I don't do that.

Empty file, owner and mode set in one step:

```bash
sudo install -o dockerlimited -g dockergroup -m 664 /dev/null /volume1/docker/appdata/some-file.env
```

Directory:

```bash
sudo install -d -o dockerlimited -g dockergroup -m 775 /volume1/docker/appdata/some-app
```

Write contents as that user, not as root:

```bash
printf '%s\n' 'TZ=America/Chicago' | sudo -u dockerlimited tee /volume1/docker/appdata/some-file.env >/dev/null
```

`tee` without `-a` replaces the file. I only use it when I mean to overwrite.

Then:

```bash
ls -l /volume1/docker/appdata/some-file.env
ls -ld /volume1/docker/appdata/some-app
```

I want `dockerlimited dockergroup`, mode `664` on the file and `775` on the directory. If `ls` says `root`, the command was wrong and I fix that one path. I do not chown the whole volume.

## When the recursive chown is actually the tool

Something ran as root and scattered root-owned files through a share. A restore landed with the wrong owner. That is a repair. Then, and only then:

```bash
sudo chown -R dockerlimited:dockergroup /volume1/docker
sudo chown -R dockerlimited:dockergroup /volume1/data
```

I still don't point `chown -R` at `/volume1`. And I don't follow it with `chmod -R` across both shares unless the modes themselves are wrong. One bad save is a `sudo -e` problem. A tree full of root-owned files is the recursive fix.

## If this DSM refuses `sudo -e`

I have seen DSM builds where `sudo` is picky about flags. If `sudo -e` comes back as an error instead of an editor, I stop trying to alias it and I use the group. Account in `dockergroup`, files `664` `dockerlimited:dockergroup`, edit with nvim and no sudo. New files still go through `sudo install -o dockerlimited -g dockergroup`, because create-as-root is the bug I am avoiding either way.
