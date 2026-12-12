import type { BrandOutputDto, PaintOutputDto } from '../../types/dto';

interface PaintsTableProps {
    paints: PaintOutputDto[];
    brands: BrandOutputDto[];
    selectedBrandFilter: number | 'all';
    loading: boolean;
    onFilterChange: (value: string) => void;
    onRefresh: () => void;
    onDeleteAll: () => void;
    onEdit: (paint: PaintOutputDto) => void;
    onDeleteById: (paint: PaintOutputDto) => void;
}

/**
 * Displays the paints catalogue table with brand filtering and row/bulk actions.
 */
export function PaintsTable({
                                paints,
                                brands,
                                selectedBrandFilter,
                                loading,
                                onFilterChange,
                                onRefresh,
                                onDeleteAll,
                                onEdit,
                                onDeleteById,
                            }: Readonly<PaintsTableProps>) {
    const renderTableBody = () => {
        if (loading) {
            return <p className="muted-text">Loading paints...</p>;
        }

        if (paints.length === 0) {
            return <p className="muted-text">No paints found for the selected filter.</p>;
        }

        return (
            <div className="table-wrapper">
                <table>
                    <thead>
                    <tr>
                        <th>ID</th>
                        <th>Full Title</th>
                        <th>Brand</th>
                        <th>Code</th>
                        <th>Type</th>
                        <th>Transparency</th>
                        <th>Lightfastness</th>
                        <th>Volume</th>
                        <th>Price</th>
                        <th>Actions</th>
                    </tr>
                    </thead>
                    <tbody>
                    {paints.map((paint) => (
                        <tr key={paint.id}>
                            <td>{paint.id}</td>
                            <td>
                                <strong>{paint.fullTitle}</strong>
                            </td>
                            <td>{paint.brand.name}</td>
                            <td>{paint.colorCode}</td>
                            <td>{paint.type}</td>
                            <td>{paint.transparency}</td>
                            <td>{paint.lightfastness} / 5</td>
                            <td>{paint.volume} ml</td>
                            <td>{paint.price.toFixed(2)} UAH</td>
                            <td className="actions-cell">
                                <button
                                    type="button"
                                    className="btn btn-small btn-secondary"
                                    onClick={() => onEdit(paint)}
                                >
                                    Edit
                                </button>
                                <button
                                    type="button"
                                    className="btn btn-small btn-danger"
                                    onClick={() => onDeleteById(paint)}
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
                <div className="table-title-group">
                    <h2>Paints Catalogue ({paints.length})</h2>
                    <select
                        aria-label="Filter paints by brand"
                        value={selectedBrandFilter}
                        onChange={(e) => onFilterChange(e.target.value)}
                        className="filter-select"
                    >
                        <option value="all">All Brands</option>
                        {brands.map((brand) => (
                            <option key={brand.id} value={brand.id}>
                                Brand: {brand.name}
                            </option>
                        ))}
                    </select>
                </div>

                <div className="button-row">
                    <button type="button" className="btn btn-secondary" onClick={onRefresh}>
                        Refresh
                    </button>
                    <button
                        type="button"
                        className="btn btn-danger"
                        onClick={onDeleteAll}
                        disabled={paints.length === 0}
                    >
                        Delete All Paints
                    </button>
                </div>
            </div>

            {renderTableBody()}
        </div>
    );
}