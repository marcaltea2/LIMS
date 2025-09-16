$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    $('#items-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: ''
        },
        columns: [
            { data: 'itemId', visible: false, searchable: false },
            { data: "name", width: "65%" },
            {
                data: 'inventoryItemCategory',
                width: "15%",
                render: function (data) {
                    return data && data.categoryName ? data.categoryName : '';
                }
            },
            { data: 'criticalLevel', width: "20%" }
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
