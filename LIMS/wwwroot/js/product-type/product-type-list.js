$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    $('#product-types-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: ''
        },
        columns: [
            { data: 'productTypeId', visible: false, searchable: false },
            { data: 'productTypeCode', width: "30%", defaultContent: "" },
            { data: "productTypeName", width: "70%" },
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
