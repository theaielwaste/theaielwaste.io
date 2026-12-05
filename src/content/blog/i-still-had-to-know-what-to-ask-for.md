---
title: "I still had to know what to ask for"
description: "I bought ddifm.io, set up email, and expanded the tutor with new language modules. AI did a lot of the clicking, but I still had to understand DNS, git, and email records to catch the mistakes."
pubDate: 2026-12-05
tags:
  - dont-do-it-for-me
  - Neovim
  - git
draft: false
---

I bought a short name for the project: [ddifm.io](https://ddifm.io). I put it on Cloudflare and set a 301 so the address goes to the [GitHub repo](https://github.com/theaielwaste/dont-do-it-for-me).

I did not really know the difference between nameservers and DNS records when I started. Nameservers are who is in charge of the domain's DNS. The records are the actual answers: where the site goes, where mail goes, the verification text. You change the nameservers at the registrar, then you add the records at the new host. For me that's Porkbun and Cloudflare.

The nameserver save on Porkbun didn't take the first time. I had to do it again. After that, the records in Cloudflare started to matter.

Then I wanted a real address on that domain, abell@ddifm.io, through iCloud+. That meant MX, SPF, DKIM, and an apple-domain TXT record so Apple would believe I owned it. While I was in there I found out theaielwaste.io was already set up on iCloud+. There was also an old Porkbun SPF entry leftover, so I cleaned that up.

I linked the two sites to each other, put the same terminal mark I use on GitHub on the site as the favicon, and added ddifm.io to my profiles. I also dropped a demo GIF into the README, so you can see the tutor hinting at a command instead of handing it over.

The last note was the logo, the newsletter, and getting the site into Search Console. This is the other half of that stretch of work.

dont-do-it-for-me started as a Neovim and git tutor. I still think those are the right core, because that's what I'm learning. But the same idea works for other tools: don't do the step for me, teach me the step.

So I expanded it. There are full modules now for Shell (bash, zsh, and fish, including WSL), PowerShell (including the Windows registry), Python, and Lua. The Lua one covers Neovim config, which is how kickstart.nvim is written, so that one is personal.

I also scaffolded 11 more: JavaScript and TypeScript, AppleScript, SQL, Java, C#, HTML and CSS, Rust, Swift and Objective-C, AutoHotkey, Dart, and Kotlin. Those are not finished lessons. They're a starting shape, and each one has a [good first issue](https://github.com/theaielwaste/dont-do-it-for-me/issues?q=label%3A%22good+first+issue%22) on GitHub so someone else can help build it out. I know those tools at different levels. Some I use. Some I barely know. That's fine. The framework is the part I can offer, and the rest can be a group effort.

I also needed a place to see the work without scrolling a chat. I thought about Slack, then dropped it. Slack is fine for talking. Tasks get buried. I picked Linear instead. It has a board I can actually look at, there's an iPhone app, and I set up two-way sync with GitHub so an issue stays in the same state on both sides.

AI did a lot of the clicking that day. The Cloudflare screens, the DNS records, the repo changes, the deploys. I directed it. That is not the same as understanding it. I still had to know what a nameserver is, what an MX record is for, what a 301 does, and what a git commit is about to change. I had to catch the save that didn't take, and the leftover SPF entry. If I hadn't known what I was looking at, I would have just approved it.

That's kind of the whole point of [dont-do-it-for-me](/projects/dont-do-it-for-me/). The clicking is easy now. The useful part is still knowing the stuff underneath, so you can ask for the right thing and notice when it's wrong.

The code is at [github.com/theaielwaste/dont-do-it-for-me](https://github.com/theaielwaste/dont-do-it-for-me). The short link is [ddifm.io](https://ddifm.io).
