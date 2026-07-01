let approversImagePromise = null;
let approversImagesLoaded = false;
let returnModal;
let assignOICModal;

$(document).ready(function () {
    var labTestId = $('#content').data('labtestid');
    var archived = $('#content').data('archived');
    returnModal = new bootstrap.Modal(document.getElementById('labTestReturnRemarksModal'));
    assignOICModal = new bootstrap.Modal(document.getElementById('assignOICModal'));
    let cachedLabTestData = null;

    $.ajax({
        url: labTestGetLabTestUrl,
        type: 'GET',
        data: {
            labTestId: labTestId,
            archived: archived
        },
        success: function (data) {
            $('#loading').hide();
            $('#content').show();
            renderLabTestDetails(data);
            cachedLabTestData = data.laboratoryTest;

            if (data.userRole === Roles.Tester) {
                $('#remarks').prop('readonly', false);
            }

            if (data.userRole === Roles.Certifier) {
                populateOICList(data.oicApprovers, data.laboratoryTest.oicApprovedById);
            }

            approversImagePromise = loadUserImagesInBackground(data.laboratoryTest);
            approversImagePromise
                .then(() => {
                    approversImagesLoaded = true;
                    console.log("User images loaded.");
                })
                .catch(() => {
                    console.log("Failed loading images.");
                });

        },
        error: function (xhr, status, error) {
            $('#loading').hide();
            if (xhr.status === 404) {
                Swal.fire({
                    icon: 'error',
                    title: 'Not Found',
                    text: 'Laboratory test not found.'
                }).then(() => {
                    var returnUrl = $('#returnUrl').val() || dashboardUrl;
                    window.location.href = returnUrl;
                });
            } else {
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: 'Error loading data. Please try again.'
                }).then(() => {
                    var returnUrl = $('#returnUrl').val() || dashboardUrl;
                    window.location.href = returnUrl;
                });
            }
        }
    });

    function loadUserImagesInBackground(labTest) {

        // Get images
        return $.ajax({
            url: labTestGetUserImagesUrl, 
            type: 'GET',
            contentType: 'application/json',
            data: {
                labTestId: labTestId,
                archived: archived
            },
            traditional: true, // Ensure proper array serialization
            success: function (images) {

                if (labTest.certifiedById && images.approversImages.certifiedById)
                {
                    labTest.certifiedBy.prcSealImage = images.approversImages.certifiedBy.prcSealImage;
                    labTest.certifiedBy.prcSealDataUrl = images.approversImages.certifiedBy.prcSealImage;

                    labTest.certifiedBy.eSignature = images.approversImages.certifiedBy.eSignature;
                    labTest.certifiedBy.eSignatureDataUrl = images.approversImages.certifiedBy.eSignatureDataUrl;
                }

                if (labTest.approvedById && images.approversImages.approvedById) {
                    labTest.approvedBy.prcSealImage = images.approversImages.approvedBy.prcSealImage;
                    labTest.approvedBy.prcSealDataUrl = images.approversImages.approvedBy.prcSealImage;

                    labTest.approvedBy.eSignature = images.approversImages.approvedBy.eSignature;
                    labTest.approvedBy.eSignatureDataUrl = images.approversImages.approvedBy.eSignatureDataUrl;
                }

                if (labTest.oicApprovedById && images.approversImages.oicApprovedById) {
                    labTest.oicApprovedBy.prcSealImage = images.approversImages.oicApprovedBy.prcSealImage;
                    labTest.oicApprovedBy.prcSealDataUrl = images.approversImages.oicApprovedBy.prcSealImage;

                    labTest.oicApprovedBy.eSignature = images.approversImages.oicApprovedBy.eSignature;
                    labTest.oicApprovedBy.eSignatureDataUrl = images.approversImages.oicApprovedBy.eSignatureDataUrl;
                }

                if (labTest.testedById && images.approversImages.testedBy) {
                    labTest.testedBy.prcSealImage = images.approversImages.testedBy.prcSealImage;
                    labTest.testedBy.prcSealDataUrl = images.approversImages.testedBy.prcSealImage;

                    labTest.testedBy.eSignature = images.approversImages.testedBy.eSignature;
                    labTest.testedBy.eSignatureDataUrl = images.approversImages.testedBy.eSignatureDataUrl;
                }

                // update cache AFTER merge
                cachedLabTestData = labTest;
            },
            error: function (xhr, status, error) {
                console.error('Failed to load user images:', error);
            }
        });
    }

    $("#detailsBtn").on("click", function () {
        var $btn = $(this);
        var role = $(this).data("role");
        var labTestId = $(this).data("labtestid");
        var buttonText = $btn.text().trim(); 

        switch (role) {
            case Roles.Admin:
                updateLabTest(buttonText === "Unarchive" ? "Unarchive" : "Archive", labTestId, $btn);
                break;
            case Roles.Certifier:
                updateLabTest("Certify", labTestId, $btn);
                break;
            case Roles.Approver:
                updateLabTest("Approve", labTestId, $btn);
                break;
            case Roles.OIC:
                updateLabTest("Approve", labTestId, $btn);
                break;
        }
    });

    $("#printBtn").on("click", function () {
        const button = $(this);
        //const labTestId = button.data('labtestid');

        if (!cachedLabTestData) {
            Swal.fire({
                icon: 'warning',
                title: 'Missing Data',
                text: 'Lab Test ID is missing.'
            });
            return;
        }

        printLabTestReport(cachedLabTestData, button);
    });

    //Return laboratory test with remarks
    $("#returnBtn").on("click", function () {
        returnModal.show();
    });

    $("#updateBtn").on("click", function () {
        const $btn = $(this);
        var remarks = $("#remarks").val();
        updateLabTest("UpdateRemarks", labTestId, $btn, remarks)
    });

    $("#returnLabTestForm").on("submit", function (e) {
        e.preventDefault();

        var remarks = $("#returnRemarks").val().trim();
        const $btn = $("#btnReturnRemarks");

        // Validate Remarks
        if (!remarks) {
            $('#returnRemarks').addClass('is-invalid');
            $('#returnRemarks').next('.text-danger').text('Remarks is required.');
            return;
        } else {
            $('#returnRemarks').removeClass('is-invalid');
            $('#returnRemarks').next('.text-danger').text('');
        }

        updateLabTest("Return", labTestId, $btn, remarks)
    });

    // OIC assignment
    $("#assignOicBtn").on("click", function () {
        assignOICModal.show();
    });

    $('#userList').on('change', "input[name='selectedOIC']", function () {
        $('.user-item')
            .removeClass('bg-light border border-primary')
            .addClass('border-0'); // restore no-border

        $(this).closest('.user-item')
            .removeClass('border-0') // remove border-0
            .addClass('bg-light border border-primary');

        $('#oicUserId').val($(this).val());
    });

    $('#oicSearch').on('input', function () {
        var query = $(this).val().toLowerCase();
        $('.user-item').each(function () {
            var name = $(this).attr('data-name').toLowerCase();
            var role = $(this).attr('data-role').toLowerCase();
            if (name.includes(query) || role.includes(query)) {
                $(this).removeClass('d-none');
            } else {
                $(this).addClass('d-none');
            }
        });
    });

    $('#assignOICForm').on('submit', function (e) {
        e.preventDefault();

        const $btn = $("#btnAssignOIC");
        var oic = $('#oicUserId').val();
        var remarks = $("#oicReason").val().trim();

        if (!oic) {
            Swal.fire({
                title: "Error!",
                text: "Select OIC Approver.",
                icon: "error",
                confirmButtonText: "OK"
            });
        }

        updateLabTest("AssignOIC", labTestId, $btn, remarks, oic)
    });
});

function renderLabTestDetails(vm) {
    var labTest = vm.laboratoryTest;
    var userRole = vm.userRole;
    var isRequester = vm.isRequester;
    const dateReceived = new Date(labTest.dateReceived);
    const dateTested = new Date(labTest.dateTested);
    const dateSample = new Date(labTest.sample.sampledDate);

    // Populate basic fields
    $('#labTestId').val(labTest.labTestId);
    $('#sampleId').val(labTest.sampleId);
    $('#ltrNumber').val(labTest.ltrNumber || '');
    $('#cocNumber').val(labTest.sample.chainOfCustody.cocNumber || '');
    $('#bargeNumber').val(labTest.bargeNumber || '');
    $('#remarks').val(labTest.remarks || '');

    // Format and populate dates
    $('#dateReceived').val(getCurrentDateTimeLocal(dateReceived));
    $('#dateTested').val(getCurrentDateTimeLocal(dateTested));

    $('#isRushTAT').val(labTest.sample.chainOfCustody?.isRegularTAT ? 'Regular TAT' : 'Rush TAT');

    if (labTest.isOICApproved === false && labTest.isApproved === false && userRole === Roles.OIC) {

        const user = labTest.sample.latestOICHistory.user || {};
        const role = labTest.sample.latestOICHistory.role.roleName
        const history = labTest.sample.latestOICHistory || {};

        const fullName = user.fullName || "Unknown";
        const initials = user.initials || "";
        const avatarColor = user.avatarColor 
        const remarks = history.remarks || "No Remarks";

        let timestamp = "";
        if (history.timeStamp) {
            const date = new Date(history.timeStamp);
            timestamp = date.toLocaleString('en-US', {
                month: 'short',
                day: '2-digit',
                hour: '2-digit',
                minute: '2-digit',
                hour12: true
            });
        }

        const html = `
        <label class="form-label font-weight-normal small-label">Reason for assigning OIC</label>
        <div class="alert alert-success p-3 rounded" style="background-color: #e9f1dc; border: none; border-left: 3px solid #437426;">
            
            <div class="d-flex justify-content-between align-items-start mb-2">
                
                <div class="d-flex align-items-center gap-2">
                    <div class="avatar avatar-sm text-white" style="background-color:${avatarColor};">
                        ${initials}
                    </div>

                    <div>
                        <label class="mr-2 text-black text-sm">${fullName}</label>
                        <small class="text-muted">${role}</small>
                    </div>
                </div>

                <small class="text-muted">${timestamp}</small>
            </div>

            <div>
                <small class="mb-0 text-sm">${remarks}</small>
            </div>

        </div>
    `;

        $("#oicReasonRemarks").html(html);
    }

    // Populate sample information
    if (labTest.sample) {
        $('#sampleSource').val(labTest.sample.sampleSource || '');
        $('#sampledDate').val(getCurrentDateTimeLocal(dateSample));
        $('#quantity').val(labTest.sample.quantity || '');
        $('#uomQuantity').val(labTest.sample.uom.unitOfMeasureName ?? '');
        $('#equipment').val(labTest.equipment?.name ?? '');
        $('#serviceHours').val(labTest?.quantity ?? '');
        $('#uomServiceHours').val(labTest?.uom?.unitOfMeasureName ?? '');
        $('#requiredTest').val(labTest?.sample?.testPropertyCategory.testPropertyCategoryName ?? '');

        // Product
        if (labTest.sample.product) {
            $('#productName').val(labTest.sample.product.productName || '');
        }

        // Client
        if (labTest.sample.chainOfCustody && labTest.sample.chainOfCustody.client) {
            $('#clientName').val(labTest.sample.chainOfCustody.client.clientName || '');
            $('#clientAddress').val(labTest.sample.chainOfCustody.client.clientAddress || '');
        }
    }


    // Populate test results table
    var testResultsHtml = '';
    if (labTest.testResults && labTest.testResults.length > 0) {
        labTest.testResults.forEach(function (item) {
            testResultsHtml += `
                <tr>
                    <td hidden>${item.rowNumber}</td>
                    <td>${item.testProperty.testPropertyName || ''}</td>
                    <td class="text-center">${item.testProperty.testPropertyMethod.testPropertyMethodName || ''}</td>
                    <td class="text-center">${item.rawData || ''}</td>
                    <td class="text-center">${item.testSpecification || ''}</td>
                    <td class="text-center">${item.result || ''}</td>
                </tr>
            `;
        });
    } else {
        testResultsHtml = '<tr><td colspan="5" class="text-center">No test results available</td></tr>';
    }
    $('#testResultsBody').html(testResultsHtml);

    // Populate personnel information
    var personnelHtml = '';

    // Tested By
    if (labTest.testedBy) {
        $('#testedByName').val(labTest.testedBy.fullName || '');
        $('#testedByDate').val(formatDate(labTest.dateTested));
        $('#testedByPRC').val(labTest.testedBy.prcLicenseNo || '');
    } else {
        $('#testedByName, #testedByDate, #testedByPRC').val('');
    }

    // Certified By
    if (labTest.isCertified && labTest.certifiedBy) {
        $('#certifiedByName').val(labTest.certifiedBy.fullName || '');
        $('#certifiedByDate').val(formatDate(labTest.dateCertified));
        $('#certifiedByPRC').val(labTest.certifiedBy.prcLicenseNo || '');
        $('#certifiedBySection').show();
        $('#assignOicBtn').show();
    } else {
        $('#certifiedBySection').hide();
    }

    // Approved By
    if (labTest.isApproved && labTest.approvedBy) {
        $('#approvedByName').val(labTest.approvedBy.fullName || '');
        $('#approvedByDate').val(formatDate(labTest.dateApproved));
        $('#approvedByPRC').val(labTest.approvedBy.prcLicenseNo || '');
        $('#approvedBySection').show();

    } else {
        $('#approvedBySection').hide();
        $('#sampleTab').show();
    }

    // OIC Approved By
    if (labTest.isOICApproved && labTest.oicApprovedBy) {
        $('#oicApprovedByName').val(labTest.oicApprovedBy.fullName || '');
        $('#oicApprovedByDate').val(formatDate(labTest.dateOICApproved));
        $('#oicApprovedByPRC').val(labTest.oicApprovedBy.prcLicenseNo || '');
        $('#oicApprovedBySection').show();
    } else {
        $('#oicApprovedBySection').hide();
    }

    $('#personnelInfo').html(personnelHtml).show();

    // Show archived alert if archived
    if (labTest.isArchived) {
        $('#archivedAlert').show();
    }

    // Handle button visibility and configuration
    var isClient = userRole === 'Client';

    // Details button (Certify/Approve/Archive)
    if (!labTest.isArchived) {
        var canShowButton =
            (userRole === 'Certifier' && !labTest.isCertified) ||
            (userRole === 'Approver' && !labTest.isApproved) ||
            (userRole === 'OIC' && !labTest.isOicApproved) ||
            (userRole === 'Admin');

        if (canShowButton) {
            var buttonText = '';
            switch (userRole) {
                case 'Admin':
                    buttonText = 'Archive';
                    break;
                case 'Certifier':
                    buttonText = 'Certify';
                    break;
                case 'Approver':
                    buttonText = 'Approve';
                    break;
                case 'OIC':
                    buttonText = 'Approve';
                    break;
            }

            $('#detailsBtn')
                .text(buttonText)
                .data('role', userRole)
                .data('labtestid', labTest.labTestId)
                .show();

            $('#assignOicBtn').hide();
            $('#returnBtn').show();
        }
    }
    // Handle button visibility and configuration
    var isClient = userRole === 'Client';

    // Details button (Certify/Approve/Archive)
    if (!labTest.isArchived) {
        var canShowButton =
            (userRole === 'Certifier' && !labTest.isCertified) ||
            (userRole === 'Approver' && !labTest.isApproved) ||
            (userRole === 'OIC' && !labTest.isOicApproved) ||
            (userRole === 'Admin');

        if (canShowButton) {
            var buttonText = '';
            switch (userRole) {
                case 'Admin':
                    buttonText = 'Archive';
                    break;
                case 'Certifier':
                    buttonText = 'Certify';
                    break;
                case 'Approver':
                    buttonText = 'Approve';
                    break;
                case 'OIC':
                    buttonText = 'Approve';
                    break;
            }

            $('#detailsBtn')
                .text(buttonText)
                .data('role', userRole)
                .data('labtestid', labTest.labTestId)
                .show();

            $('#assignOicBtn').hide();
            $('#returnBtn').show();
        }
    } else if (userRole === 'Admin') {
        // Archived + Admin: show Unarchive instead of Archive
        $('#detailsBtn')
            .text('Unarchive')
            .data('role', userRole)
            .data('labtestid', labTest.labTestId)
            .show();

        $('#assignOicBtn').hide();
        $('#returnBtn').hide();
    }

    // Print button
    if (labTest.isApproved && !labTest.isArchived && (!isClient || isRequester)) {
        $('#printBtn').data('labtestid', labTest.labTestId).show();
        $('#assignOicBtn').hide();
        $('#returnBtn').hide();

        if (userRole == "Tester") {
            $('#updateBtn').show();
        }

        if (userRole == "OIC") {
            $('#detailsBtn').hide();
        }
    }
}
function formatDate(dateString) {
    if (!dateString) return '';
    var date = new Date(dateString);
    var day = String(date.getDate()).padStart(2, '0');
    var month = String(date.getMonth() + 1).padStart(2, '0');
    var year = date.getFullYear();
    return `${day}/${month}/${year}`;
}
// Helper function to format datetime
function formatDateTime(dateString) {
    if (!dateString) return '';
    var date = new Date(dateString);
    var day = String(date.getDate()).padStart(2, '0');
    var month = String(date.getMonth() + 1).padStart(2, '0');
    var year = date.getFullYear();
    var hours = date.getHours();
    var minutes = String(date.getMinutes()).padStart(2, '0');
    var ampm = hours >= 12 ? 'PM' : 'AM';
    hours = hours % 12;
    hours = hours ? hours : 12;
    hours = String(hours).padStart(2, '0');
    return `${month}/${day}/${year} ${hours}:${minutes} ${ampm}`;
}
function updateLabTest(action, labTestId, $btn, remarks = null, oicApproverId =null) {
    var originalText = $btn.html();
    var returnUrl = $("#returnUrl").val() || dashboardUrl;

    // Show spinner + disable button
    $btn.prop("disabled", true).html(`
        <span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>
        Processing...
    `);

    const sendEmail = (action, data) => {
        $btn.html('<span class="spinner-border spinner-border-sm me-2"></span> Sending Email...');

        const url = `${labTestBaseUrl}SendEmail${action}`;
        $.ajax({
            url: url,
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(data),
            success: function (response) {
                if (response.success) {
                    returnModal.hide();
                    Swal.fire({
                        title: "Success!",
                        text: response.message,
                        icon: "success",
                        confirmButtonText: "OK"
                    }).then(() => {
                        window.location.href = returnUrl;
                    });
                } else {
                    Swal.fire({
                        title: "Error",
                        text: response.message,
                        icon: "error"
                    });
                }
            },
            error: function (response) {
                Swal.fire({
                    title: "Error",
                    text: "An unexpected error occurred while sending the email.",
                    icon: "error"
                });
            },
            complete: function () {
                $btn.prop("disabled", false).html(originalText);
            }
        });
    };

    const url = `${labTestBaseUrl}${action}`;
    $.ajax({
        url: url,
        type: "POST",
        data: { labTestId: labTestId, oicApproverId: oicApproverId, remarks: remarks },
        success: function (response) {
            if (response.success) {
                if (action === "Certify" || action === "Approve" || action === "Return" || action === "AssignOIC") {
                    sendEmail(action, response.data);
                }
                else {
                    Swal.fire({
                        title: "Success!",
                        text: response.message || "Operation completed successfully.",
                        icon: "success",
                        confirmButtonText: "OK"
                    }).then(() => {
                        window.location.href = returnUrl;
                    });

                    $btn.prop("disabled", false).html(originalText);
                }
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
}

async function printLabTestReport(labTestData, button) {

    const newTab = window.open(pdfViewerUrl, '_blank');

    button.prop('disabled', true);
    button.find('.btn-text').text('Printing...');
    button.find('.spinner-border').removeClass('d-none');

    // If still loading, wait for it
    if (approversImagePromise && !approversImagesLoaded) {
        try {
            await approversImagePromise;

        } catch {
            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: 'User images failed to load.'
            });
            return;
        }
    }

    $.ajax({
        url: labTestPrintUrl,
        method: 'POST',
        data: JSON.stringify(labTestData),
        contentType: 'application/json; charset=utf-8',
        xhrFields: {
            responseType: 'blob'
        },
        success: function (data) {
            const blob = new Blob([data], { type: 'application/pdf' });
            const url = window.URL.createObjectURL(blob);

            /*window.open(url, '_blank');*/
            /*newTab.location.href = url;*/
            /*newTab.location.href = `${baseUrl}pages/pdf-viewer.html?pdf=${encodeURIComponent(url)}`;*/
            newTab.location.href = `${pdfViewerUrl}?pdf=${encodeURIComponent(url)}`;
        },
        error: function (xhr) {
            Swal.fire({
                icon: 'error',
                title: 'Printing Failed',
                text: xhr.responseText || 'An unexpected error occurred while generating the report.'
            });
        },
        complete: function () {
            button.prop('disabled', false);
            button.find('.btn-text').text('Print');
            button.find('.spinner-border').addClass('d-none');
        }
    });
}
function populateOICList(oicList, selectedOicApproverId = null) {
    const container = $("#userList");
    container.empty();

    oicList.forEach(user => {
        const isSelected = user.id === selectedOicApproverId;

        const isChecked = isSelected ? 'checked' : '';
        const selectedClass = isSelected
            ? 'bg-light border border-primary'
            : 'border-0';

        const item = `
        <label class="d-flex align-items-center p-2 mb-0 user-item w-100 ${selectedClass}"
               data-name="${user.fullName}"
               data-role="${user.role?.roleName ?? ''}">
               
            <input type="radio" name="selectedOIC" value="${user.id}" class="mr-2 d-none" ${isChecked} />
            
            <span class="avatar avatar-sm text-white mr-2 p-2"
                  style="background-color: ${user.avatarColor};">
                ${user.initials}
            </span>
            
            <div>
                <div class="font-weight-bold small lh-sm">
                    ${user.fullName}
                </div>
                <div class="text-muted text-xs lh-sm">
                    ${user.role?.roleName ?? ''}
                </div>
            </div>
        </label>
    `;
        container.append(item);
    });

    // Also set hidden input on load
    if (selectedOicApproverId) {
        $('#oicUserId').val(selectedOicApproverId);
    }
}