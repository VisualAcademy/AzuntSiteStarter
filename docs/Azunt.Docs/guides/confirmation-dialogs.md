# Confirmation dialogs

The **UI COMPONENTS > Modals** entry in the authenticated dashboard opens `/dashboard/ui/modals`. The MVC and Blazor navigation shells share this menu entry. The destination is a Blazor Interactive Server page.

## Approve All

The confirmation footer follows one convention: **Cancel** on the left and the primary **Approve All** action on the right. Use a short action-oriented title, a concise explanation, and a visible primary action. Do not approve related items implicitly.

The gallery includes two interactive examples:

- Standard batch approval: approve three sample items or cancel without changes, then reset the example.
- Approval prerequisites: open a blocked confirmation, review the pending prerequisites, cancel, mark the demo reviews complete, and reopen to approve.

All example state is temporary. No database rows, application settings, or audit records are changed.

## Reuse the component

```razor
@using Azunt.Web.Components.Shared.Modals

<button type="button" @onclick="OpenAsync">Approve All</button>
<AzuntConfirmDialog @ref="dialog"
                    Title="Approve All Items"
                    Message="Approve all pending items?"
                    OnConfirm="ApproveAsync" />

@code {
    private AzuntConfirmDialog? dialog;
    private Task OpenAsync() => dialog?.OpenAsync() ?? Task.CompletedTask;
    private Task ApproveAsync() => Task.CompletedTask; // Replace with your service call.
}
```

Render the component before opening it, and call `OpenAsync` from an interactive event. The component uses the existing core stylesheet, `/css/azunt-modals.css`, and the browser-native `dialog` via the lazily imported `/js/azunt-confirm-dialog.js` module. The Blazor application host already references the stylesheets. No extra package or UI framework is required.

| Parameter | Purpose |
| --- | --- |
| `Title`, `Message` | Accessible title and description |
| `ConfirmText`, `CancelText`, `BusyText` | Action labels |
| `ConfirmDisabled` | Blocks confirmation when prerequisites are not met |
| `ChildContent` | Additional content such as prerequisite warnings |
| `OnConfirm` | Async confirmation callback |
| `OnCancel` | Optional cancellation callback |

The native modal makes the background inert and constrains focus to the dialog. Initial focus is placed on Cancel; Escape invokes the same cancellation action while idle. Both actions are disabled while confirmation is running. Clicking the backdrop does not dismiss the dialog. Exceptions from the confirmation callback are logged and a generic error is displayed; review the operation state before retrying.

The UI does **not** replace server-side authorization, validation, transactions, or idempotency. For production callbacks, enforce those rules in the application service and handle partial success explicitly. Use current browser versions with native `HTMLDialogElement.showModal()` support.

## Add more UI patterns

Add future demo pages under `Components/Pages/UiComponents`, shared implementations under `Components/Shared`, and matching links in `DashboardNavigationCatalog.cs`. Keep demo state separate from real business services and use the `az-` design vocabulary.

## Verification

After building and signing in, open **Modals** from the dashboard menu. Check both examples, Cancel and Escape, keyboard Tab navigation, approval button order, disabled and busy states, reset, and narrow viewport layout. Confirm that returning to the MVC dashboard and reopening the gallery works without changing the existing shell or authentication behavior.
