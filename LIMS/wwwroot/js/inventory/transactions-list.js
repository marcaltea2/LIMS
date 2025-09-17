$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    $('#transactions-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: ''
        },
        columns: [
            { data: 'itemId', visible: false, searchable: false },
            { data: "transactionDate", width: "15%" },
            {
                data: 'inventoryItem',
                width: "45%",
                render: function (data) {
                    return data && data.name ? data.name : '';
                }
            },
            {
                data: 'labLocation',
                width: "20%",
                render: function (data) {
                    return data && data.name ? data.name : '';
                }
            },
            {
                data: null,
                width: "10%",
                render: function (data, type, row) {
                    if (row.transactionType === 0) { // In
                        return `<span class="badge bg-success text-white">${row.quantity}</span>`;
                    }
                    return '';
                }
            },
            {
                data: null,
                width: "10%",
                render: function (data, type, row) {
                    if (row.transactionType === 1) { // Out
                        return `<span class="badge bg-danger text-white">${row.quantity}</span>`;
                    }
                    return '';
                }
            }
        ],
        columnDefs: [
            { className: 'text-center', targets: '_all' }
        ],
        responsive: false,
        pageLength: 10,
        language: {
            emptyTable: "No data available in table"
        }
    });
});
