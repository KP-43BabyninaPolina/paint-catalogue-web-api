import type { BrandOutputDto } from '../../types/dto';

interface BrandsTableProps {
    brands: BrandOutputDto[];
    loading: boolean;
    onRefresh: () => void;
    onDeleteAll: () => void;
    onViewBrandPaints: (brandId: number) => void;
    onEdit: (brand: BrandOutputDto) => void;
    onDeleteById: (brand: BrandOutputDto) => void;
}

/**
 * Displays the catalogue of brands with row-level and bulk actions.
 */
export function BrandsTable({
                                brands,
                                loading,
                                onRefresh,
                                onDeleteAll,
                                onViewBrandPaints,
                                onEdit,
                                onDeleteById,
                            }: Readonly<BrandsTableProps>) {
    const renderTableBody = () => {
        if (loading) {
            return <p className="muted-text">Loading brands...</p>;
        }

        if (brands.length === 0) {
            return <p className="muted-text">No brands found in the catalogue.</p>;
        }

        return (
            <div className="table-wrapper">
                <table>
                    <thead>
                    <tr>
                        <th>ID</th>
                        <th>Name</th>
                        <th>Country</th>
                        <th>Description</th>
                        <th>Actions</th>
                    </tr>
                    </thead>
                    <tbody>
                    {brands.map((brand) => (
                        <tr key={brand.id}>
                            <td>{brand.id}</td>
                            <td>
                                <strong>{brand.name}</strong>
                            </td>
                            <td>{brand.country}</td>
                            <td>{brand.description || '—'}</td>
                            <td className="actions-cell">
                                <button
                                    type="button"
                                    className="btn btn-small btn-secondary"
                                    onClick={() => onViewBrandPaints(brand.id)}
                                >
                                    View Paints
                                </button>
                                <button
                                    type="button"
                                    className="btn btn-small btn-secondary"
                                    onClick={() => onEdit(brand)}
                                >
                                    Edit
                                </button>
                                <button
                                    type="button"
                                    className="btn btn-small btn-danger"
                                    onClick={() => onDeleteById(brand)}
                                >
                                    Delete
                                </button>
                            </td>
                        </tr>
                    ))}
                    </tbody>
                </table>
            </div>
        );
    };

    return (
        <div className="card">
            <div className="table-header">
                <h2>All Brands ({brands.length})</h2>
                <div className="button-row">
                    <button type="button" className="btn btn-secondary" onClick={onRefresh}>
                        Refresh
                    </button>
                    <button
                        type="button"
                        className="btn btn-danger"
                        onClick={onDeleteAll}
                        disabled={brands.length === 0}
                    >
                        Delete All Brands
                    </button>
                </div>
            </div>

            {renderTableBody()}
        </div>
    );
}