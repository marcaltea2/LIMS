$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    $('#test-property-method-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: ''
        },
        columns: [
            { data: 'testPropertyMethodId', visible: false, searchable: false },
            { data: 'testPropertyMethodName', width: "100%" }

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
