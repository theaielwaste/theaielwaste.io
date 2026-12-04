---
title: "Why I put SilverBullet on the DS218+"
description: "Long chats drop the details, so I wanted the facts in files I own. SilverBullet is one markdown folder in its own compose stack on the DS218+, and it stays off the public internet until a login sits in front of it."
pubDate: 2026-12-05
tags:
  - SilverBullet
  - Synology
  - Docker
  - homelab
draft: false
---

I saw someone online say their AI assistant seemed to get dumber the longer they used it. Another person said they dump everything into Notion, and the assistant reads that instead of trying to remember them. The first one was familiar. I didn't want my notes living in Notion.

The getting-dumber part is partly real. A long chat gets summarized so the next turn still fits. The summary keeps the shape of the conversation and drops the detail I would actually need later: a port, a path, the reason I already rejected an idea. Saved instructions pile up in the same place, and after a while two of them disagree. Then the novelty wears off. I stop asking the easy questions and start handing it the harder work, the kind where a wrong detail means I edit the wrong file on the NAS. A bigger context window only postpones that. I needed a place outside the chat where the facts live, so I can open them after the thread is gone.

## Plain files on the NAS

Notion would have been the quick version. Put the notes in a workspace, point the assistant at it, done. I wanted them on my own hardware, open source, with no subscription, and as plain files that will still open if the app is gone.

I looked at AFFiNE, AppFlowy, Anytype, and Docmost. They're capable, and they're more application than I was trying to run. A DS218+ that already has a media stack does not need another full workspace sitting next to it.

[SilverBullet](https://silverbullet.md) was the one that fit. The notes are markdown. The app is one container, and a light one. This NAS is not fast. It does not need a second database and a sync service to hold text. A process that reads a directory is a load the box handles fine. If I stop the container, the notes are still a folder.

## Same shape as the other stacks

I care about this part even when the stack is small. Every project on the NAS should look like the others, so the next one is a copy of a pattern and not a new invention. The media apps are one compose project in the [homelab repo](https://github.com/theaielwaste/homelab). A few other services sit beside that project, each in its own folder, because they aren't part of the media path. SilverBullet is one of those. It does not get pasted into the media compose file because that file happened to be open.

On the NAS the folder is `/volume1/docker/silverbullet`:

```text
/volume1/docker/silverbullet/
├── docker-compose.yml
├── .env
├── .env.example
└── space/
    └── notes.md
```

`docker-compose.yml` and `.env` sit next to each other. The variable names are the ones the other stacks already use: `PUID`, `PGID`, `TZ`, and the logging limits. `TZ` is `America/Chicago`, same as the rest of the box. `.env` stays on the NAS. `.env.example` has the same keys and no passwords, so the layout can be shared, or copied into a repo later, without a credential in the file.

The notes are `.md` files in `space/`. That folder is the whole database. They get backed up with everything else under `/volume1/docker`, in the same copy that already takes the other app data. I can grep them from a shell. If I want history, git already knows what to do with a markdown file. None of that depends on SilverBullet still being the app I open next year.

## The password it ignored

SilverBullet 3.x ignored the username and password I put in `.env`. The `space/` folder was empty, and an empty space doesn't count as an install that already has an account. The first visit asked me to create the account in the browser instead. I had treated the env file as the source of truth. It wasn't, not on a blank folder.

That's a bad page to leave on a public hostname. Whoever gets there first creates the account, and then the notes are theirs as much as mine.

So this stack is not on the internet. Before a hostname points at the container, I want an email-code login in front of it. Cloudflare Access, the same kind of gate I'd put on any admin page. The tunnel can publish a name after that gate is actually there. I'm adding Access next. Until then, these notes don't have a public name, and I'm not going to pretend a setup screen is a login.

What I have in the meantime is the thing I wanted from the start. One place I can search. The same pages in the phone browser, which matters because a note I can only read at the desk is a note I won't have when I'm looking at the NAS from the couch. Plain text I can grep, put in git, and back up by copying a folder. When I ask an AI tool about this setup, I can hand it a file. It doesn't have to relearn the DS218+ from whatever a summarized chat still has.

The chat can stay short. The facts stay in `space/`.
