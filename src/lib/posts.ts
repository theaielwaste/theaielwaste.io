import type { CollectionEntry } from 'astro:content';

export type Post = CollectionEntry<'blog'>;

/** Drafts stay previewable in `astro dev` and are omitted from production builds. */
export function isVisible(post: Post) {
  return import.meta.env.DEV || post.data.draft !== true;
}

export function byDateDesc(a: Post, b: Post) {
  return b.data.pubDate.valueOf() - a.data.pubDate.valueOf();
}

export function formatDate(date: Date) {
  return new Intl.DateTimeFormat('en-US', {
    year: 'numeric',
    month: 'long',
    day: 'numeric',
    timeZone: 'UTC',
  }).format(date);
}

export function tagSlug(tag: string) {
  return tag
    .toLowerCase()
    .normalize('NFKD')
    .replace(/[^a-z0-9]+/g, '-')
    .replace(/(^-|-$)/g, '');
}

export function readingTime(body: string | undefined) {
  const prose = (body ?? '').replace(/```[\s\S]*?```/g, ' ');
  const words = prose.trim().split(/\s+/).filter(Boolean).length;
  return Math.max(1, Math.round(words / 220));
}
