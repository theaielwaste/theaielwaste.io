#!/usr/bin/env python3
"""Email Buttondown when a dont-do-it-for-me post is public.

Stdlib only. The API token is read from BUTTONDOWN_API_KEY and never printed.
"""

from __future__ import annotations

import html
import json
import os
import subprocess
import sys
import time
import urllib.error
import urllib.parse
import urllib.request
from datetime import date, datetime, timezone
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
BLOG = ROOT / "src" / "content" / "blog"
SITE = "https://theaielwaste.io"
API = "https://api.buttondown.com/v1/emails"
TAG = "dont-do-it-for-me"
BROWSER_UA = (
    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) "
    "AppleWebKit/537.36 (KHTML, like Gecko) "
    "Chrome/131.0.0.0 Safari/537.36"
)
LIVE_WAIT_SECONDS = 15 * 60
LIVE_INTERVAL_SECONDS = 30


def parse_scalar(value: str):
    text = value.strip()
    if len(text) >= 2 and text[0] == text[-1] and text[0] in {'"', "'"}:
        inner = text[1:-1]
        if text[0] == '"':
            inner = inner.replace('\\"', '"').replace("\\n", "\n")
        return inner
    lowered = text.lower()
    if lowered == "true":
        return True
    if lowered == "false":
        return False
    return text


def parse_frontmatter(block: str) -> dict:
    data: dict = {}
    lines = block.splitlines()
    index = 0
    while index < len(lines):
        line = lines[index]
        if not line.strip() or line.lstrip().startswith("#"):
            index += 1
            continue
        if ":" not in line:
            index += 1
            continue
        key, _, rest = line.partition(":")
        key = key.strip()
        rest = rest.strip()
        if rest in {"", "|", ">"}:
            items = []
            index += 1
            while index < len(lines):
                item = lines[index]
                stripped = item.strip()
                if not stripped:
                    index += 1
                    continue
                if not (item.startswith(" ") or item.startswith("\t") or stripped.startswith("- ")):
                    break
                if stripped.startswith("- "):
                    items.append(parse_scalar(stripped[2:]))
                index += 1
            if items:
                data[key] = items
            continue
        if rest.startswith("[") and rest.endswith("]"):
            inner = rest[1:-1].strip()
            parts = [part.strip() for part in inner.split(",") if part.strip()]
            data[key] = [parse_scalar(part) for part in parts]
        else:
            data[key] = parse_scalar(rest)
        index += 1
    return data


def read_post(path: Path) -> dict | None:
    text = path.read_text(encoding="utf-8")
    if not text.startswith("---"):
        return None
    parts = text.split("---", 2)
    if len(parts) < 3:
        return None
    meta = parse_frontmatter(parts[1])
    slug = path.relative_to(BLOG).with_suffix("").as_posix()
    pub = meta.get("pubDate")
    pub_date = None
    if isinstance(pub, str) and len(pub) >= 10:
        pub_date = date.fromisoformat(pub[:10])
    tags = meta.get("tags") or []
    if not isinstance(tags, list):
        tags = []
    return {
        "slug": slug,
        "path": path,
        "title": meta.get("title") if isinstance(meta.get("title"), str) else "",
        "description": meta.get("description") if isinstance(meta.get("description"), str) else "",
        "pubDate": pub_date,
        "tags": [tag for tag in tags if isinstance(tag, str)],
        "draft": meta.get("draft") is True,
    }


def load_posts() -> list[dict]:
    posts = []
    for path in sorted(BLOG.rglob("*")):
        if path.suffix not in {".md", ".mdx"} or not path.is_file():
            continue
        post = read_post(path)
        if post is not None:
            posts.append(post)
    return posts


def qualifies(post: dict, today: date) -> bool:
    if TAG not in post["tags"]:
        return False
    if post["draft"]:
        return False
    if post["pubDate"] is None or post["pubDate"] > today:
        return False
    if not post["title"] or not post["description"]:
        return False
    return True


def added_blog_paths(before: str, after: str) -> list[str]:
    if not before or set(before) <= {"0"}:
        before = subprocess.check_output(
            ["git", "hash-object", "-t", "tree", "/dev/null"],
            cwd=ROOT,
            text=True,
        ).strip()
    output = subprocess.check_output(
        [
            "git",
            "diff",
            "--diff-filter=A",
            "--name-only",
            before,
            after,
            "--",
            "src/content/blog",
        ],
        cwd=ROOT,
        text=True,
    )
    return [line.strip() for line in output.splitlines() if line.strip()]


def path_slug(path: str) -> str | None:
    prefix = "src/content/blog/"
    if not path.startswith(prefix):
        return None
    relative = path[len(prefix) :]
    if relative.endswith(".md"):
        relative = relative[: -len(".md")]
    elif relative.endswith(".mdx"):
        relative = relative[: -len(".mdx")]
    else:
        return None
    return relative


def select_posts(event: str, today: date, posts: list[dict]) -> list[dict]:
    by_slug = {post["slug"]: post for post in posts}
    if event == "push":
        before = os.environ.get("BEFORE_SHA", "")
        after = os.environ.get("AFTER_SHA", "HEAD")
        slugs = []
        for path in added_blog_paths(before, after):
            slug = path_slug(path)
            if slug:
                slugs.append(slug)
        chosen = [by_slug[slug] for slug in slugs if slug in by_slug]
        return [post for post in chosen if qualifies(post, today)]
    if event == "workflow_dispatch":
        slug = os.environ.get("SLUG", "").strip()
        post = by_slug.get(slug)
        if post is None:
            print(f"No post with slug {slug!r}.")
            return []
        if not qualifies(post, today):
            print(f"{slug} is not a public dont-do-it-for-me post yet.")
            return []
        return [post]
    if event == "schedule":
        return [
            post
            for post in posts
            if qualifies(post, today) and post["pubDate"] == today
        ]
    print(f"Unknown event {event!r}. Nothing to send.")
    return []


def page_is_live(slug: str, title: str) -> bool:
    url = f"{SITE}/blog/{slug}/"
    request = urllib.request.Request(
        url,
        headers={
            "User-Agent": BROWSER_UA,
            "Accept": "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8",
            "Accept-Language": "en-US,en;q=0.9",
        },
    )
    try:
        with urllib.request.urlopen(request, timeout=30) as response:
            body = response.read().decode("utf-8", "replace")
            return response.status == 200 and title in html.unescape(body)
    except urllib.error.HTTPError:
        return False
    except urllib.error.URLError:
        return False


def wait_until_live(slug: str, title: str) -> None:
    deadline = time.monotonic() + LIVE_WAIT_SECONDS
    url = f"{SITE}/blog/{slug}/"
    while True:
        if page_is_live(slug, title):
            print(f"Live: {url}")
            return
        if time.monotonic() >= deadline:
            print(f"Gave up waiting for {url} to show the title.", file=sys.stderr)
            sys.exit(1)
        time.sleep(LIVE_INTERVAL_SECONDS)


def api(method: str, url: str, key: str, payload: dict | None = None, extra: dict | None = None):
    headers = {
        "Authorization": f"Token {key}",
        "Accept": "application/json",
        "User-Agent": "theaielwaste-newsletter",
    }
    data = None
    if payload is not None:
        data = json.dumps(payload).encode("utf-8")
        headers["Content-Type"] = "application/json"
    if extra:
        headers.update(extra)
    request = urllib.request.Request(url, data=data, headers=headers, method=method)
    try:
        with urllib.request.urlopen(request, timeout=60) as response:
            raw = response.read().decode("utf-8", "replace")
            return response.status, json.loads(raw) if raw else {}
    except urllib.error.HTTPError as error:
        raw = error.read().decode("utf-8", "replace")
        try:
            parsed = json.loads(raw) if raw else {}
        except json.JSONDecodeError:
            parsed = {}
        return error.code, parsed


def email_exists(key: str, subject: str) -> bool:
    url = API + "?" + urllib.parse.urlencode({"subject": subject})
    while url:
        status, body = api("GET", url, key)
        if status != 200 or not isinstance(body, dict):
            print(f"Could not list emails (HTTP {status}).", file=sys.stderr)
            sys.exit(1)
        for item in body.get("results") or []:
            if isinstance(item, dict) and item.get("subject") == subject:
                return True
        next_url = body.get("next")
        url = next_url if isinstance(next_url, str) and next_url else ""
    return False


def create_email(key: str, subject: str, body: str) -> None:
    payload = {"subject": subject, "body": body, "status": "about_to_send"}
    status, parsed = api("POST", API, key, payload)
    if status == 400 and "sending_requires_confirmation" in json.dumps(parsed):
        status, parsed = api(
            "POST",
            API,
            key,
            payload,
            {"X-Buttondown-Live-Dangerously": "true"},
        )
    if status not in {200, 201}:
        code = parsed.get("code") if isinstance(parsed, dict) else ""
        print(f"Could not create the email (HTTP {status} {code}).".rstrip(), file=sys.stderr)
        sys.exit(1)
    print(f"Queued email: {subject}")


def send_post(key: str, post: dict) -> None:
    wait_until_live(post["slug"], post["title"])
    if email_exists(key, post["title"]):
        print(f"Already sent: {post['title']}")
        return
    link = f"{SITE}/blog/{post['slug']}/"
    body = f"{post['description']}\n\n[Read the full post]({link})"
    create_email(key, post["title"], body)


def main() -> int:
    event = os.environ.get("EVENT_NAME", "").strip()
    today = datetime.now(timezone.utc).date()
    posts = load_posts()
    selected = select_posts(event, today, posts) if event else []
    if not event:
        print("EVENT_NAME is not set. Nothing to send.")
        return 0
    print(f"event={event} today={today.isoformat()} selected={len(selected)}")
    for post in selected:
        print(f"  {post['slug']} ({post['pubDate']})")
    if not selected:
        return 0
    key = os.environ.get("BUTTONDOWN_API_KEY", "").strip()
    if not key:
        print("BUTTONDOWN_API_KEY is not set. Skipping the newsletter send.")
        return 0
    for post in selected:
        send_post(key, post)
    return 0


if __name__ == "__main__":
    sys.exit(main())
