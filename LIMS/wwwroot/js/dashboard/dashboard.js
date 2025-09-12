$(document).ready(function () {
    let samplesTable = $('#samples-table').DataTable({
        ordering : false,
        columnDefs: [
            { className: 'text-center', targets: '_all' },
            { visible: false, targets: [0, 1] }
        ],
        responsive: false,
        pageLength: 10,
        language: {
            emptyTable: "No data available in table"
        }
    });

    $("#samples-table").on("click", "tr", function () {
        let rowData = samplesTable.row(this).data();

        if (!rowData) return; // Clicked on an empty row)

        let sampleId = rowData[0];
        let labTestId = rowData[1];
        let status = rowData[9];
        let userRole = $(".container-fluid").data("user-role");
        console.log(rowData);
        switch (userRole)
        {
            case "Admin":
                break;
            case "Client":
                if (labTestId != 0 && status==="Approved") {
                    DetailsLabTest(labTestId);
                }
                break;
            case "Tester":
                CreateEditLabTest(sampleId, labTestId);
                break;
            case "Certifier":
                DetailsLabTest(labTestId);
                break;
            case "Approver":
                DetailsLabTest(labTestId);
                break;
            default:
                break;
        }
    });

    function CreateEditLabTest(sampleId, labTestId)
    {
        const params = new URLSearchParams({ sampleId, labTestId });
        window.location.href = `${urls.labTestUpsertUrl}?${params}`;
    }

    function DetailsLabTest(labTestId)
    {
        const params = new URLSearchParams({ labTestId });
        window.location.href = `${urls.labTestDetailsUrl}?${params}`;
    }
});
