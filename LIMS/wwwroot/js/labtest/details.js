$(document).ready(function () {
    $("#detailsBtn").on("click", function () {
        var $btn = $(this);
        var role = $(this).data("role");
        var labTestId = $(this).data("labtestid");

        switch (role) {
            case Roles.Admin:
                updateLabTest("Archive", labTestId, $btn);
                break;
            case Roles.Certifier:
                updateLabTest("Certify", labTestId, $btn);
                break;
            case Roles.Approver:
                updateLabTest("Approve", labTestId, $btn);
                break;
            //case Roles.Client:
            //    window.location.href = `/LaboratoryTest/Print?labTestId=${labTestId}`;
            //    break;
        }
    });

    $("#printBtn").on("click", function () {
        const button = $(this);
        const labTestId = button.data('labtestid');

        if (!labTestId) {
            Swal.fire({
                icon: 'warning',
                title: 'Missing Data',
                text: 'Lab Test ID is missing.'
            });
            return;
        }

        printLabTestReport(labTestId, button);
    });
});

function updateLabTest(action, labTestId, $btn) {
    // Save original text
    var originalText = $btn.html();
    var returnUrl = $("#returnUrl").val() || "/Dashboard";

    console.log(returnUrl);
    // Show spinner + disable button
    $btn.prop("disabled", true).html(`
        <span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>
        Processing...
    `);

    $.ajax({
        url: `/LaboratoryTest/${action}`,
        type: "POST",
        data: { labTestId: labTestId },
        success: function (response) {
            if (response.success) {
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
                    title: "Error!",
                    text: "Something went wrong.",
                    icon: "error",
                    confirmButtonText: "OK"
                });
            }
        },
        error: function () {
            Swal.fire({
                title: "Server Error",
                text: "Please try again later.",
                icon: "error",
                confirmButtonText: "OK"
            });
        },
        complete: function () {
            $btn.prop("disabled", false).html(originalText);
        }
    });
}

function printLabTestReport(labTestId, button) {
    button.prop('disabled', true);
    button.find('.btn-text').text('Printing...');
    button.find('.spinner-border').removeClass('d-none');

    $.ajax({
        url: `/LaboratoryTest/Print?labTestId=${labTestId}`,
        method: 'GET',
        xhrFields: {
            responseType: 'blob'
        },
        success: function (data) {
            const blob = new Blob([data], { type: 'application/pdf' });
            const url = window.URL.createObjectURL(blob);

            window.open(url, '_blank');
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

