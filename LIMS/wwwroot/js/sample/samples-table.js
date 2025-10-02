$(document).ready(function () {
    let samplesTable = $('#samples-table').DataTable({
        ordering: false,
        columnDefs: [
            { className: 'text-center', targets: '_all' },
            { visible: false, targets: [0, 1] },
            {
                targets: 5, 
                type: 'date',
                render: function (data, type, row) {
                    if (type === 'display') {
                        return new Date(data).toLocaleDateString('en-US');
                    }
                    return data;
                }
            }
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
        let status = rowData[10];
        let userRole = $(".container-fluid").data("user-role");

        switch (userRole) {
            case Roles.Admin:
                if (labTestId != 0) {
                    if (status === "Approved" || status === "Archived") {
                        DetailsLabTest(labTestId, status === "Archived");
                    }
                }
                break;
            case Roles.Client:
                if (labTestId != 0 && status === "Approved") {
                    DetailsLabTest(labTestId);
                }
                break;
            case Roles.Tester:
                if (status === "Approved") {
                    DetailsLabTest(labTestId);
                }
                else {
                    CreateEditLabTest(sampleId, labTestId);
                }
                break;
            case Roles.Certifier:
                DetailsLabTest(labTestId);
                break;
            case Roles.Approver:
                DetailsLabTest(labTestId);
                break;
            default:
                break;
        }
    });

    function CreateEditLabTest(sampleId, labTestId) {
        const params = new URLSearchParams({ sampleId, labTestId });
        window.location.href = `${urls.labTestUpsertUrl}?${params}`;
    }

    function DetailsLabTest(labTestId, archived = false) {
        const params = new URLSearchParams({ labTestId });

        if (archived) {
            params.append("archived", "true");
        }

        window.location.href = `${urls.labTestDetailsUrl}?${params}`;
    }
});
