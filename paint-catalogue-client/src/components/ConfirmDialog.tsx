import { useEffect, useRef } from 'react';

interface ConfirmDialogProps {
    isOpen: boolean;
    title?: string;
    message: string;
    confirmLabel?: string;
    cancelLabel?: string;
    onConfirm: () => void;
    onCancel: () => void;
}

/**
 * Accessible confirmation modal dialog built on the native HTML <dialog> element.
 */
export function ConfirmDialog({
                                  isOpen,
                                  title = 'Warning',
                                  message,
                                  confirmLabel = 'Delete',
                                  cancelLabel = 'Cancel',
                                  onConfirm,
                                  onCancel,
                              }: Readonly<ConfirmDialogProps>) {
    const dialogRef = useRef<HTMLDialogElement>(null);

    useEffect(() => {
        const dialog = dialogRef.current;
        if (!dialog) {
            return;
        }

        if (isOpen && !dialog.open) {
            dialog.showModal();
        } else if (!isOpen && dialog.open) {
            dialog.close();
        }
    }, [isOpen]);

    return (
        <dialog
            ref={dialogRef}
            className="modal-dialog"
            aria-labelledby="confirm-dialog-title"
            onClose={onCancel}
        >
            <div className="modal-header">
                <h3 id="confirm-dialog-title">{title}</h3>
            </div>
            <p className="modal-body">{message}</p>
            <div className="modal-actions">
                <button type="button" className="btn btn-secondary" onClick={onCancel}>
                    {cancelLabel}
                </button>
                <button type="button" className="btn btn-danger" onClick={onConfirm}>
                    {confirmLabel}
                </button>
            </div>
        </dialog>
    );
}