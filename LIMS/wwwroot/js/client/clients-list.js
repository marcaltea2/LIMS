$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    $('#clients-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: ''
        },
        columns: [
            { data: 'clientId', visible: false, searchable: false },
            { data: 'clientName', width: "40%" },
            { data: "contactPerson", width: "25%" },
            { data: 'clientType', width: "15%" },
            { data: 'phoneNo', width: "20%" }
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
