import type {ReactNode} from 'react';
import clsx from 'clsx';
import useBaseUrl from '@docusaurus/useBaseUrl';
import Heading from '@theme/Heading';
import styles from './styles.module.css';

type FeatureItem = {
  title: string;
  imageSrc: string;
  description: ReactNode;
};

const FeatureList: FeatureItem[] = [
  {
    title: 'Local-First & Private',
    imageSrc: 'img/feature-local-first.svg',
    description: (
      <>
        Your financial records, categories, and embeddings stay on your device
        in a local SQLite database managed by Entity Framework Core.
      </>
    ),
  },
  {
    title: 'Clear Tracking & Charts',
    imageSrc: 'img/feature-tracking.svg',
    description: (
      <>
        Follow weekly income and expense trends on the Home chart, track payment
        method balances, and organize items with hierarchical categories and
        budgets.
      </>
    ),
  },
  {
    title: 'On-Device AI & Accessible UI',
    imageSrc: 'img/feature-local-ai.svg',
    description: (
      <>
        Powered by local Ollama embeddings and optional ONNX category
        suggestions inside a native Windows 11 WinUI app with Voice Guide
        support.
      </>
    ),
  },
];

function Feature({title, imageSrc, description}: FeatureItem) {
  const resolvedSrc = useBaseUrl(imageSrc);
  return (
    <div className={clsx('col col--4')}>
      <div className="text--center">
        <img className={styles.featureSvg} src={resolvedSrc} alt="" aria-hidden="true" />
      </div>
      <div className="text--center padding-horiz--md">
        <Heading as="h3">{title}</Heading>
        <p>{description}</p>
      </div>
    </div>
  );
}

export default function HomepageFeatures(): ReactNode {
  return (
    <section className={styles.features}>
      <div className="container">
        <div className="row">
          {FeatureList.map((props, idx) => (
            <Feature key={idx} {...props} />
          ))}
        </div>
      </div>
    </section>
  );
}
