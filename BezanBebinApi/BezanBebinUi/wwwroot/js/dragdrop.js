window.initializeDragDrop = (dotNetHelper) => {
    const table = document.getElementById('sortable');
    if (!table) return;

    new Sortable(table, {
        animation: 150,
        ghostClass: 'sortable-ghost',
        onEnd: function (evt) {
            const orderedIds = Array.from(table.querySelectorAll('tr'))
                .map(row => row.getAttribute('data-id'))
                .filter(id => id);
            dotNetHelper.invokeMethodAsync('UpdateOrder', orderedIds);
        }
    });
};
