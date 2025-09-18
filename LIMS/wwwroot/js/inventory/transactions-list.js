$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    $('#transactions-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: function (json) {
                return json; 
            }
        },
        columns: [
            { data: 'transactionId', visible: false, searchable: false },
            {
                data: "transactionDate",
                width: "15%",
                render: function (data) {
                    if (!data) return '';
                    let date = new Date(data);
                    return date.toLocaleDateString('en-US', {
                        year: 'numeric',
                        month: 'short',
                        day: 'numeric'
                    });
                    // Example output: "Sep 16, 2025"
                }
            },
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
                        return row.quantity;
                    }
                    return '';
                }
            },
            {
                data: null,
                width: "10%",
                render: function (data, type, row) {
                    if (row.transactionType === 1) { // Out
                        return row.quantity;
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
