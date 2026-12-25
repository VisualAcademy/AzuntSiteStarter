(() => {
  const dialog = document.querySelector('.az-notice-dialog');
  const menu = document.querySelector('.az-notice-menu');
  const list = document.querySelector('.az-notification-list');

  function openNotice(button) {
    const row = button.closest('tr');
    const time = (row || button).querySelector('time');
    dialog.querySelector('h2').textContent = row ? button.textContent : button.querySelector('strong').textContent;
    dialog.querySelector('strong').textContent = row ? row.cells[1].textContent : button.querySelector('.az-notice-meta span').textContent;
    dialog.querySelector('time').textContent = time.textContent + ' UTC';
    dialog.querySelector('time').dateTime = time.dateTime;
    dialog.querySelector('p').textContent = button.dataset.azNotice;
    if (!row) {
      const trigger = menu.querySelector('[data-az-action-trigger]');
      trigger.click();
      trigger.focus();
    }
    dialog.showModal();
  }

  menu.addEventListener('click', event => {
    const button = event.target.closest('[data-az-notice]');
    if (button) openNotice(button);
  });

  if (!list) return;
  const filters = list.querySelector('#az-notification-filters');
  const toggle = list.querySelector('[aria-controls="az-notification-filters"]');
  toggle.addEventListener('click', () => {
    filters.hidden = !filters.hidden;
    toggle.setAttribute('aria-expanded', String(!filters.hidden));
    if (!filters.hidden) filters.querySelector('input').focus();
  });

  for (const select of list.querySelectorAll('#az-notification-query select')) {
    select.addEventListener('change', () => select.form.requestSubmit());
  }

  list.querySelector('tbody').addEventListener('click', event => {
    const group = event.target.closest('.az-group button');
    if (group) {
      const collapse = group.getAttribute('aria-expanded') === 'true';
      group.setAttribute('aria-expanded', String(!collapse));
      let row = group.closest('tr').nextElementSibling;
      while (row?.classList.contains('az-entry')) {
        row.hidden = collapse;
        row = row.nextElementSibling;
      }
      return;
    }
    const button = event.target.closest('.az-entry')?.querySelector('[data-az-notice]');
    if (button && !window.getSelection()?.toString()) openNotice(button);
  });
})();
