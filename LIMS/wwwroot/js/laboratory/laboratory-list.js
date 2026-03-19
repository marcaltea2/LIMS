$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    $('#laboratories-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: ''
        },
        columns: [
            { data: 'labLocationId', visible: false, searchable: false },
            { data: 'name', width: "40%" },
            { data: 'site', width: "25%" },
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
