---
title: "Git-push-to-deploy for a personal site on Cloudflare Workers"
description: "Stub. This Astro site deploys as Workers static assets when main is pushed. The migration story isn't filled in yet."
pubDate: 2026-11-15
tags:
  - automation
  - Cloudflare
  - Astro
draft: true
---

Stub. What's below is already in this repo's README and `wrangler.jsonc`. I'm not padding it with a migration story I didn't write down.

## What's already true

- The site is Astro. `npm run build` writes `dist/`.
- `wrangler.jsonc` points Workers Static Assets at `./dist`. There is no Worker script and no Astro Cloudflare adapter.
- A push to the production branch is the deploy. The dashboard build command is `npm run build`. The deploy command is `npx wrangler deploy`.
- I imported the Docker guide from a WordPress post dated 2025-10-19. The image is in this repo. I don't hotlink it.
- Drafts, and posts whose `pubDate` is still in the future at build time, are left out of the HTML, the sitemap, and `/rss.xml`.

## Manual work this replaced

Updating the guide in WordPress by hand. TODO: the actual click-path, and how long a correction used to take. I'm not inventing a number of minutes.

## TODO before I publish this

- TODO: the first deploy date, and the day I removed the old `blog.theaielwaste.io` redirect. The README says how to do that. It doesn't say I did it.
- TODO: a broken build worth telling, if I have one. If I don't, delete this bullet.
- TODO: whether the dashboard's Node was older than 22. The README says to set `NODE_VERSION` only in that case.
