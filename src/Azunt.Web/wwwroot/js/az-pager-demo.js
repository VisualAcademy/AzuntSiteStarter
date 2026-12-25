(() => {
  const examples = document.querySelector('.az-pager-examples');
  const count = document.querySelector('#az-records');
  const projects = ['Juniper Bay', 'Cloud Harbor', 'Aster Cove', 'Cedar Hill', 'Silver Lake'];
  const statuses = ['Active', 'In review', 'Completed', 'Active'];

  examples.addEventListener('az-page-change', event => {
    const { offset, pageSize, totalCount } = event.detail;
    const body = event.target.closest('article').querySelector('tbody');
    body.replaceChildren();
    if (!totalCount) {
      const empty = body.insertRow().insertCell();
      empty.colSpan = 3;
      empty.textContent = 'No records found.';
      return;
    }
    for (let i = offset; i < Math.min(totalCount, offset + pageSize); i++) {
      const row = body.insertRow();
      row.insertCell().textContent = 'AZ-' + String(i + 1).padStart(3, '0');
      row.insertCell().textContent = projects[i % projects.length];
      row.insertCell().textContent = statuses[i % statuses.length];
    }
  });

  function refresh() {
    for (const pager of examples.querySelectorAll('[data-az-pager]')) {
      pager.dispatchEvent(new CustomEvent('az-pager-update', {
        bubbles: true, detail: { totalCount: Number(count.value) }
      }));
    }
  }
  count.addEventListener('change', refresh);
  refresh();
})();
