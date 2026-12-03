import { getCollection, type CollectionEntry } from 'astro:content';

export type Post = CollectionEntry<'blog'>;

/**
 * Clock time when this module loads. `astro build` evaluates it once, so a
 * post whose pubDate is still in the future stays out of that build and is
 * included on the next build on or after pubDate (UTC).
 */
export const buildTime = new Date();

export function isScheduled(post: Post) {
  return post.data.pubDate.getTime() > buildTime.getTime();
}

/** Drafts and not-yet-dated posts stay out of production HTML, RSS, and routes. */
export function isPublic(post: Post) {
  return post.data.draft !== true && !isScheduled(post);
}

/** Dev still previews drafts and scheduled posts. Production uses `isPublic`. */
export function isVisible(post: Post) {
  return import.meta.env.DEV || isPublic(post);
}

export function byDateDesc(a: Post, b: Post) {
  return b.data.pubDate.valueOf() - a.data.pubDate.valueOf();
}

/**
 * Published posts for one project, newest first.
 * `isPublic` drops drafts and future `pubDate`s, same as the blog, RSS, and sitemap.
 */
export async function publicPostsWithTag(tag: string) {
  const needle = tag.toLowerCase();
  const posts = await getCollection(
    'blog',
    (post) => isPublic(post) && post.data.tags.some((item) => item.toLowerCase() === needle),
  );
  return posts.sort(byDateDesc);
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

/** Other visible posts that share a tag, highest overlap first. */
export function relatedPosts(current: Post, posts: Post[], limit = 3) {
  const tags = new Set(current.data.tags.map((tag) => tag.toLowerCase()));
  return posts
    .filter((post) => post.id !== current.id && post.data.tags.some((tag) => tags.has(tag.toLowerCase())))
    .map((post) => ({
      post,
      score: post.data.tags.filter((tag) => tags.has(tag.toLowerCase())).length,
    }))
    .sort((a, b) => b.score - a.score || byDateDesc(a.post, b.post))
    .slice(0, limit)
    .map((entry) => entry.post);
}
