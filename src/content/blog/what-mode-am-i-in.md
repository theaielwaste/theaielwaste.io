---
title: "What mode am I in?"
description: "The tutor now says whether it's in Neovim mode or git mode, saves progress to a local file, and can hand me a short drill when I'm not working on anything."
pubDate: 2026-11-29
tags:
  - dont-do-it-for-me
  - Neovim
  - git
draft: false
---

In the [first note](/blog/you-pressed-the-j-key-too-soon/), I said I wanted a command that tells me whether the tutor is in Neovim mode or git mode. I wanted to know, and anyone else using this should too.

It has one now. `/mode` answers in one line. Every reply also starts with a tag, `[nvim]` or `[git]`. If it hasn't been set, the tag is `[mode?]`, and it asks. It does not guess. I'd rather it ask than pick the wrong tool and teach me that.

I also wanted a new chat to remember what I'd already learned, so it wouldn't start me over. Progress now saves to a small local file, `~/.local/share/dont-do-it-for-me/progress.md`. If the chatbot can't read files, it asks you to paste the card and hands back an updated one.

Then I actually used it. I loaded the prompt into my tutor bot, and it made me pick one mode. That sounds clean until you edit a file and commit it in the same session, which is what I do. So I asked for both.

`/mode both` turns both on, and the tag is `[nvim+git]`. The git safety warnings still apply. Having both on does not turn those off. `/mode nvim` or `/mode git` switches back to just one.

I also wanted something for the stretches when I'm not in the middle of a task. `/practice`, or just asking "what should I practice," gives a short drill picked from that progress file. For Neovim, the tutor writes some practice text. For git, the drill happens in a throwaway repo, never in my real work. I type it. It checks.

I'd assumed anyone could load this into their own chatbot, and that's true. You paste the prompt, or drop in the skill file, and the tutor is running. I also asked if it could be a connection, so I wouldn't have to paste the prompt every time. You can save it once: a custom GPT or a Project in ChatGPT, a Project or a skill in Claude, a Gem in Gemini. The MCP server is a real connection, for apps like Claude Desktop, Cursor, and VS Code, but it runs on the local machine. A web chatbot can't reach it yet. Hosting that is a post-v1 thing. The README now has a Commands list and a "Set it up once" section.

I can't even imagine how long all the work we did today would have taken without AI. That's true, and I should say the rest of it too. AI did a lot of the building. I made the calls, and I still type my own Neovim fixes, like the typo in that first note. That's the line this project draws.

The code is at [github.com/theaielwaste/dont-do-it-for-me](https://github.com/theaielwaste/dont-do-it-for-me).
