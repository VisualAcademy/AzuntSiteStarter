// The native modal dialog provides the top layer, inert background and focus containment.
const initialized = new WeakSet();

export function show(dialog) {
    if (!dialog || dialog.open) return;

    if (!initialized.has(dialog)) {
        dialog.addEventListener('cancel', event => {
            // Escape follows the same Blazor cancellation path as the Cancel button.
            event.preventDefault();
            const cancel = dialog.querySelector('[data-az-confirm-cancel]');
            if (cancel && !cancel.disabled) cancel.click();
        });
        initialized.add(dialog);
    }

    dialog.showModal();
    dialog.querySelector('[data-az-confirm-cancel]')?.focus();
}

export function close(dialog) {
    if (dialog?.open) dialog.close();
}
