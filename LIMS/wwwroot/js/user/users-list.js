$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    $('#users-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: ''
        },
        columns: [
            { data: 'id', visible: false, searchable: false },
            { data: 'username', width: "15%" },
            {
                data: "name",
                width: "25%",
                render: function (data, type, row) {
                    return `${row.lastName}, ${row.firstName} ${row.middleInitial}.`;
                }
            },
            { data: 'email', width: "15%" },
            { data: 'prcLicenseNo', width: "15%" },
            {
                data: 'client',
                width: "10%",
                render: function (data) {
                    return data && data.clientName ? data.clientName : '';
                }
            },
            {
                data: 'role',
                width: "10%",
                render: function (data) {
                    return data && data.roleName ? data.roleName : '';
                }
            },
            {
                data: 'labLocation',
                width: "10%",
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
