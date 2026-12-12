import { useState } from 'react';
import { BrandsSection } from './features/brands/BrandsSection';
import { PaintsSection } from './features/paints/PaintsSection';

type ActiveTab = 'paints' | 'brands';

/**
 * Root single-page application component with state-driven tab navigation.
 */
export function App() {
  const [activeTab, setActiveTab] = useState<ActiveTab>('paints');
  const [brandFilterForPaints, setBrandFilterForPaints] = useState<number | null>(null);

  const handleViewBrandPaints = (brandId: number) => {
    setBrandFilterForPaints(brandId);
    setActiveTab('paints');
  };

  return (
      <div className="app-shell">
        <header className="app-header">
          <div className="header-content">
            <div>
              <h1>Art Paints Catalogue</h1>
              <p className="subtitle">React + TypeScript + Fetch API Client</p>
            </div>

            <nav className="tab-nav" aria-label="Catalogue sections">
              <button
                  type="button"
                  className={`tab-btn ${activeTab === 'paints' ? 'active' : ''}`}
                  onClick={() => setActiveTab('paints')}
              >
                Paints
              </button>
              <button
                  type="button"
                  className={`tab-btn ${activeTab === 'brands' ? 'active' : ''}`}
                  onClick={() => {
                    setBrandFilterForPaints(null);
                    setActiveTab('brands');
                  }}
              >
                Brands
              </button>
            </nav>
          </div>
        </header>

        <main className="main-content">
          {activeTab === 'paints' ? (
              <PaintsSection
                  key={brandFilterForPaints ?? 'all'}
                  initialBrandFilter={brandFilterForPaints}
                  onClearInitialBrandFilter={() => setBrandFilterForPaints(null)}
              />
          ) : (
              <BrandsSection onViewBrandPaints={handleViewBrandPaints} />
          )}
        </main>
      </div>
  );
}

export default App;