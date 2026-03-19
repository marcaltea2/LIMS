$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    $('#test-property-categories-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: 'data'
        },
        columns: [
            { data: 'testPropertyCategoryId', visible: false, searchable: false },
            { data: 'testPropertyCategoryName', width: "50%" },
            {
                data: 'productType',
                width: "50%",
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
