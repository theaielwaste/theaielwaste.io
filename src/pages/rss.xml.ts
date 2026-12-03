import rss from '@astrojs/rss';
import { experimental_AstroContainer as AstroContainer } from 'astro/container';
import { getCollection, render } from 'astro:content';
import type { APIContext } from 'astro';
import { site } from '../data/site';
import { byDateDesc, isPublic } from '../lib/posts';

function absolutize(html: string) {
  return html
    .replaceAll('src="/', `src="${site.url}/`)
    .replaceAll('href="/', `href="${site.url}/`);
}

export async function GET(context: APIContext) {
  const posts = (await getCollection('blog', isPublic)).sort(byDateDesc);
  const container = await AstroContainer.create();
  const items = [];

  for (const post of posts) {
    const { Content } = await render(post);
    const html = absolutize(await container.renderToString(Content));
    items.push({
      title: post.data.title,
      pubDate: post.data.pubDate,
      description: post.data.description,
      link: `/blog/${post.id}/`,
      categories: post.data.tags,
      content: html,
    });
  }

  return rss({
    title: `${site.name} — blog`,
    description: site.description,
    site: context.site ?? site.url,
    items,
    customData: '<language>en-us</language>',
    trailingSlash: true,
  });
}
