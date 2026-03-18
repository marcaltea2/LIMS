$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    $('#products-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: 'data'
        },
        columns: [
            { data: 'productId', visible: false, searchable: false },
            { data: 'productCode', width: "20%", defaultContent: "" },
            { data: "productName", width: "65%" },
            {
                data: 'productType',
                width: "15%",
                render: function (data) {
                    return data && data.productTypeName ? data.productTypeName : '';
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
