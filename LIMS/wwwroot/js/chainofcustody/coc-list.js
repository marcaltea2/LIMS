$(document).ready(function () {
    const listUrl = $('#list-id-url').val();
   

    $('#coc-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: function (json) {
                //console.log("🔍 Raw response:", json);
                //console.log("🔍 Response type:", typeof json);
                //console.log("🔍 Response length:", json ? json.length : 'null/undefined');
                return json;
            }
        },
        columns: [
            { data: 'cocId', visible: false, searchable: false },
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
                width: "55%"
            },
            {
                data: "createdByName",
                width: "20%"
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

    $("#coc-table").on("click", "tr", function () {
        let cocTable = $('#coc-table').DataTable();
        let data = cocTable.row(this).data();

        if (!data) return;

        window.location.href = `/COC/Upsert/${data.cocId}`;
    });
});

