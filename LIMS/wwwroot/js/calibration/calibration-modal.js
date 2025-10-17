$(document).ready(function () {
    let calibrationModal = new bootstrap.Modal(document.getElementById('calibrationModal'));
    let calibrationsTable = $('#calibrations-table').DataTable();
    let isDeleting = false;

    function resetCalibrationForm() {
        let form = $("#calibrationForm");

        // Reset form fields
        form[0].reset();

        // Remove validation messages and styles
        form.find(".text-danger").text(""); // clear span error messages
        form.find(".input-validation-error").removeClass("input-validation-error");
        form.find(".is-invalid").removeClass("is-invalid");

        // Reset validator state (jQuery Validate)
        if (form.data("validator")) {
            form.validate().resetForm(); // removes error messages
            form.find(".error").removeClass("error"); // remove error classes
        }

        // Reset unobtrusive validation state
        $.validator.unobtrusive.parse(form);
    }

    // Open modal for Add
    $("#addCalibrationBtn").on("click", function () {
        resetCalibrationForm();

        $("#calibrationModalLabel").text("Add Calibration");
        $("#deleteCalibrationBtn").hide();
        $("#CalibrationId").val(0);
        calibrationModal.show();
    });

    // Open modal for Edit (click on table row)
    $("#calibrations-table").on("click", "tr", function () {
        let data = calibrationsTable.row(this).data();

        if (!data) return;

        resetCalibrationForm();

        const url = `${calibrationEditUrl}/${data.calibrationId}`;

        $.ajax({
            url: url,
            type: "GET",
            success: function (calibration) {
                if (calibration) {

                    // Fill the form with the returned calibration
                    for (const key in calibration) {
                        const lowerKey = key.toLowerCase();

                        const element = $(`[name]`).filter(function () {
                            return $(this).attr('name').toLowerCase() === lowerKey;
                        }).first();

                        if (element.length) {
                            let value = calibration[key];

                            // Special handling for date inputs (yyyy-MM-dd format required)
                            if (element.attr("type") === "date" && value) {
                                value = value.split("T")[0];
                            }
                           
                            element.val(value);                           
                        }
                    }
                    $("#calibrationModalLabel").text("Edit Calibration");
                    $("#deleteCalibrationBtn").show();
                    calibrationModal.show();
                } else {
                    Swal.fire({
                        title: "Error",
                        text: response.message,
                        icon: "error"
                    });
                }
            }
        });
    });

    // Save (Add/Edit)
    $("#calibrationForm").on("submit", function (e) {
        e.preventDefault();

        let form = $(this);
        let submitButton = form.find('[type="submit"]');

        // Check if already submitting
        if (form.data('submitting')) {
            return;
        }

        // Client-side validation check
        if (!form.valid()) {
            return;
        }

        let formData = form.serialize();

        // Mark as submitting and disable button
        form.data('submitting', true);
        let originalButtonText = submitButton.html();
        submitButton.prop('disabled', true);
        submitButton.html('<span class="spinner-border spinner-border-sm me-2"></span>Saving...');

        $.ajax({
            url: calibrationSaveUrl,
            type: "POST",
            data: formData,
            success: function (response) {

                if (response.success) {
                    Swal.fire({
                        title: "Success!",
                        text: response.message,
                        icon: "success",
                        timer: 1500,
                        showConfirmButton: false
                    });

                    // If editing an existing row
                    if (response.isEdit) {

                        let row = calibrationsTable.row(function (idx, data, node) {
                            return data.calibrationId === response.data.calibrationId;
                        });

                        row.data({
                            calibrationId: response.data.calibrationId,
                            equipment: response.data.equipment,
                            calibrationDate: response.data.calibrationDate,
                            nextCalibrationDate: response.data.nextCalibrationDate,
                            calibratedBy: response.data.calibratedBy,
                            remarks: response.data.remarks
                        }).draw(false);

                        calibrationModal.hide();
                        $("#calibrationForm")[0].reset();
                    } else {
                        // Add new row
                        calibrationsTable.row.add({
                            calibrationId: response.data.calibrationId,
                            equipment: response.data.equipment,
                            calibrationDate: response.data.calibrationDate,
                            nextCalibrationDate: response.data.nextCalibrationDate,
                            calibratedBy: response.data.calibratedBy,
                            remarks: response.data.remarks
                        }).draw(false);

                        resetCalibrationForm();
                    }
                } else {
                    Swal.fire({
                        title: "Error",
                        text: response.message,
                        icon: "error"
                    });
                }
            },
            error: function (xhr, status, error) {
                Swal.fire({
                    title: "Request Failed",
                    text: `Status: ${xhr.status} - ${xhr.statusText}`,
                    icon: "error"
                });
            },
            complete: function () {
                // Always reset state regardless of success/error
                form.data('submitting', false);
                submitButton.prop('disabled', false);
                submitButton.html(originalButtonText);
            }
        });
    });

    // Delete
    $("#deleteCalibrationBtn").on("click", function () {
        if (isDeleting) return;
        let button = $(this);
        let originalText = button.html();
        let selectedCalibrationId = $("#calibrationForm input[name='CalibrationId']").val();

        if (!selectedCalibrationId) {
            Swal.fire({
                title: "No calibration selected",
                text: "Please select a calibration to delete.",
                icon: "warning"
            });
            return;
        }

        Swal.fire({
            title: "Are you sure?",
            text: "This action cannot be undone.",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#d33",
            cancelButtonColor: "#6c757d",
            confirmButtonText: "Yes, delete it!",
            cancelButtonText: "Cancel"
        }).then((result) => {
            if (result.isConfirmed) {
                isDeleting = true;
                button.prop('disabled', true);
                button.html('<span class="spinner-border spinner-border-sm me-2"></span>Deleting...');

                const url = `${calibrationDeleteUrl}/${selectedCalibrationId}`;

                $.ajax({
                    url: url,
                    type: "DELETE",
                    success: function (response) {
                        if (response.success) {
                            Swal.fire({
                                title: "Deleted!",
                                text: response.message || "Calibration has been deleted.",
                                icon: "success",
                                timer: 1500,
                                showConfirmButton: false
                            });

                            // Remove row from DataTable
                            let row = calibrationsTable.row(function (idx, data, node) {
                                return data.calibrationId == selectedCalibrationId;
                            });

                            if (row) {
                                row.remove().draw(false);
                            }

                            calibrationModal.hide();
                        } else {
                            Swal.fire({
                                title: "Error",
                                text: response.message || "Failed to delete calibration.",
                                icon: "error"
                            });
                        }
                    },
                    error: function () {
                        Swal.fire({
                            title: "Error",
                            text: "An error occurred while deleting the calibration.",
                            icon: "error"
                        });
                    },
                    complete: function () {
                        isDeleting = false;
                        button.prop('disabled', false);
                        button.html(originalText);
                    }
                });
            }
        });
    });

    $('#calibrationModal').on('hide.bs.modal', function () {
        resetCalibrationForm();

        $("#CalibrationId").val("");

        if (document.activeElement && $(document.activeElement).closest('#calibrationModal').length) {
            document.activeElement.blur();
        }
    });
});
