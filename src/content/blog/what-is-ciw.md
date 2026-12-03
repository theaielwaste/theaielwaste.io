---
title: "What is ciw?"
description: "My first /practice drill assumed I already knew the commands. A beginner wouldn't even know what ciw is, so the tutor now asks how much help you want instead of guessing."
pubDate: 2026-12-03
tags:
  - dont-do-it-for-me
  - Neovim
  - git
draft: false
---

After the [last note](/blog/what-mode-am-i-in/), I ran my first `/practice` drill. It was Neovim: `ciw`, counts like `2dw`, and the `.` repeat.

The tutor handed me the goal and only hinted if I got stuck. It asked me to use `ciw`, counts, and `.` before it told me what they do. It also skipped the basics: `hjkl`, `gg`, and copying text out of Neovim on WSL. Those are useful commands, but only if you already know the names. A beginner wouldn't even know what `ciw` is.

My first idea was to always explain each command with an example first. Then I type it. Then an optional round with no hints.

Then I had a better one. Present the lesson the way it did originally, then ask whether I want examples, hints, or to do it on my own. That way the original style is still there if you want it, and you can ask for more help if you don't.

That's what it does now. It asks once per drill or lesson, not before every step. The choice is saved as a preference in the progress file and suggested next time, but all three are always offered, and you can switch any time. You always type it yourself. After a run with examples or hints, there's an optional try-again with no hints. Basics like `hjkl`, `gg`/`G`, yank and paste, and copying out of Neovim on WSL get covered when the progress file doesn't show them yet. Git drills still happen in a throwaway repo.

The first real test showed the tutor assumed too much. It jumped to the harder commands and skipped the basics. Different people want different amounts of help, so it asks instead of guessing. That's the same idea as the mode tag in the last note. If it doesn't know, it asks.

The code is at [github.com/theaielwaste/dont-do-it-for-me](https://github.com/theaielwaste/dont-do-it-for-me).
