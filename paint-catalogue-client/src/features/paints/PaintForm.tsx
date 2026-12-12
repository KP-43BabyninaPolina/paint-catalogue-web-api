import { useState, type SyntheticEvent } from 'react';
import type { BrandOutputDto, PaintCreateDto, PaintOutputDto } from '../../types/dto';
import { PAINT_TYPES, PaintType, TRANSPARENCIES, Transparency } from '../../types/enums';

interface PaintFormProps {
    brands: BrandOutputDto[];
    defaultBrandId: number;
    initialPaint: PaintOutputDto | null;
    submitting: boolean;
    onSubmit: (dto: PaintCreateDto, editingId: number | null) => Promise<boolean>;
    onCancelEdit: () => void;
}

const createDefaultForm = (brandId: number): PaintCreateDto => ({
    colorCode: '',
    colorName: '',
    type: PaintType.Watercolor,
    price: 100,
    volume: 10,
    lightfastness: 5,
    transparency: Transparency.Transparent,
    brandId,
});

/**
 * Form component for creating a new paint or updating an existing one.
 */
export function PaintForm({
                              brands,
                              defaultBrandId,
                              initialPaint,
                              submitting,
                              onSubmit,
                              onCancelEdit,
                          }: Readonly<PaintFormProps>) {
    const [formData, setFormData] = useState<PaintCreateDto>(() =>
        initialPaint
            ? {
                colorCode: initialPaint.colorCode,
                colorName: initialPaint.colorName,
                type: initialPaint.type,
                price: initialPaint.price,
                volume: initialPaint.volume,
                lightfastness: initialPaint.lightfastness,
                transparency: initialPaint.transparency,
                brandId: initialPaint.brand.id,
            }
            : createDefaultForm(defaultBrandId),
    );

    const editingId = initialPaint?.id ?? null;

    const getSubmitButtonLabel = (): string => {
        if (submitting) {
            return 'Saving...';
        }
        return editingId !== null ? 'Update Paint' : 'Create Paint';
    };

    const handleSubmit = async (event: SyntheticEvent<HTMLFormElement>) => {
        event.preventDefault();

        const payload: PaintCreateDto = {
            ...formData,
            colorCode: formData.colorCode.trim(),
            colorName: formData.colorName.trim(),
        };

        const succeeded = await onSubmit(payload, editingId);
        if (succeeded && editingId === null) {
            setFormData(createDefaultForm(defaultBrandId));
        }
    };

    return (
        <div className="card">
            <h2>{editingId !== null ? `Edit Paint #${editingId}` : 'Add New Paint'}</h2>
            <form onSubmit={handleSubmit} className="form-stack">
                <div className="form-row">
                    <label className="form-field">
                        <span>Brand *</span>
                        <select
                            value={formData.brandId}
                            onChange={(e) =>
                                setFormData({ ...formData, brandId: Number.parseInt(e.target.value, 10) })
                            }
                            required
                        >
                            <option value={0} disabled>
                                -- Select Brand --
                            </option>
                            {brands.map((brand) => (
                                <option key={brand.id} value={brand.id}>
                                    {brand.name} (ID: {brand.id})
                                </option>
                            ))}
                        </select>
                    </label>

                    <label className="form-field">
                        <span>Color Code (3 digits) *</span>
                        <input
                            type="text"
                            maxLength={3}
                            value={formData.colorCode}
                            onChange={(e) => setFormData({ ...formData, colorCode: e.target.value })}
                            placeholder="e.g. 715"
                            required
                        />
                    </label>
                </div>

                <label className="form-field">
                    <span>Color Name *</span>
                    <input
                        type="text"
                        value={formData.colorName}
                        onChange={(e) => setFormData({ ...formData, colorName: e.target.value })}
                        placeholder="e.g. Ultramarine"
                        required
                    />
                </label>

                <div className="form-row">
                    <label className="form-field">
                        <span>Paint Type *</span>
                        <select
                            value={formData.type}
                            onChange={(e) =>
                                setFormData({ ...formData, type: e.target.value as PaintCreateDto['type'] })
                            }
                        >
                            {PAINT_TYPES.map((type) => (
                                <option key={type} value={type}>
                                    {type}
                                </option>
                            ))}
                        </select>
                    </label>

                    <label className="form-field">
                        <span>Transparency *</span>
                        <select
                            value={formData.transparency}
                            onChange={(e) =>
                                setFormData({
                                    ...formData,
                                    transparency: e.target.value as PaintCreateDto['transparency'],
                                })
                            }
                        >
                            {TRANSPARENCIES.map((transparency) => (
                                <option key={transparency} value={transparency}>
                                    {transparency}
                                </option>
                            ))}
                        </select>
                    </label>
                </div>

                <div className="form-row-three">
                    <label className="form-field">
                        <span>Price (UAH) *</span>
                        <input
                            type="number"
                            step="0.01"
                            min={0.01}
                            value={formData.price}
                            onChange={(e) =>
                                setFormData({ ...formData, price: Number.parseFloat(e.target.value) || 0 })
                            }
                            required
                        />
                    </label>

                    <label className="form-field">
                        <span>Volume (ml) *</span>
                        <input
                            type="number"
                            step="0.1"
                            min={0.1}
                            value={formData.volume}
                            onChange={(e) =>
                                setFormData({ ...formData, volume: Number.parseFloat(e.target.value) || 0 })
                            }
                            required
                        />
                    </label>

                    <label className="form-field">
                        <span>Lightfastness (1-5) *</span>
                        <input
                            type="number"
                            min={1}
                            max={5}
                            value={formData.lightfastness}
                            onChange={(e) =>
                                setFormData({
                                    ...formData,
                                    lightfastness: Number.parseInt(e.target.value, 10) || 1,
                                })
                            }
                            required
                        />
                    </label>
                </div>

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