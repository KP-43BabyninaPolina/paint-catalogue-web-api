import { useCallback, useEffect, useState } from 'react';
import { brandsApi } from '../../api/brandsApi';
import { paintsApi } from '../../api/paintsApi';
import type { BrandOutputDto, PaintCreateDto, PaintOutputDto } from '../../types/dto';

/**
 * Encapsulates state management, brand filtering, and Fetch API operations for paints.
 */
export function usePaints(
    initialBrandFilter: number | null,
    onClearInitialBrandFilter: () => void,
) {
    const [paints, setPaints] = useState<PaintOutputDto[]>([]);
    const [brands, setBrands] = useState<BrandOutputDto[]>([]);
    const [selectedBrandFilter, setSelectedBrandFilter] = useState<number | 'all'>(
        initialBrandFilter ?? 'all',
    );

    const [loading, setLoading] = useState<boolean>(true);
    const [submitting, setSubmitting] = useState<boolean>(false);
    const [error, setError] = useState<string | null>(null);
    const [successMessage, setSuccessMessage] = useState<string | null>(null);

    const [editingPaint, setEditingPaint] = useState<PaintOutputDto | null>(null);
    const [inspectedPaint, setInspectedPaint] = useState<PaintOutputDto | null>(null);

    const clearFeedback = useCallback(() => {
        setError(null);
        setSuccessMessage(null);
    }, []);

    const loadData = useCallback(async (brandFilter: number | 'all') => {
        setLoading(true);
        setError(null);
        try {
            const [brandsData, paintsData] = await Promise.all([
                brandsApi.getAll(),
                brandFilter === 'all'
                    ? paintsApi.getAll()
                    : brandsApi.getPaintsByBrandId(brandFilter),
            ]);

            setBrands(brandsData);
            setPaints(paintsData);
        } catch (err: unknown) {
            setError(err instanceof Error ? err.message : 'Failed to load paints.');
        } finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        void loadData(selectedBrandFilter);
    }, [loadData, selectedBrandFilter]);

    const changeBrandFilter = (value: string) => {
        clearFeedback();
        if (initialBrandFilter !== null) {
            onClearInitialBrandFilter();
        }
        setSelectedBrandFilter(value === 'all' ? 'all' : Number.parseInt(value, 10));
    };

    const startEdit = (paint: PaintOutputDto) => {
        clearFeedback();
        setEditingPaint(paint);
    };

    const cancelEdit = () => {
        setEditingPaint(null);
    };

    const savePaint = async (dto: PaintCreateDto, editingId: number | null): Promise<boolean> => {
        clearFeedback();
        setSubmitting(true);

        try {
            if (editingId !== null) {
                const updated = await paintsApi.update(editingId, dto);
                if (selectedBrandFilter !== 'all' && updated.brand.id !== selectedBrandFilter) {
                    setPaints((prev) => prev.filter((p) => p.id !== editingId));
                } else {
                    setPaints((prev) => prev.map((p) => (p.id === editingId ? updated : p)));
                }
                if (inspectedPaint?.id === editingId) {
                    setInspectedPaint(updated);
                }
                setEditingPaint(null);
                setSuccessMessage(`Paint #${updated.id} ("${updated.fullTitle}") updated successfully.`);
            } else {
                const created = await paintsApi.create(dto);
                if (selectedBrandFilter === 'all' || created.brand.id === selectedBrandFilter) {
                    setPaints((prev) => [...prev, created]);
                }
                setSuccessMessage(`Paint #${created.id} ("${created.fullTitle}") created successfully.`);
            }
            return true;
        } catch (err: unknown) {
            setError(err instanceof Error ? err.message : 'Failed to save paint.');
            return false;
        } finally {
            setSubmitting(false);
        }
    };
    
    const [pendingConfirm, setPendingConfirm] = useState<{
        message: string;
        onConfirm: () => Promise<void>;
    } | null>(null);

    const cancelConfirm = () => {
        setPendingConfirm(null);
    };

    const confirmPendingAction = async () => {
        if (!pendingConfirm) {
            return;
        }
        const action = pendingConfirm.onConfirm;
        setPendingConfirm(null);
        await action();
    };

    const executeDeletePaintById = async (paint: PaintOutputDto) => {
        clearFeedback();
        try {
            await paintsApi.deleteById(paint.id);
            setPaints((prev) => prev.filter((p) => p.id !== paint.id));
            if (editingPaint?.id === paint.id) {
                setEditingPaint(null);
            }
            if (inspectedPaint?.id === paint.id) {
                setInspectedPaint(null);
            }
            setSuccessMessage(`Paint "${paint.fullTitle}" deleted.`);
        } catch (err: unknown) {
            setError(err instanceof Error ? err.message : 'Failed to delete paint.');
        }
    };

    const deletePaintById = (paint: PaintOutputDto) => {
        setPendingConfirm({
            message: `Delete paint "${paint.fullTitle}" (ID: ${paint.id})?`,
            onConfirm: () => executeDeletePaintById(paint),
        });
    };

    const executeDeleteAllPaints = async () => {
        clearFeedback();
        try {
            await paintsApi.deleteAll();
            setPaints([]);
            setInspectedPaint(null);
            setEditingPaint(null);
            setSuccessMessage('All paints have been deleted.');
        } catch (err: unknown) {
            setError(err instanceof Error ? err.message : 'Failed to delete all paints.');
        }
    };

    const deleteAllPaints = () => {
        setPendingConfirm({
            message: 'Are you sure you want to delete ALL paints from the catalogue?',
            onConfirm: executeDeleteAllPaints,
        });
    };

    return {
        paints,
        brands,
        selectedBrandFilter,
        changeBrandFilter,
        loading,
        submitting,
        error,
        setError,
        successMessage,
        clearFeedback,
        editingPaint,
        startEdit,
        cancelEdit,
        inspectedPaint,
        setInspectedPaint,
        refreshData: () => loadData(selectedBrandFilter),
        savePaint,
        pendingConfirm,
        confirmPendingAction,
        cancelConfirm,
        deletePaintById,
        deleteAllPaints,
    };
}