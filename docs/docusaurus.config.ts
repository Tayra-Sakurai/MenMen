import {themes as prismThemes} from 'prism-react-renderer';
import type {Config} from '@docusaurus/types';
import type * as Preset from '@docusaurus/preset-classic';

// This runs in Node.js - Don't use client-side code here (browser APIs, JSX...)

const config: Config = {
  title: 'MenMen',
  tagline: 'A local-first personal finance application for Windows 11 with on-device AI.',
  favicon: 'img/favicon.ico',

  // Future flags, see https://docusaurus.io/docs/api/docusaurus-config#future
  future: {
    v4: true, // Improve compatibility with the upcoming Docusaurus v4
  },

  // Set the production url of your site here
  url: 'https://tayra-sakurai.github.io',
  // Set the /<baseUrl>/ pathname under which your site is served
  // For GitHub pages deployment, it is often '/<projectName>/'
  baseUrl: '/MenMen/',

  // GitHub pages deployment config.
  organizationName: 'Tayra-Sakurai',
  projectName: 'MenMen',

  onBrokenLinks: 'throw',

  i18n: {
    defaultLocale: 'en',
    locales: ['en'],
  },

  presets: [
    [
      'classic',
      {
        docs: {
          sidebarPath: './sidebars.ts',
          editUrl: 'https://github.com/Tayra-Sakurai/MenMen/tree/master/docs/',
        },
        blog: {
          showReadingTime: true,
          blogTitle: 'MenMen Blog',
          blogDescription: 'Development updates, design notes, and release highlights for MenMen.',
          feedOptions: {
            type: ['rss', 'atom'],
            xslt: true,
          },
          editUrl: 'https://github.com/Tayra-Sakurai/MenMen/tree/master/docs/',
          onInlineTags: 'warn',
          onInlineAuthors: 'warn',
          onUntruncatedBlogPosts: 'warn',
        },
        theme: {
          customCss: './src/css/custom.css',
        },
      } satisfies Preset.Options,
    ],
  ],

  themeConfig: {
    colorMode: {
      respectPrefersColorScheme: true,
    },
    navbar: {
      title: 'MenMen',
      logo: {
        alt: 'MenMen Logo',
        src: 'img/logo.svg',
      },
      items: [
        {
          type: 'docSidebar',
          sidebarId: 'guideSidebar',
          position: 'left',
          label: 'User Guide',
        },
        {to: '/blog', label: 'Blog', position: 'left'},
        {
          href: 'https://github.com/Tayra-Sakurai/MenMen/releases',
          label: 'Releases',
          position: 'right',
        },
        {
          href: 'https://github.com/Tayra-Sakurai/MenMen',
          label: 'GitHub',
          position: 'right',
        },
      ],
    },
    footer: {
      style: 'dark',
      links: [
        {
          title: 'User Guide',
          items: [
            {
              label: 'Introduction',
              to: '/docs/intro',
            },
            {
              label: 'Installation',
              to: '/docs/getting-started/installation',
            },
            {
              label: 'Recording Items',
              to: '/docs/using-menmen/items',
            },
            {
              label: 'Local AI & Engine',
              to: '/docs/advanced/local-ai-and-engine',
            },
          ],
        },
        {
          title: 'Project',
          items: [
            {
              label: 'Contributing',
              href: 'https://github.com/Tayra-Sakurai/MenMen/blob/master/CONTRIBUTING.md',
            },
            {
              label: 'Accessibility Policy',
              href: 'https://github.com/Tayra-Sakurai/MenMen/blob/master/ACCESSIBILITY.md',
            },
            {
              label: 'Security Policy',
              href: 'https://github.com/Tayra-Sakurai/MenMen/blob/master/SECURITY.md',
            },
          ],
        },
        {
          title: 'More',
          items: [
            {
              label: 'Blog',
              to: '/blog',
            },
            {
              label: 'Releases',
              href: 'https://github.com/Tayra-Sakurai/MenMen/releases',
            },
            {
              label: 'GitHub',
              href: 'https://github.com/Tayra-Sakurai/MenMen',
            },
          ],
        },
      ],
      copyright: `Copyright © ${new Date().getFullYear()} Tayra Sakurai. Licensed under GPL-3.0-or-later. Built with Docusaurus.`,
    },
    prism: {
      theme: prismThemes.github,
      darkTheme: prismThemes.dracula,
      additionalLanguages: ['powershell', 'csharp', 'json'],
    },
  } satisfies Preset.ThemeConfig,
};

export default config;
