import type {ReactNode} from 'react';
import clsx from 'clsx';
import Link from '@docusaurus/Link';
import useDocusaurusContext from '@docusaurus/useDocusaurusContext';
import Layout from '@theme/Layout';
import HomepageFeatures from '@site/src/components/HomepageFeatures';
import Heading from '@theme/Heading';

import styles from './index.module.css';

function HomepageHeader() {
  const {siteConfig} = useDocusaurusContext();
  return (
    <header className={clsx('hero hero--primary', styles.heroBanner)}>
      <div className="container">
        <Heading as="h1" className="hero__title">
          {siteConfig.title}
        </Heading>
        <p className="hero__subtitle">{siteConfig.tagline}</p>
        <div className={styles.buttons}>
          <Link
            className="button button--secondary button--lg"
            to="/docs/intro">
            Read the User Guide
          </Link>
          <Link
            className="button button--outline button--secondary button--lg"
            to="/blog">
            Read the Blog
          </Link>
        </div>
      </div>
    </header>
  );
}

type QuickLinkItem = {
  title: string;
  description: string;
  to: string;
  label: string;
};

const QuickLinks: QuickLinkItem[] = [
  {
    title: 'Getting Started',
    description:
      'Check Windows 11 and Ollama requirements, install the MSIX package, and prepare the embedding model.',
    to: '/docs/getting-started/installation',
    label: 'Install MenMen',
  },
  {
    title: 'Everyday Usage',
    description:
      'Learn how to view weekly trends, manage payment methods, categories, and budgets, record items, and adjust settings.',
    to: '/docs/using-menmen/items',
    label: 'Explore the Guide',
  },
  {
    title: 'Local AI & Storage',
    description:
      'Understand how 128-dimensional embeddings, optional ONNX suggestions, and the background engine work.',
    to: '/docs/advanced/local-ai-and-engine',
    label: 'Learn How It Works',
  },
];

function HomepageQuickLinks() {
  return (
    <section className={styles.quickLinks}>
      <div className="container">
        <div className="row">
          {QuickLinks.map((item) => (
            <div key={item.title} className="col col--4 margin-bottom--lg">
              <div className={clsx('card shadow--lw', styles.quickCard)}>
                <div className="card__header">
                  <Heading as="h3">{item.title}</Heading>
                </div>
                <div className={clsx('card__body', styles.quickCardBody)}>
                  <p>{item.description}</p>
                </div>
                <div className="card__footer">
                  <Link className="button button--primary button--block" to={item.to}>
                    {item.label}
                  </Link>
                </div>
              </div>
            </div>
          ))}
        </div>
      </div>
    </section>
  );
}

export default function Home(): ReactNode {
  const {siteConfig} = useDocusaurusContext();
  return (
    <Layout
      title={siteConfig.title}
      description="MenMen is a local-first personal finance application for Windows 11 built with .NET 11, Windows App SDK, and WinUI.">
      <HomepageHeader />
      <main>
        <HomepageFeatures />
        <HomepageQuickLinks />
      </main>
    </Layout>
  );
}
