$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    $('#samples-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: ''
        },
        columns: [
            { data: 'productName', width: "35%" },
            { data: 'sampleSource', width: "15%" },
            {
                data: 'sampledDate',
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
            { data: 'labTestNumber', width: "15%" },
            { data: 'quantity', width: "5%" },
            { data: 'requestedBy', width: "10%" },
            { data: 'status', width: "10%" }
        ],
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
});
