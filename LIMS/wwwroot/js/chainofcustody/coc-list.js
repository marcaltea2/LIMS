$(document).ready(function () {
    const listUrl = $('#list-id-url').val();
   

    $('#coc-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: function (json) {
                return json;
            }
        },
        columns: [
            { data: 'cocId', visible: false, searchable: false },
            {
                data: 'cocNumber',
                width: "15%"
            },
            {
                data: 'createdDate',
                width: "10%",
                render: function (data) {
                    if (!data) return '';

                    let date = new Date(data);
                    let day = String(date.getDate()).padStart(2, '0');
                    let month = date.toLocaleString('en-US', { month: 'short' });
                    let year = String(date.getFullYear()).slice(-2);

                    return `${day}-${month}-${year}`;
                }
            },
            {
                data: 'clientName',
                width: "40%"
            },
            {
                data: "createdByName",
                width: "20%"
            }
        ],
        createdRow: function (row, data, dataIndex) {
            const today = new Date().toISOString().split('T')[0];
            const created = data.createdDate ? data.createdDate.split('T')[0] : null;
            const modified = data.modifiedDate ? data.modifiedDate.split('T')[0] : null;

            // Highlight if modified today
            if (modified === today) {
                $(row).css('background-color', '#ffeeba'); // light yellow
            }
            // Highlight if created today and not modified today
            else if (created === today) {
                $(row).css('background-color', '#d4edda'); // light green
            }
        },
        columnDefs: [
            { className: 'text-center', targets: '_all' }
        ],
        ordering: false,
        responsive: false,
        pageLength: 10,
        language: {
            emptyTable: "No data available in table"
        }
    });

    $("#coc-table").on("click", "tr", function () {
        let cocTable = $('#coc-table').DataTable();
        let data = cocTable.row(this).data();

        if (!data) return;

        window.location.href = `${cocBaseUrl}Upsert/${data.cocId}`;
    });
});

