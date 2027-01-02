---
title: "ShareKeeper mounts my NAS shares without opening Finder"
description: "I replaced five macOS Login Items with a Hammerspoon 2 script that mounts my NAS shares quietly, then turned it into a Spoon with a menu bar view of each drive."
pubDate: 2027-01-02
tags:
  - Hammerspoon
  - macOS
  - Synology
  - automation
draft: false
---

After I installed [Hammerspoon 2](https://www.hammerspoon.org/2) alongside the original Hammerspoon, one of the first things I wanted to fix was my NAS mounts. I had five SMB shares in macOS Login Items. Every time I rebooted, macOS opened a Finder window for each one.

Hammerspoon already had a Lua module that mounted two of those shares in the background using the password saved in the macOS Keychain. Hammerspoon 2 uses JavaScript, and there was no importer for my old config, so that module was rewritten in JavaScript and expanded to all five shares. Then I removed the shares from Login Items and turned off the old module. As a test, one share was unmounted. It came back on its own, and no Finder window opened.

## From a menu bar label to drive groups

The first version put the word NAS in the menu bar next to the number of connected shares. I swapped that for a drive icon and added free and total space for each share. Three of my shares are on the same drive, though, and the other two are USB drives, so that repeated the same disk information.

My first idea was to mount the NAS itself as a single volume. SMB doesn't work that way. Each shared folder is its own mount, even when several of them live on the same drive. Grouping them in the menu did what I actually wanted. Now each drive has a header with its free and total space, and the shares underneath it show their mount paths. Click a connected share and it opens in Finder.

Later that morning, while moving my other Spoons over to Hammerspoon 2, I decided to turn this into a Spoon too. The server, username, share list, and drive labels moved out of the code and into settings. That became [ShareKeeper](https://github.com/theaielwaste/ShareKeeper.spoon), which I published on GitHub under the MIT license, like my earlier [DockFollow](https://github.com/theaielwaste/DockFollow.spoon). It's now the version running on my Mac.

## Install

First, connect to one of your shares in Finder with **Go → Connect to Server** and save the password in the Keychain. ShareKeeper asks macOS to mount shares with `mount volume`. macOS handles the credentials, and ShareKeeper never reads or stores passwords.

Then copy the repository to `~/.config/Hammerspoon2/Spoons/ShareKeeper/` and add this to `~/.config/Hammerspoon2/init.js`, using your own server and shares:

```js
const ShareKeeper = hs.spoons.load("ShareKeeper")
ShareKeeper.start({
  host: "nas",
  localFallback: true,              // also try nas.local when checking the SMB port
  username: "alice",
  shares: ["documents", "media", "backup"],
  driveGroups: [
    { label: "Archive", shares: ["backup"] }
  ],
  driveLabels: {
    documents: "Main storage"
  },
  homeDetection: {
    enabled: true,
    routerPattern: "^10[.]0[.]0[.][0-9]+$",
    autoEnroll: true
  },
  icon: "externaldrive.connected.to.line.below",
  showSizes: true,
  intervals: {
    allMounted: 120,
    check: 60
  }
})
```

## How it behaves

ShareKeeper groups shares by comparing their disk usage. If two shares report the same usage, it puts them on the same drive. The `driveGroups` setting overrides that for any shares you list, and `driveLabels` lets you rename a drive.

By default it only mounts on your home network. Connect all your configured shares in Finder while you're home, and it remembers that router by its IP address and hardware address. If you change routers, call `ShareKeeper.forgetHomeRouter()` and do that again. You can also set `homeDetection` to `{ enabled: false }` to mount on any network.

It checks the shares again when the Mac wakes up or the network changes. Failed mounts are retried with longer waits each time. After three consecutive failures, it stops retrying until you choose **Retry now** from the menu. The same menu can pause and resume automatic mounting. The rest of the settings are in the [README](https://github.com/theaielwaste/ShareKeeper.spoon#readme).
