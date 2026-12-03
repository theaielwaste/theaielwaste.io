---
title: "Why I'm building dont-do-it-for-me"
description: "I'm learning Neovim and git properly, and the chatbot keeps doing the step. This is the tutor I'm writing so it teaches me instead."
pubDate: 2026-12-03
tags:
  - dont-do-it-for-me
  - Neovim
  - git
draft: true
---

I automate things so I don't have to do them twice. Bash, Python, zsh, Docker on the DS218+. An alias, a cron line, a compose file. That's the computing I actually like.

Neovim and git are the part I keep skipping. I already use both, narrowly. The config is a git repo at `~/.config/nvim`. On the NAS I edit a root-owned file with [`sudo -e`](/blog/sudo-e-on-synology/), so nvim doesn't save it as root. This site goes out when I push. Those are the moves I repeat. Anything else, I paste into a chatbot, it does the step, and the step still isn't mine.

That's why I'm building [dont-do-it-for-me](https://github.com/theaielwaste/dont-do-it-for-me). It turns whatever chatbot I'm already talking to into a Neovim and git tutor. It teaches the step. Doing it for me has to be a choice I make, not what happens when I hit enter.

## The habit

I have a CS degree from the University of Iowa. Most of what I use, I taught myself, because a repeated chore bothered me. I used to run a bar in Chicago. I built the party-booking site and the email list myself. The emails offered a free party during the person's birthday month. I don't have that code anymore.

Asking a chatbot is that habit pointed at a chat box. I describe the chore, and it does the chore. For a container that won't start, I want the patch. For a motion I'm trying to learn, the patch is how I reach next month without the command. I'm learning Neovim and git properly right now. The assistant that gets a container running will also do the vim motion, and then I don't know the motion.

I wrote a related note the same week, about [fact-checking the homelab guide with an assistant](/blog/i-fixed-my-homelab-with-an-ai-assistant/). It was fast, and it was sure about my NAS when it was wrong. I caught that because I know the box. I can't catch a Neovim or git answer the same way. I don't know either tool well enough to see the confident mistake.

TODO: the moment I decided to build a tutor instead of just trying harder on my own. I don't have that story written down, and I'm not going to invent an afternoon so this post has one.

## What I'm putting in the repo

As of this draft, the public repo is the one-line pitch and a license. What goes in it isn't a new app.

A `SKILL.md` holds the tutor rules, so I don't retype them at the top of every chat. If the chatbot has nowhere to put a skill file, there's a system prompt with the same rules, and I paste it. The third piece is optional: a small Python MCP server that remembers my skill level and how far I've gotten, so a new chat doesn't put me back at the start. The prompt still works if I never run the server.

I'm the first person this has to work for. I can open a file and save it. I still hand over the part I sat down to learn.

## How I want a lesson to go

Two modes, and I can toggle them: Neovim, or git. I want the tool I'm stuck in today, not one mode that tries to cover everything.

If the next task would make a real lesson, it stops and offers the choice. Do it for me, or teach me, and it says how long that lesson should take. "Not now" has to count. There's a cap on how often it asks. If it offered a lesson on every command, I'd turn it off and go back to pasting. TODO: the cap. I haven't picked the number, so I'm not writing one here.

A quick lesson is about five minutes, a standard one about fifteen, and a deep dive is thirty minutes or more. Those are starting estimates. They should move once it has seen how long a lesson actually took me. My five minutes and the clock's five minutes are not going to match at the start.

An onboarding quiz comes before that. It asks for a skill level and a goal: what I can already do, and what I'm trying to get done. TODO: the questions. I haven't written the quiz, and a sample here would be a form I don't have.

Setup is the part I'm picky about. I've already had an editor save wreck a file's owner. Every setup path backs up the config it might touch, and it never overwrites the config that's already there. That means the nvim config and git's config. TODO: the paths it copies, and where the backup lands. The rule is the part I'm sure of.

Risky git gets a warning, and the undo, before the command runs. TODO: which commands count. I'll put the list in the repo when I've decided it. Not before.

## Why this note is first

This is the first one. The repo doesn't do that behavior yet. I'm writing the reason down before there's anything to demo, so a later note about the quiz or the time estimates doesn't replace it.

The next notes are for a piece that works, or a piece I had to drop.

TODO: link those posts when they exist.
