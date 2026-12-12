import { useState, type SyntheticEvent } from 'react';
import type { BrandCreateDto, BrandOutputDto } from '../../types/dto';

interface BrandFormProps {
    initialBrand: BrandOutputDto | null;
    submitting: boolean;
    onSubmit: (dto: BrandCreateDto, editingId: number | null) => Promise<boolean>;
    onCancelEdit: () => void;
}

const EMPTY_FORM: BrandCreateDto = {
    name: '',
    country: '',
    description: '',
};

/**
 * Form component for creating a new brand or updating an existing one.
 */
export function BrandForm({
                              initialBrand,
                              submitting,
                              onSubmit,
                              onCancelEdit,
                          }: Readonly<BrandFormProps>) {
    const [formData, setFormData] = useState<BrandCreateDto>(() =>
        initialBrand
            ? {
                name: initialBrand.name,
                country: initialBrand.country,
                description: initialBrand.description ?? '',
            }
            : EMPTY_FORM,
    );

    const editingId = initialBrand?.id ?? null;

    const getSubmitButtonLabel = (): string => {
        if (submitting) {
            return 'Saving...';
        }
        return editingId !== null ? 'Update Brand' : 'Create Brand';
    };

    const handleSubmit = async (event: SyntheticEvent<HTMLFormElement>) => {
        event.preventDefault();

        const payload: BrandCreateDto = {
            name: formData.name.trim(),
            country: formData.country.trim(),
            description: formData.description?.trim() ? formData.description.trim() : null,
        };

        const succeeded = await onSubmit(payload, editingId);
        if (succeeded && editingId === null) {
            setFormData(EMPTY_FORM);
        }
    };

    return (
        <div className="card">
            <h2>{editingId !== null ? `Edit Brand #${editingId}` : 'Add New Brand'}</h2>
            <form onSubmit={handleSubmit} className="form-stack">
                <label className="form-field">
                    <span>Name *</span>
                    <input
                        type="text"
                        value={formData.name}
                        onChange={(e) => setFormData({ ...formData, name: e.target.value })}
                        placeholder="e.g. Rosa Gallery"
                        required
                    />
                </label>

                <label className="form-field">
                    <span>Country *</span>
                    <input
                        type="text"
                        value={formData.country}
                        onChange={(e) => setFormData({ ...formData, country: e.target.value })}
                        placeholder="e.g. Ukraine"
                        required
                    />
                </label>

                <label className="form-field">
                    <span>Description</span>
                    <textarea
                        rows={3}
                        value={formData.description ?? ''}
                        onChange={(e) => setFormData({ ...formData, description: e.target.value })}
                        placeholder="Optional manufacturer description..."
                    />
                </label>

                <div className="button-row">
                    <button type="submit" className="btn btn-primary" disabled={submitting}>
                        {getSubmitButtonLabel()}
                    </button>
                    {editingId !== null && (
                        <button type="button" className="btn btn-secondary" onClick={onCancelEdit}>
                            Cancel
                        </button>
                    )}
                </div>
            </form>
        </div>
    );
}