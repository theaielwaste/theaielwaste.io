---
title: "Scripting macOS defaults and Windows Registry tweaks for a fresh machine setup"
description: "Stub. Registry tweaks and macOS defaults for a new machine. The actual keys and domains aren't written down yet."
pubDate: 2026-11-08
tags:
  - automation
  - macOS
  - Windows
draft: true
---

Stub. I've scripted a fresh machine before: Windows Registry settings, and macOS `defaults` for plist preferences. This page doesn't list the keys. I don't have them in this repo, and I'm not going to reconstruct them from memory.

## What I want this post to cover

- What I actually change on a new Windows box, and why. The reason matters more than a dump of keys.
- The same for a Mac: which `defaults` domains, and what I was trying to stop clicking.
- How the script is run. Once, by hand, after I read it. A bad registry write is a bad day.
- What I leave alone. If I don't understand a key, it doesn't go in the script.

## TODO before I publish this

- TODO: paste the real registry paths and `defaults` commands from the script. No guessed keys, no guessed domains.
- TODO: say which Windows versions and macOS versions I actually ran them on.
- TODO: is the script in git? If it's private, say that. Don't link a repo that doesn't exist.
- TODO: what I check after it runs, so I know the machine is still bootable.
- TODO: this might sit next to the zsh stub. They're both "new shell, new machine." Don't merge them until the scripts are real.
