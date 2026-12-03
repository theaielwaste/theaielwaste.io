import { defineConfig } from 'astro/config';
import mdx from '@astrojs/mdx';
import sitemap from '@astrojs/sitemap';
import { unified } from '@astrojs/markdown-remark';

/**
 * `[label](https://example.com "sponsored")` becomes rel="sponsored nofollow".
 * The visible “(sponsored)” suffix is CSS, not an extra tracking script.
 */
function rehypeSponsoredLinks() {
  const walk = (node) => {
    if (!node || typeof node !== 'object') return;
    if (node.type === 'element' && node.tagName === 'a') {
      const title = node.properties?.title;
      const titleStr = Array.isArray(title) ? title.join(' ') : String(title ?? '');
      if (/\bsponsored\b/i.test(titleStr)) {
        node.properties.rel = ['sponsored', 'nofollow'];
        if (titleStr.trim().toLowerCase() === 'sponsored') delete node.properties.title;
      }
    }
    if (Array.isArray(node.children)) node.children.forEach(walk);
  };
  return (tree) => walk(tree);
}

/** Wrap markdown tables so wide ones scroll instead of stretching the page. */
function rehypeWrapTables() {
  const walk = (node) => {
    if (!node || typeof node !== 'object' || !Array.isArray(node.children)) return;
    for (let i = 0; i < node.children.length; i += 1) {
      const child = node.children[i];
      if (child?.type === 'element' && child.tagName === 'table') {
        node.children[i] = {
          type: 'element',
          tagName: 'div',
          properties: { className: ['table-scroll'] },
          children: [child],
        };
      } else {
        walk(child);
      }
    }
  };
  return (tree) => walk(tree);
}

export default defineConfig({
  site: 'https://theaielwaste.io',
  trailingSlash: 'always',
  redirects: {
    '/ddifm': '/projects/dont-do-it-for-me/',
  },
  integrations: [
    mdx(),
    sitemap({
      filter: (page) => !page.includes('/ddifm/'),
    }),
  ],
  markdown: {
    processor: unified({
      rehypePlugins: [rehypeWrapTables, rehypeSponsoredLinks],
    }),
    shikiConfig: {
      theme: 'github-dark',
    },
  },
});
