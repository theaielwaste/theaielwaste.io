---
title: "A one-line AI shell helper with zsh, Raycast, and Claude Code"
description: "I set up a Raycast snippet to drop new zsh functions into my dotfiles, tested it with Harshit Luthra's p() helper, and worked through an alias clash, a billing warning in pi, and 4-second latency in Claude Code."
pubDate: 2026-12-27
tags:
  - zsh
  - dotfiles
  - Raycast
  - Claude Code
  - automation
draft: false
---

I saw Harshit Luthra's post, [A single zsh function for one-line AI answers that knows when to pre-type the command](https://harshit.cloud/til/one-line-ai-shell-helper), and wanted it in my shell right away. The idea is simple: type `p` followed by a question or a shell task. If the answer is a fact or math, it prints to stdout. If the answer looks like a real command, zsh's `print -z` pre-types it into your next prompt so you can read it and hit Enter.

Credit up front: the original `p()` function, the `noglob` alias, the control-character cleanup, and the `whence -p` check all come from [Harshit's TIL post](https://harshit.cloud/til/one-line-ai-shell-helper). Getting it wired into my own setup turned into three small detours that were worth writing down.

## Starting with a Raycast snippet

Before I added `p()`, I wanted a faster way to drop new shell functions into my [dotfiles repo](https://github.com/theaielwaste/dotfiles) whenever I find one worth keeping. My MacBook Pro shell config is managed by chezmoi, and custom zsh functions live in `~/.dotfiles/defaults/dot_config/zsh/rc.d/60-custom-functions.zsh`.

I set up a Raycast Snippet using Raycast's `{clipboard}` placeholder. Now I copy a function and its comments, expand the snippet, and it sends the whole instruction in one shot: append it to `60-custom-functions.zsh`, syntax-check it with `zsh -n`, run `chezmoi apply`, commit, and push to `main`.

Harshit's `p()` function was the first real test of that snippet. It landed in `60-custom-functions.zsh`, passed `zsh -n`, applied cleanly, and pushed in commit `4ab10337`.

## Snag 1: `alias p='pwd'` and a missing `pi`

My very first test failed immediately:

```zsh
p this is a test question
# pwd: too many arguments
```

An old `alias p='pwd'` was still sitting in `~/.dotfiles/defaults/.chezmoitemplates/aliases/system/system.aliases.sh`, which chezmoi renders into `~/.config/shell/90-ux-aliases.sh`. In zsh, an alias wins over a function with the same name, so my new `p()` was never even running. On top of that, I hadn't installed `pi` yet.

I deleted the `pwd` alias, re-applied `~/.config/shell/90-ux-aliases.sh`, cleared the stale compiled `60-custom-functions.zsh.zwc` file, and pushed (`7cfc5cac`). Then I installed `@earendil-works/pi-coding-agent` (`1.12.0`) globally with npm.

## Snag 2: third-party harness billing in `pi`

When I ran `/login` in `pi` to connect my Claude Pro account, it printed a warning:

> Warning: Anthropic subscription auth is active. Third-party harness usage draws from extra usage and is billed per token, not your Claude plan limits.

Under Anthropic's April 2026 policy change, included Claude Pro limits only cover first-party tools (`claude.ai`, Claude Code, and Claude Cowork). Third-party harnesses like `pi` pull from prepaid Extra Usage credits billed per token.

I already had official Claude Code installed at `~/.local/bin/claude`, and Harshit's post specifically notes that the function doesn't care which CLI sits behind it. Swapping `pi -p --no-session` for `command claude -p --no-session-persistence` kept `p()` behaving the exact same way while staying inside my Claude Pro plan (`d0c6e9c8`). The `command` prefix is there to bypass my own `dot-agent-session` wrapper around `claude`.

## Snag 3: 4 seconds to answer `2 + 2`

Once it worked, it felt sluggish. Running `p what is 2 + 2` took about four seconds.

The reason was `--append-system-prompt`. With the defaults, every one-shot call was still booting Claude Code's full agent system prompt, built-in tools, and MCP servers just to return a single line of text.

Replacing `--append-system-prompt` with `--system-prompt` and turning off tools and MCP config (`--tools "" --strict-mcp-config`) cut the overhead sharply. I tested `--model haiku` first (`548a6b30`, around 2.3 seconds), then switched to `--model sonnet` with the same stripped-down flags (`55b60596`). Sonnet gives better answers on real shell commands, and it's fast enough that my shell prompt's yellow duration timer stopped showing up at all.

## The final function

This is what's live in my dotfiles (`55b60596`), adapted from [Harshit Luthra's original](https://harshit.cloud/til/one-line-ai-shell-helper):

```zsh
# p: one-shot AI query. Examples: `p whats 2 + 2`, `p kubectl secret decode grafana`
# Smart dispatch: if the answer looks like a runnable command, pre-type it into
# the next prompt (print -z). Otherwise print to stdout. Math/facts get printed,
# commands get queued for you to review and press Enter.
p() {
  emulate -L zsh
  setopt NO_GLOB
  if [ $# -eq 0 ]; then
    echo "usage: p <question or task>" >&2
    return 1
  fi
  local out
  out=$(command claude -p --model sonnet --no-session-persistence --tools "" --strict-mcp-config --system-prompt 'Answer in ONE line. No preamble, no explanation, no markdown, no code fences. For shell/kubectl/git/etc requests output only the command. For factual or math questions output only the answer.' "$*" \
        | tr -d '\000-\037' \
        | sed 's/^[[:space:]]*//;s/[[:space:]]*$//')
  if [ -z "$out" ]; then
    return 1
  fi
  local first="${out%% *}"
  if [[ "$first" == [a-zA-Z_]* ]] && whence -p "$first" >/dev/null 2>&1; then
    print -z -- "$out"
  else
    print -r -- "$out"
  fi
}
alias p='noglob p'
```

If you use zsh and already pay for Claude Code, stripping out `--tools ""`, `--strict-mcp-config`, and the default system prompt is the part that makes a one-line shell helper actually feel like a shell command instead of a mini agent session.
