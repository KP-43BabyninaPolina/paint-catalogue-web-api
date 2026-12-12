import { brandsApi } from '../../api/brandsApi';
import { FeedbackBanner } from '../../components/FeedbackBanner';
import { LookupByIdCard } from '../../components/LookupByIdCard';
import { BrandForm } from './BrandForm';
import { BrandsTable } from './BrandsTable';
import { useBrands } from './useBrands';
import { ConfirmDialog } from "../../components/ConfirmDialog";

interface BrandsSectionProps {
    onViewBrandPaints: (brandId: number) => void;
}

/**
 * Composes the Brands tab from specialized form, lookup, and table components.
 */
export function BrandsSection({ onViewBrandPaints }: Readonly<BrandsSectionProps>) {
    const {
        brands,
        loading,
        submitting,
        error,
        setError,
        successMessage,
        clearFeedback,
        editingBrand,
        startEdit,
        cancelEdit,
        inspectedBrand,
        setInspectedBrand,
        loadBrands,
        saveBrand,
        pendingConfirm,
        confirmPendingAction,
        cancelConfirm,
        deleteBrandById,
        deleteAllBrands,
    } = useBrands();

    return (
        <section className="section-container">
            <FeedbackBanner error={error} successMessage={successMessage} />

            <div className="grid-two-columns">
                <BrandForm
                    key={editingBrand?.id ?? 'create'}
                    initialBrand={editingBrand}
                    submitting={submitting}
                    onSubmit={saveBrand}
                    onCancelEdit={cancelEdit}
                />

                <LookupByIdCard
                    title="Find Brand by ID"
                    placeholder="Enter Brand ID..."
                    buttonLabel="Get Brand"
                    entityLabel="Brand"
                    item={inspectedBrand}
                    onItemChange={setInspectedBrand}
                    onLookup={brandsApi.getById}
                    onError={setError}
                    onClearFeedback={clearFeedback}
                    renderDetails={(brand, onClose) => (
                        <div className="details-box">
                            <div className="details-header">
                                <strong>
                                    #{brand.id} — {brand.name}
                                </strong>
                                <button type="button" className="btn-link" onClick={onClose}>
                                    Close
                                </button>
                            </div>
                            <p>
                                <strong>Country:</strong> {brand.country}
                            </p>
                            <p>
                                <strong>Description:</strong> {brand.description || '—'}
                            </p>
                        </div>
                    )}
                />
            </div>

            <BrandsTable
                brands={brands}
                loading={loading}
                onRefresh={() => loadBrands()}
                onDeleteAll={deleteAllBrands}
                onViewBrandPaints={onViewBrandPaints}
                onEdit={startEdit}
                onDeleteById={deleteBrandById}
            />

            <ConfirmDialog
                isOpen={pendingConfirm !== null}
                title="Warning"
                message={pendingConfirm?.message ?? ''}
                onConfirm={() => confirmPendingAction()}
                onCancel={cancelConfirm}
            />
        </section>
    );
}