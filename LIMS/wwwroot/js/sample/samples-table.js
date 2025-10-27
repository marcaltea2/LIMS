$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    let samplesTable =  $('#samples-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: ''
        },
        columns: [
            { data: 'sampleId', visible: false, searchable: false },
            { data: 'labTestId', visible: false, searchable: false },
            {
                data: null,
                render: function (data, type, row) {
                    // Show COC No. only if no LTR No.
                    return row.labTestNumber ? '' : row.cocNumber;
                }
            },
            {
                data: null,
                render: function (data, type, row) {
                    // Show LTR No. only if it exists
                    return row.labTestNumber ? row.labTestNumber : '';
                }
            },
            { data: 'clientName' },
            { data: "productName" },
            { data: 'sampleSource' },
            { data: 'sampledDate' },
            { data: 'quantity' },
            { data: 'testedBy' },
            { data: 'requestedBy' },
            { data: 'status' }
        ],
        columnDefs: [
            { className: 'text-center', targets: '_all' },
            {
                targets: 6,
                type: 'date',
                render: function (data, type, row) {
                    if (type === 'display') {
                        return new Date(data).toLocaleDateString('en-US');
                    }
                    return data;
                }
            }
        ],
        ordering: false,
        responsive: false,
        pageLength: 10,
        language: {
            emptyTable: "No data available in table"
        }
    });

    $("#samples-table").on("click", "tr", function () {
        let rowData = samplesTable.row(this).data();

        if (!rowData) return; // Clicked on an empty row)

        let sampleId = rowData.sampleId;
        let labTestId = rowData.labTestId;
        let status = rowData.status;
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
