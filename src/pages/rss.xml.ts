import rss from '@astrojs/rss';
import { getCollection } from 'astro:content';
import type { APIContext } from 'astro';
import { site } from '../data/site';
import { byDateDesc } from '../lib/posts';

export async function GET(context: APIContext) {
  const posts = (await getCollection('blog', ({ data }) => data.draft !== true)).sort(byDateDesc);

  return rss({
    title: `${site.name} — blog`,
    description: site.description,
    site: context.site ?? site.url,
    items: posts.map((post) => ({
      title: post.data.title,
      pubDate: post.data.pubDate,
      description: post.data.description,
      link: `/blog/${post.id}/`,
      categories: post.data.tags,
    })),
    customData: '<language>en-us</language>',
    trailingSlash: true,
  });
}
