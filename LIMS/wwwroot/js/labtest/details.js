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
            case Roles.Client:
                window.location.href = `/LaboratoryTest/Print?labTestId=${labTestId}`;
                break;
        }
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
