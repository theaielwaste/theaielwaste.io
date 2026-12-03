export const site = {
  name: 'Andrew Bell',
  domain: 'theaielwaste.io',
  url: 'https://theaielwaste.io',
  description:
    'Technical Support Engineer and automation specialist. Docker, Synology, Tailscale, and Cloudflare Tunnels. Freelance since 2020. Remote, USA.',
  email: 'abell@theaielwaste.io',
  github: 'https://github.com/theaielwaste',
  githubHandle: 'theaielwaste',
  homelab: 'https://github.com/theaielwaste/homelab',
  linkedin: 'https://www.linkedin.com/in/andjbell',
  location: 'Remote, USA',
  role: 'Technical Support Engineer & Automation Specialist',
  guidePath: '/blog/transform-your-synology-nas-with-docker-the-ultimate-guide/',
} as const;

export const nav = [
  { href: '/about/', label: 'About' },
  { href: '/projects/', label: 'Projects' },
  { href: '/blog/', label: 'Blog' },
  { href: '/resume/', label: 'Résumé' },
  { href: '/contact/', label: 'Contact' },
] as const;
