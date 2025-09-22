$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    $('#calibrations-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: function (json) {
                return json;
            }
        },
        columns: [
            { data: 'calibrationId', visible: false, searchable: false },
            {
                data: 'equipment',
                width: "20%",
                render: function (data) {
                    return data && data.name ? data.name : '';
                }
            },
            {
                data: "calibrationDate",
                width: "15%",
                render: function (data) {
                    if (!data) return '';
                    let date = new Date(data);
                    return date.toLocaleDateString('en-US', {
                        year: 'numeric',
                        month: 'short',
                        day: 'numeric'
                    });
                }
            },
            {
                data: "nextCalibrationDate",
                width: "15%",
                render: function (data) {
                    if (!data) return '';
                    let date = new Date(data);
                    return date.toLocaleDateString('en-US', {
                        year: 'numeric',
                        month: 'short',
                        day: 'numeric'
                    });
                }
            },
            { data: 'calibratedBy', width: "20%" },
            { data: 'remarks', width: "30%" },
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
