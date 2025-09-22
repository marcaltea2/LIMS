$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    let equipmentscalibrationTable = $('#equipmentscalibration-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: ''
        },
        columns: [
            { data: 'equipmentId', visible: false, searchable: false },
            { data: "name", width: "30%" },
            { data: "model", width: "20%" },
            { data: "statusName", width: "20%" },
            {
                data: "latestCalibrationDate",
                width: "15%",
                render: function (data) {
                    if (!data) return ""; 
                    return new Date(data).toLocaleDateString("en-US", {
                        year: "numeric",
                        month: "short",
                        day: "2-digit"
                    });
                }
            },
            {
                data: "nextCalibrationDate",
                width: "15%",
                render: function (data) {
                    if (!data) return "";
                    return new Date(data).toLocaleDateString("en-US", {
                        year: "numeric",
                        month: "short",
                        day: "2-digit"
                    });
                }
            },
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

    $("#equipmentscalibration-table").on("click", "tr", function () {
        let data = equipmentscalibrationTable.row(this).data();

        if (!data) return;

        const params = new URLSearchParams({ equipmentId: data.equipmentId, equipmentName: data.name });
        window.location.href = `${urlCalibration}?${params.toString()}`;
    });
});
