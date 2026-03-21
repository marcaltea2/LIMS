$(document).ready(function () {
    const listUrl = $('#list-id-url').val();
    let category = $('#category').val(); 

    let samplesTable =  $('#samples-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: ''
        },
        columns: [
            { data: 'sampleId', visible: false, searchable: false },
            { data: 'labTestId', visible: false, searchable: false },
            { data: 'cocNumber' },
            { data: 'labTestNumber' },
            { data: 'clientName' },
            { data: "productName" },
            { data: 'sampleSource' },
            { data: 'sampledDate' },
            { data: 'quantity' },
            { data: 'testedBy' },
            { data: 'requestedBy' },
            {
                data: 'dateApproved', width: "10%",
                render: function (data) {
                    if (!data) return '';

                    let date = new Date(data);
                    let day = String(date.getDate()).padStart(2, '0');
                    let month = date.toLocaleString('en-US', { month: 'short' });
                    let year = String(date.getFullYear()).slice(-2);

                    return `${day}-${month}-${year}`;
                }
            },
            { data: 'status' }
        ],
        columnDefs: [
            { className: 'text-center', targets: '_all' },
            {
                targets: 2,
                render: function (data, type, row) {
                    if (!row.isRegularTAT) {
                        return '🔥 ' + data;
                    }
                    return data;
                }
            },
            {
                targets: 7,
                type: 'date',
                render: function (data, type, row) {
                    if (type === 'display' && data) {
                        return new Date(data).toLocaleString('en-US', {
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
            }
        ],

        createdRow: function (row, data, dataIndex) {

            if (data.isReturned) {
                $(row).css('background-color', '#ffcccc');
            }
        },
        ordering: false,
        responsive: false,
        pageLength: 10,
        language: {
            emptyTable: "No data available in table"
        }
    });

    if (category === "SamplesForTesting") {
        samplesTable.column(3).visible(false); // hide LTR
        samplesTable.column(2).visible(true);  // show COC
        samplesTable.column(9).visible(false);

    } else {
        samplesTable.column(2).visible(true); // hide COC
        samplesTable.column(3).visible(true);  // show LTR
        samplesTable.column(9).visible(true);
    }

    if (category === "ApprovedReports") {
        samplesTable.column(11).visible(true);
    }
    else {
        samplesTable.column(11).visible(false);
    }
    $('#samples-table').wrap('<div style="overflow-x: auto; width: 100%; white-space: nowrap;"></div>');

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
