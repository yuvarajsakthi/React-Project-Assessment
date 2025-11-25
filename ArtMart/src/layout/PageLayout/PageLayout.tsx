import type { ReactNode } from 'react';
import Header from './Header';
import Footer from './Footer';
import './pageLayout.css';

interface PageLayoutProps {
  children: ReactNode;
}

const PageLayout = ({ children }: PageLayoutProps) => {
  return (
    <div className="page-layout">
      <Header />
      <main className="main-content">{children}</main>
      <Footer />
    </div>
  );
};

export default PageLayout;