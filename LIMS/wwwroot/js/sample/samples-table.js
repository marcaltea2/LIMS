$(document).ready(function () {
    const listUrl = $('#list-id-url').val();
    const selectedLabTestIds = new Set();
    let category = $('#category').val(); 
    let userRole = $(".container-fluid").data("user-role");
    let isArchivedView = category === "ArchivedReports";

    let samplesTable =  $('#samples-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: ''
        },
        columns: [
            {
                data: null,
                orderable: false,
                searchable: false,
                className: 'text-center',
                render: function () {
                    return '<input type="checkbox" class="row-check">';
                }
            },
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
            { data: 'dateApproved'},
            { data: 'status' }
        ],
        columnDefs: [
            { className: 'text-center', targets: '_all' },
            {
                targets: 3,
                render: function (data, type, row) {
                    if (!row.isRegularTAT) {
                        return '🔥 ' + data;
                    }
                    return data;
                }
            },  
            {
                targets: 8,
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
            },
            {
                targets: 12,
                type: 'date',
                render: function (data, type) {
                    if (type === 'display' && data) {
                        const utcDate = new Date(data + "Z");

                        return utcDate.toLocaleString('en-US', {
                            timeZone: 'Asia/Manila',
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
        samplesTable.column(4).visible(false); // hide LTR
        samplesTable.column(3).visible(true);  // show COC
        samplesTable.column(10).visible(false); // hide Tested By

    } else {
        samplesTable.column(3).visible(true); // hide COC
        samplesTable.column(4).visible(true);  // show LTR
        samplesTable.column(10).visible(true); // show Tested By
    }

    if (category === "ApprovedReports") {
        samplesTable.column(12).visible(true); // show Date Approved
    }
    else {
        samplesTable.column(12).visible(false); // hide Date Approved
    }

    if (userRole == Roles.Admin) {
        samplesTable.column(0).visible(true); // show checkbox for archiving
    }
    else {
        samplesTable.column(0).visible(false); // hide checkbox for archiving
    }

    $('#samples-table').wrap('<div style="overflow-x: auto; width: 100%; white-space: nowrap;"></div>');

    $('#selectedCount').val(selectedLabTestIds.Count);

    // Select / deselect individual row
    $('#samples-table').on('change', '.row-check', function () {
        let rowData = samplesTable.row($(this).closest('tr')).data();
        if (!rowData) return;

        let labTestId = rowData.labTestId;

        if ($(this).is(':checked')) {
            selectedLabTestIds.add(labTestId);
            $(this).closest('tr').addClass('selected');
        } else {
            selectedLabTestIds.delete(labTestId);
            $(this).closest('tr').removeClass('selected');
            $('#select-all').prop('checked', false);
        }

        updateSelectionUI(); 
    });

    // Select all / deselect all
    $('#select-all').on('change', function () {
        let checked = $(this).is(':checked');

        $('#samples-table .row-check').each(function () {
            $(this).prop('checked', checked);
            let rowData = samplesTable.row($(this).closest('tr')).data();
            if (!rowData) return;

            checked
                ? selectedLabTestIds.add(rowData.labTestId)
                : selectedLabTestIds.delete(rowData.labTestId);

            $(this).closest('tr').toggleClass('selected', checked);
        });

        updateSelectionUI(); 
    }); 

    $('#deselectAll').on('click', function () {
        selectedLabTestIds.clear();

        $('#samples-table .row-check').prop('checked', false);
        $('#select-all').prop('checked', false);
        $('#samples-table tr').removeClass('selected');

        updateSelectionUI();
    });

    $("#samples-table").on("click", "tr", function (e) {
        if ($(e.target).is('.row-check')) return; // prevent the row from firing when selecting checkbox

        let rowData = samplesTable.row(this).data();

        if (!rowData) return; // Clicked on an empty row)

        let sampleId = rowData.sampleId;
        let labTestId = rowData.labTestId;
        let status = rowData.status;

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
            case Roles.OIC:
                DetailsLabTest(labTestId);
                break;
            default:
                break;
        }
    });

    $("#multipleArchive").on("submit", function (e) {
        e.preventDefault();

        if (selectedLabTestIds.size === 0) return;

        var $btn = $("#archiveAll");
        var originalText = $btn.html();
        var actionUrl = isArchivedView ? urls.unarchiveMultipleUrl : urls.archiveMultipleUrl;
        var processingLabel = isArchivedView ? "Unarchiving..." : "Archiving...";
        var successLabel = isArchivedView ? "items unarchived." : "items archived.";

        $btn.prop("disabled", true).html(`
        <span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>
        ${processingLabel}`);

        $.ajax({
            url: actionUrl,
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify([...selectedLabTestIds]),
            success: function (response) {
                if (response.success) {
                    Swal.fire({
                        title: "Success!",
                        text: response.message || `Selected ${successLabel}`,
                        icon: "success",
                        confirmButtonText: "OK"
                    });

                    $btn.prop("disabled", false).html(originalText);
                    selectedLabTestIds.clear();
                    $('#select-all').prop('checked', false);
                    samplesTable.ajax.reload();
                    updateSelectionUI();

                } else {
                    Swal.fire({
                        title: "Error!",
                        text: "Something went wrong.",
                        icon: "error",
                        confirmButtonText: "OK"
                    });
                    $btn.prop("disabled", false).html(originalText);
                }
            },
            error: function () {
                Swal.fire({
                    title: "Server Error",
                    text: "Please try again later.",
                    icon: "error",
                    confirmButtonText: "OK"
                });
                $btn.prop("disabled", false).html(originalText);
            }
        });
    });

    function updateSelectionUI() {
        const count = selectedLabTestIds.size;

        $('#selectedCount').text(count + ' item' + (count !== 1 ? 's' : '') + ' selected');

        if (count > 0) {
            $('#selection-card').show();
        } else {
            $('#selection-card').hide();
        }
    }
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
