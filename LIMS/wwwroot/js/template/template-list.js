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

    $("#templates-table").on("click", "tr", function () {
        let templatedTable = $('#templates-table').DataTable();
        let data = templatedTable.row(this).data();

        if (!data) return;

        window.location.href = `${templateBaseUrl}Upsert?productTypeId=${data.productTypeId}`;
    });
});
