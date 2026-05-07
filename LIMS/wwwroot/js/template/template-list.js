$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    $('#templates-table').DataTable({
        ajax: { 
            url: listUrl,
            type: 'GET',
            dataSrc: ''
        },
        columns: [
            { data: 'productTypeId', visible: false, searchable: false },
            { data: 'productTypeName', width: "40%" },
            { data: 'createdDate', width: "30%" },
            { data: 'modifiedDate', width: "%30"}
        ],
        columnDefs: [
            { className: 'text-center', targets: '_all' },
            {
                targets: 2,
                type: 'date',
                render: function (data, type, row) {
                    if (type === 'display' && data) {
                        // Append 'Z' to treat as UTC, so browser converts to local time
                        const utcString = data.endsWith('Z') ? data : data + 'Z';
                        return new Date(utcString).toLocaleString('en-US', {
                            month: 'numeric',
                            day: 'numeric',
                            year: 'numeric',
                            hour: 'numeric',
                            minute: '2-digit',
                            hour12: true
                        });
                    }
                    return data;
                }
            },
            {
                targets: 3,
                type: 'date',
                render: function (data, type, row) {
                    if (type === 'display' && data) {
                        // Append 'Z' to treat as UTC, so browser converts to local time
                        const utcString = data.endsWith('Z') ? data : data + 'Z';
                        return new Date(utcString).toLocaleString('en-US', {
                            month: 'numeric',
                            day: 'numeric',
                            year: 'numeric',
                            hour: 'numeric',
                            minute: '2-digit',
                            hour12: true
                        });
                    }
                    return data;
                }
            },
        ],
        responsive: false,
        pageLength: 10,
        language: {
            emptyTable: "No data available in table"
        }
    });

    $("#templates-table").on("click", "tr", function () {
        let templatedTable = $('#templates-table').DataTable();
        let data = templatedTable.row(this).data();

        if (!data) return;

        window.location.href = `${templateBaseUrl}Upsert?productTypeId=${data.productTypeId}`;
    });
});
