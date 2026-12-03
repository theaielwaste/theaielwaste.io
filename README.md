# theaielwaste.io

Personal site and blog for Andrew Bell. Static [Astro](https://astro.build/) project: résumé, homelab notes, and Markdown posts. Deployed as Cloudflare Workers Static Assets.

## Local development

Requirements: Node.js 22 or newer.

```bash
npm install
npm run dev
```

The dev server prints a local URL. Draft posts (`draft: true`) are visible there and marked as drafts. They are left out of `npm run build`.

```bash
npm run build    # writes the static site to dist/
npm run preview  # serves dist/ locally
```

## Add a blog post

Create a file in `src/content/blog/`. Markdown (`.md`) and MDX (`.mdx`) are both picked up. No other registration step.

```md
---
title: "A specific title"
description: "One or two sentences for the index, RSS, and social cards."
pubDate: 2026-12-03
tags:
  - homelab
draft: true
---

The post body starts here.
```

- `title`, `description`, and `pubDate` are required.
- `tags` is a list of short labels. Each tag gets a page under `/blog/tags/`.
- `draft: true` keeps the post out of the production HTML, the sitemap, and `/rss.xml`. Set it to `false` when it should publish. Omit it to publish.
- `updatedDate`, `image`, and `imageAlt` are optional. `image` is a path in `public/`, such as `/images/blog/my-post/hero.png`.
- The filename becomes the URL: `src/content/blog/my-note.md` is served at `/blog/my-note/`.

## What’s here

| Path | Page |
| --- | --- |
| `/` | Short pitch, highlights, featured guide |
| `/about/` | Summary, work, education, skills |
| `/projects/` | Homelab repo and the stack |
| `/blog/` | Posts and tags |
| `/resume/` | HTML résumé and PDF download |
| `/contact/` | Email, GitHub, LinkedIn |
| `/rss.xml` | Feed of published posts |
| `/sitemap-index.xml` | Sitemap |

The published Docker guide lives at:

`/blog/transform-your-synology-nas-with-docker-the-ultimate-guide/`

That is `https://theaielwaste.io/blog/transform-your-synology-nas-with-docker-the-ultimate-guide/` once the domain is attached. It was imported from the WordPress post dated 2025-10-19. Wording, headings, code blocks, and checklists are preserved. The only image on that post was the featured image; it is stored at `public/images/blog/synology-docker-guide/hero.png` and is not hotlinked.

Four other notes are drafts until Andrew reviews them. They are not in the production build.

## Résumé PDF

`public/resume.pdf` is the uploaded résumé with the phone number removed. The HTML résumé at `/resume/` does not include a phone number either. Email, GitHub, and LinkedIn are the contact details on the site.

## Deploy on Cloudflare Workers

The site is static. `wrangler.jsonc` points Workers Static Assets at `./dist`. There is no Worker script and no Astro Cloudflare adapter.

Local check, without publishing:

```bash
npm run build && npx wrangler deploy --dry-run
```

In the dashboard, the Git import is under **Workers & Pages → Create → Import a repository** (the Workers flow, not classic Pages). Use these settings:

| Setting | Value |
| --- | --- |
| Repository | this repo |
| Production branch | `main` |
| Root directory | `/` |
| Build command | `npm run build` |
| Deploy command | `npx wrangler deploy` |
| Worker name | `theaielwaste-io` |

The Worker name in the dashboard has to match `name` in `wrangler.jsonc`, or the build fails. Workers Builds uses the Wrangler version in `package.json`. Do not also set a Wrangler `build.command`; the dashboard build command already runs `npm run build`, and a second one would build twice.

Production builds omit draft posts. `public/_headers` is copied into `dist/` and Workers Static Assets applies it. Missing URLs serve `dist/404.html`.

If the dashboard's default Node.js is older than 22, set `NODE_VERSION` to `22`. Current Workers Builds defaults already satisfy Astro 7.

## Custom domain

After the first deploy: **Workers & Pages → theaielwaste-io → Settings → Domains & Routes → Add → Custom domain**.

1. Add `theaielwaste.io`.
2. Add `www.theaielwaste.io`.
3. On a zone already in this Cloudflare account, accept the DNS records Workers creates. They are proxied. Remove any old A or CNAME on those names that still points somewhere else.
4. Wait until the certificate is active. Canonical URLs use `https://theaielwaste.io`.

Before those hostnames will show this site, remove the redirect that sends them to `blog.theaielwaste.io`. Check **Rules → Redirect Rules**, **Bulk Redirects**, and any old Page Rules. A rule whose destination is `blog.theaielwaste.io` runs instead of the Worker. Delete that rule (or exclude the apex and `www` from it) and save.

## Retiring blog.theaielwaste.io

The Synology Docker guide now lives only on this site, at:

`https://theaielwaste.io/blog/transform-your-synology-nas-with-docker-the-ultimate-guide/`

This project does not link to the old WordPress blog and does not set a canonical URL pointing there.

After that blog is shut down, you can optionally send every URL on `blog.theaielwaste.io` to the guide with a Cloudflare Redirect Rule (or a Bulk Redirect) on the zone:

- **If:** Hostname equals `blog.theaielwaste.io`
- **Then:** Static redirect to `https://theaielwaste.io/blog/transform-your-synology-nas-with-docker-the-ultimate-guide/`
- **Status:** 301

That covers `blog.theaielwaste.io/*` with one destination, which matches a blog that only had this post. Remove any old proxied DNS record for `blog` that would still serve WordPress, or the redirect will not be what visitors hit. Do this when the old site is actually going away, not before.

## TODOs for Andrew

- Read the imported guide. It was copied verbatim, so a few source headings are still rough: two say “ChatGPT said:”, and one says “Next H2: GUI vs docker-compose — Which One Should You Use?”. Edit those in the Markdown file when you want them gone.
- Review the four drafts in `src/content/blog/` and fill the TODOs (paths, hostnames, ACL shape, SSH source address, DSM version). Set `draft: false` on each one you want to publish.
- Confirm `public/resume.pdf` looks right after the phone number was removed.
- The homelab architecture PDF mentioned on the résumé (“LinkedIn Featured”) is not in this repo. Link it from the projects page if you want it here.
- Replace `public/og.png` if you want a different social card. Post pages use their own `image` when one is set.
