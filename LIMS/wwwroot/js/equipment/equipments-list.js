$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    $('#equipments-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: ''
        },
        columns: [
            { data: 'equipmentId', visible: false, searchable: false },
            { data: "name", width: "50%" },
            { data: "model", width: "20%" },
            {
                data: 'equipmentStatus',
                width: "15%",
                render: function (data) {
                    return data && data.statusName ? data.statusName : '';
                }
            },
            {
                data: 'labLocation',
                width: "15%",
                render: function (data) {
                    return data && data.name ? data.name : '';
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
