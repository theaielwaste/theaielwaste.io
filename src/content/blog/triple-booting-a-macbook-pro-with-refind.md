---
title: "Triple-booting a MacBook Pro with macOS, Windows, and Arch using rEFInd"
description: "Draft. Around 2012–2013 I put macOS, Windows, and Arch on a MacBook Pro 15-inch, Early 2011, with a rEFInd menu that showed up on its own."
pubDate: 2026-11-10
tags:
  - macOS
  - Windows
  - Arch Linux
  - rEFInd
  - EFI
draft: true
---

Around 2012 or 2013 I triple-booted a MacBook Pro 15-inch, Early 2011, Core i7 2.3 GHz (Unibody, Thunderbolt): macOS, Windows, and Arch Linux, with rEFInd as the menu. A lot of it was trial and error. This draft is the part I can stand behind. The partition map, the theme, and the recovery steps are not written down here.

## Why I did it

I wanted the three systems on the laptop I already carried. macOS for the Mac, Windows for what wouldn't run on it, Arch because I wanted a Linux install I had put together myself. One machine, and a choice at boot.

## What the firmware is actually doing

That MacBook Pro boots through 64-bit EFI. The firmware looks for a small FAT partition, the EFI System Partition, and runs an EFI program off it. That program is the bootloader.

macOS, Windows, and Arch each bring their own. macOS has its boot file. Windows has Windows Boot Manager. A normal Arch install puts something like GRUB on that same partition. They are all just programs the firmware can start.

rEFInd is a boot manager. It runs before any of those operating systems. It scans for the loaders it can find, draws a menu, and hands off to the one you pick. It does not finish booting Linux or Windows itself. The loader you chose does that.

A Mac's own picker is the Option key. That menu exists only while you hold the key. If rEFInd is the EFI program the firmware launches, its menu is just there, every time, and you don't hold anything.

A theme is a folder of icons, a banner, and a small config that rEFInd reads. Point it at that folder and the menu is graphical.

## The order mattered

The three installers share that one boot partition, and each of them may decide it should be the thing that starts next. Run them in the wrong order and the menu you just set up is gone, or the Mac goes straight into one OS and the other two look missing. Getting them to live together meant a specific sequence. I don't have that sequence written down, so I'm not going to reconstruct it.

TODO: the order I actually used. Which installer ran first, second, and third.

TODO: partition layout and sizes. Don't guess.

TODO: whether Windows went on through Boot Camp or a manual install. I haven't written that down.

## Bricking the boot partition

It didn't take much. That partition is shared and it is small. An installer, or a bootloader that lands in the wrong place, can leave the firmware with nothing it can start. The operating systems can still be on the disk. The machine just has no way to reach them.

I did that, more than once, and I got the machine back. The how is a blank until I have the note in front of me.

TODO: how I recovered. What I booted from, and what I put back on the boot partition.

TODO: what the broken boot looked like. I'm not going to invent the screen.

## The menu that showed up by itself

Getting three systems onto the disk was the long part. The hard part was the menu. I wanted rEFInd, themed, graphical, and on screen at every boot on its own. No key combination.

That is a firmware setting plus a theme. The firmware has to launch rEFInd instead of jumping straight into macOS. The theme is the folder of icons and a banner. Once both were in place, I could pick macOS, Windows, or Arch from a menu that was already waiting.

TODO: the theme's name, and where I got it.

TODO: the refind.conf lines I actually changed. I'm not writing them from memory.

TODO: how I set rEFInd as the boot entry that ran every time. The command stays out until I have it.

## Where it landed

It worked. Every boot offered the three operating systems from a graphical menu. A lot of broken boots came first.

The short version is on the projects page. This stays a draft until those TODOs are filled in from notes.
