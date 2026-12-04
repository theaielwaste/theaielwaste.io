---
title: "A logo, a newsletter, and a new shape"
description: "dont-do-it-for-me got a logo, a newsletter, and a cleaned-up X profile. I also split the tutor into a shared core and topic modules, with Neovim and git as the first two."
pubDate: 2026-12-04
tags:
  - dont-do-it-for-me
  - Neovim
  - git
draft: false
---

After the [last note](/blog/what-is-ciw/), I spent a day on stuff that isn't the tutor itself. The project needed to look like a project.

## The logo

I wanted something that says "terminal" at a glance. I ended up with a prompt and a cursor, `>▮`, next to a lowercase "ddifm" wordmark. ddifm is just the short name for dont-do-it-for-me, because the full name is a mouthful.

The first version was a flat image, so I had it redrawn as a clean vector. Now it stays sharp whether it's a tiny favicon or the full width of a README. It's on the [project page](/projects/dont-do-it-for-me/), the site favicon, the top of the [repo](https://github.com/theaielwaste/dont-do-it-for-me), and my GitHub avatar.

## A newsletter

I set up a newsletter on Buttondown, named dont-do-it-for-me. The signup form is on the blog. When a new journey post goes up, subscribers get an email with the link. That's all it sends.

## X

I cleaned up my X profile, [@theaielwaste](https://x.com/theaielwaste). The name now says dont-do-it-for-me, and the bio says what I'm building and that I write about it as I learn.

## Knowing if anyone reads this

I turned on Cloudflare Web Analytics for the site and submitted the sitemap to Google Search Console. Neither one is exciting. I just want to know if anyone actually finds these posts, and I'd rather see real numbers than guess.

## A new shape

The bigger change was in the repo. Until now the tutor was one big set of rules with Neovim and git mixed together. That was fine for two topics. It wasn't going to work for a third.

So I split it up ([PR #10](https://github.com/theaielwaste/dont-do-it-for-me/pull/10)). There's a shared core now, `core/rules.md`, with the stuff every topic needs: the guard that stops before a destructive command, the "do it for me" or "teach me" offer, lesson depths, practice, and the progress file. Each topic is its own module with its own lessons, drills, and guards. Neovim and git are the first two.

There's also a `_template` folder. To add a topic, you copy it, fill in the lessons and drills, and the core handles the rest.

So the honest way to describe it now is a tutor framework for any chatbot that teaches you instead of doing it for you, with Neovim and git as the first modules. I'm still learning those two myself, so that's still where most of my time goes.
