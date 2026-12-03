---
title: "You pressed the j key too soon"
description: "I'm building a Neovim and git tutor that teaches the step instead of doing it for me. A typo crashed the editor, I fixed it myself, and then the plugin told me I'd pressed j too soon."
pubDate: 2026-12-03
tags:
  - dont-do-it-for-me
  - Neovim
  - git
draft: false
---

You pressed the j key too soon! Use [count]j or CTRL-D to scroll down.

That's what hardtime.nvim said after I mashed `j` a few times in a row. The plugin nags you when you repeat a cheap motion instead of using a count or a better move. I had just gotten it working. Earlier the same day, it had crashed Neovim on startup because I typed `set:up` instead of `setup`.

That sequence is pretty much the whole point of [dont-do-it-for-me](/projects/dont-do-it-for-me/).

I automate things so I don't have to do them twice. An alias, a script, a compose file. That's the part of computing I actually like. I have a CS degree from the University of Iowa, but most of what I use I taught myself, usually because a chore started repeating.

I picked Neovim because it looked like the ultimate time saver to me. Everything is a keystroke, and you can script the editor itself. I also had a hunch that learning it would teach me how a lot more of the machine works underneath: the shell, config files, plugins, git. So far that hunch is holding up.

I'm learning Neovim and git properly now, on the desktop, in Ubuntu under WSL, with [kickstart.nvim](https://github.com/nvim-lua/kickstart.nvim) on Neovim 0.12. The easy habit is to paste the problem into a chatbot and let it do the step. Then I still don't have the step.

So I'm building a tutor that turns whatever chatbot I'm already talking to into a Neovim and git teacher. There's a `SKILL.md` with the rules, a system prompt you can paste if the chatbot has nowhere to put a skill file, and an optional Python MCP server. It's early. v1 isn't done. Doing the step for me has to be a choice I make, not what happens when I hit enter.

It has two modes, Neovim and git, and it should stay in the one I'm stuck in. For git, that also means a warning before a command that can throw work away, plus the undo, or a clear note if there isn't one.

The first snag was ordinary. nvim-treesitter failed with `ENOENT` because the `tree-sitter` CLI wasn't installed. A C compiler does not give you that command. I installed the binary and ran `:TSUpdate`.

Then I added hardtime, and Neovim died on launch: `attempt to index field 'set' (a nil value)`. The typo was on line 2 of `hardtime.lua`. I'd written `set:up`. The chatbot did not open the file and fix it. It told me the line, and the keys: `:2` to get there, `f:` to find the extra colon, `x` to delete it, `:w` to save. I typed them.

After a restart, I opened `~/.zshrc` and pressed `j` four or five times. That's when it nagged me. Use a count, like `5j`. Or `Ctrl-d` to scroll half a page. That's the plugin doing its job, and it's also the habit I'm trying to break.

Those setup errors are easy to hit on a fresh kickstart install, so I hardened the bootstrap. A new install should put the `tree-sitter` CLI in place and check for it, instead of leaving the next person with `ENOENT`.

Next I want a command that tells me whether the tutor is in Neovim mode or git mode. I want to know, and anyone else using this should too. I'm also having v1 save progress to a small local file, so a new chat doesn't start me over.

The code is at [github.com/theaielwaste/dont-do-it-for-me](https://github.com/theaielwaste/dont-do-it-for-me).
