export const site = {
  name: 'Andrew Bell',
  domain: 'theaielwaste.io',
  url: 'https://theaielwaste.io',
  description:
    'I automate the stuff I would otherwise do twice. Support work is where that shows up: Docker, a Synology, Cloudflare Tunnels. Marshalltown, Iowa.',
  email: 'abell@theaielwaste.io',
  github: 'https://github.com/theaielwaste',
  githubHandle: 'theaielwaste',
  homelab: 'https://github.com/theaielwaste/homelab',
  ddifmRepo: 'https://github.com/theaielwaste/dont-do-it-for-me',
  ddifmUrl: 'https://ddifm.io',
  ddifmPath: '/projects/dont-do-it-for-me/',
  ddifmTag: 'dont-do-it-for-me',
  linkedin: 'https://www.linkedin.com/in/andjbell',
  location: 'Marshalltown, Iowa',
  role: 'Technical Support Engineer & Automation Specialist',
  guidePath: '/blog/transform-your-synology-nas-with-docker-the-ultimate-guide/',
} as const;

export const personId = `${site.url}/#person`;
export const websiteId = `${site.url}/#website`;

export const nav = [
  { href: '/about/', label: 'About' },
  { href: '/projects/', label: 'Projects' },
  { href: '/blog/', label: 'Blog' },
  { href: '/now/', label: 'Now' },
  { href: '/uses/', label: 'Uses' },
  { href: '/resume.pdf', label: 'Resume' },
  { href: '/contact/', label: 'Contact' },
] as const;
