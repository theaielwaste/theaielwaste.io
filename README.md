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
- A post with `draft: false` and a `pubDate` still in the future is also left out. `astro build` compares `pubDate` to the build clock, in UTC. YAML dates without a time are midnight UTC. The post is included on the first production build at or after that instant: routes, the blog index, tag pages, the sitemap, and `/rss.xml`. `astro dev` still shows it, under Scheduled. That is how `sudo-e-on-synology` (2026-12-10) stays unpublished until a build on or after that date.
- `updatedDate`, `image`, and `imageAlt` are optional. `image` is a path in `public/`, such as `/images/blog/my-post/hero.png`.
- The filename becomes the URL: `src/content/blog/my-note.md` is served at `/blog/my-note/`. Do not rename a published file. The URL is the slug.

## Newsletter

`.github/workflows/newsletter.yml` runs `scripts/send_newsletter.py`. The script is Python's standard library only. It emails Buttondown subscribers when a dont-do-it-for-me post is public. The subject is the post title. The body is the description, a blank line, and a link to the post.

It runs in three cases:

- A push to `main` that touches `src/content/blog/`. Only files added in that push are considered (`git diff --diff-filter=A` between the commits before and after the push).
- Every day at 15:30 UTC. That catches a post whose `pubDate` was still in the future when it was pushed. Only posts dated today are considered.
- A manual run (`workflow_dispatch`) with an optional slug.

A post qualifies when its tags include `dont-do-it-for-me`, `draft` is not true, and `pubDate` is today or earlier in UTC. The job then waits until `https://theaielwaste.io/blog/<slug>/` returns 200 and the page contains the title (a browser User-Agent, every 30 seconds, up to 15 minutes). If that never happens, the job fails. If Buttondown already has an email with that exact subject, the post is skipped. Otherwise the script creates an email with status `about_to_send`.

The repository secret is `BUTTONDOWN_API_KEY`. If it is missing, the script prints a notice and exits successfully. It does not print the key.

## What’s here

| Path | Page |
| --- | --- |
| `/` | Short pitch, featured guide |
| `/about/` | Summary, work, education, skills |
| `/projects/` | Case studies and the homelab diagram |
| `/now/` | What I’m working on, dated |
| `/uses/` | Hardware and software I actually use |
| `/blog/` | Posts and tags |
| `/resume/` | HTML résumé. Download is `/resume.pdf` |
| `/resume.pdf` | Résumé PDF. Header and homepage open this file |
| `/contact/` | Email, GitHub, LinkedIn |
| `/rss.xml` | Full-text feed of posts that are public at build time |
| `/sitemap-index.xml` | Sitemap |

The published Docker guide lives at:

`/blog/transform-your-synology-nas-with-docker-the-ultimate-guide/`

That is `https://theaielwaste.io/blog/transform-your-synology-nas-with-docker-the-ultimate-guide/` once the domain is attached. It was imported from the WordPress post dated 2025-10-19. Wording, headings, code blocks, and checklists are preserved. The only image on that post was the featured image; it is stored at `public/images/blog/synology-docker-guide/hero.jpg` and is not hotlinked.

Remote HTTP on the homelab is a Cloudflare Tunnel. Tailscale isn't the current setup. Andrew used it before, and it's still a reasonable mesh for someone building their own. The homelab repo README still describes Tailscale as current. That file isn't in this repo.

`watchtower-safely-on-synology` is published (`draft: false`, `pubDate` 2026-12-03). `sudo-e-on-synology` is `draft: false` with `pubDate` 2026-12-10, so a build before that date omits it. The other notes in `src/content/blog/` stay drafts until Andrew reviews them. Drafts are not in the production build. The AI-video note is one of those drafts. It does not name the channel. The projects page mentions the pipeline only, with no name and no account links.

Canonical URLs use `https://theaielwaste.io` and a trailing slash. The default social image is `public/og.png` (1200×630). Per-post titles and descriptions come from the page. There is no analytics script.

The header mark is the dragon from the GitHub avatar (no vector file in the profile repo). Regenerate the PNGs with `python3 scripts/build-brand.py path/to/avatar.jpg` if you replace it. That script needs Pillow and is not part of `npm run build`.

## Résumé PDF

`public/resume.pdf` is Andrew's one-page 2026 résumé. The header and the homepage link to `/resume.pdf`, so the browser opens that file. The HTML page at `/resume/` is separate. Its download button uses the same PDF. There is no phone number on the site or in the PDF. Email is `abell@theaielwaste.io`. Location is Marshalltown, Iowa.

`scripts/build-resume-pdf.sh` prints the HTML page over `public/resume.pdf`. Do not run it unless you mean to replace this file. `npm run build` does not run that script.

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

- Review every `draft: true` note in `src/content/blog/` and fill the TODOs (Radarr root folder, SABnzbd log line, SSH user and desktop address, DSM build, hostnames). Set `draft: false` only when you want it public. `sudo-e-on-synology` is already `draft: false` and waits on its date.
- The homelab repo README still documents Tailscale as the current remote-access path. This site does not. Update that repo when you want them to match.
- `public/resume.pdf` is the 2026 résumé file. The HTML page at `/resume/` is a separate writeup and does not match it line for line. There is still no phone number on the site or in the PDF.
- The homelab architecture PDF mentioned on the résumé (“LinkedIn Featured”) is not in this repo.
- Automation scripts and any scraping or Google Sheets work are not in the résumé or the public repos. The projects page leaves those as TODO cards.
- The AI-video draft does not name the channel on purpose. The projects card stays anonymous. Do not add the name or the handles until you decide it is public.
- Shell dotfiles and `~/.config/nvim` are not in a public repo. Publishing them would be the proof behind the tinkering section. The zsh draft should not go live without that link.
- Search Console and Bing: verify the domain with a DNS TXT record on the Cloudflare zone. This repo does not include a verification token.
- Replace `public/og.png` if you want a different social card. Post pages use their own `image` when one is set.
