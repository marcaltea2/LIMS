$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    $('#test-properties-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: 'data'
        },
        columns: [
            { data: 'testPropertyId', visible: false, searchable: false },
            { data: 'testPropertyName', width: "50%", defaultContent: "" },
            {
                data: 'testPropertyMethod',
                width: "25%",
                render: function (data) {
                    return data && data.testPropertyMethodName ? data.testPropertyMethodName : '';
                }
            },
            {
                data: 'testPropertyCategory',
                width: "25%",
                render: function (data) {
                    return data && data.testPropertyCategoryName ? data.testPropertyCategoryName : '';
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
