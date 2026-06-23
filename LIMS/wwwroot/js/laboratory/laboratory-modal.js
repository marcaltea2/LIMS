$(document).ready(function () {
    let labLocationModal = new bootstrap.Modal(document.getElementById('labLocationModal'));
    let labLocationTable = $('#laboratories-table').DataTable();
    let isDeleting = false;

    function resetlabLocationForm() {
        let form = $("#labLocationForm");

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

        $('#logoPreviewContainer').hide(); // hide logo
        $('#LogoPath').val('')
        // Reset unobtrusive validation state
        $.validator.unobtrusive.parse(form);
    }

    $('#btnDeleteLogo').click(function () {
        // Hide the preview
        $('#logoPreviewContainer').hide();
        $('#logoPreview').attr('src', '#');

        // Clear the file input
        $('input[name="Logo"]').val('');

        // Clear the hidden LogoPath so backend knows it was removed
        $('#LogoPath').val('');
    });

    // Open modal for Add
    $("#addLabLocationBtn").on("click", function () {
        resetlabLocationForm();

        $("#labLocationModalLabel").text("Add Laboratory");
        $("#deleteLabLocationBtn").hide();
        $("#LabLocationId").val(0);
        labLocationModal.show();
    });

    // Open modal for Edit (click on table row)
    $("#laboratories-table").on("click", "tr", function () {
        
        let data = labLocationTable.row(this).data(); // store labLocation object in tr's data-labLocation

        if (!data) return;

        resetlabLocationForm();

        const url = `${labLocationEditUrl}/${data.labLocationId}`;

        $.ajax({
            url: url,
            type: "GET",
            success: function (labLocation) {
                if (labLocation) {

                    // Fill the form with the returned labLocation
                    for (const key in labLocation) {
                        const lowerKey = key.toLowerCase();
                        $(`[name]`).each(function () {
                            if ($(this).attr("name").toLowerCase() === lowerKey) {
                                $(this).val(labLocation[key]);
                            }
                        });
                    }

                    $('#LogoPath').val(labLocation.logoPath);

                    if (labLocation.logoPath) {
                        const logoSrc = baseUrl + labLocation.logoPath.replace(/^\//, '');

                        $('#logoPreview').attr('src', logoSrc).show();
                        $('#logoPreviewContainer').show();
                    } else {
                        $('#logoPreview').hide();
                        $('#logoPreviewContainer').hide();
                    }

                    $("#labLocationModalLabel").text("Edit Laboratory");
                    $("#deleteLabLocationBtn").show();
                    labLocationModal.show();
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
    $("#labLocationForm").on("submit", function (e) {
        e.preventDefault();

        let form = $(this);
        let submitButton = form.find('[type="submit"]');

        // Check if already submitting
        if (form.data('submitting')) {
            return;
        }

        // labLocation-side validation check
        if (!form.valid()) {
            return;
        }

        // Mark as submitting and disable button
        form.data('submitting', true);
        let originalButtonText = submitButton.html();
        submitButton.prop('disabled', true);
        submitButton.html('<span class="spinner-border spinner-border-sm me-2"></span>Saving...');

        /*let formData = $(this).serialize();*/
        let formData = new FormData(this);

        $.ajax({
            url: labLocationSaveUrl,
            type: "POST",
            data: formData,
            processData: false,   // ← add this
            contentType: false,   // ← add this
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

                        let row = labLocationTable.row(function (idx, data, node) {
                            return data.labLocationId === response.data.labLocationId;
                        });
                                                
                        row.data({
                            labLocationId: response.data.labLocationId,
                            name: response.data.name,
                            code: response.data.code,
                            site: response.data.site,
                            phoneNo: response.data.phoneNo,
                            logoPath: response.data.logoPath
                        }).draw(false);

                        labLocationModal.hide();
                        $("#labLocationForm")[0].reset();
                    } else {
                        // Add new row
                        labLocationTable.row.add({
                            labLocationId: response.data.labLocationId,
                            name: response.data.name,
                            code: response.data.code,
                            site: response.data.site,
                            phoneNo: response.data.phoneNo,
                            logoPath: response.data.logoPath
                        }).draw(false);

                        resetlabLocationForm();
                    }
                } else {
                    Swal.fire({
                        title: "Error",
                        text: response.message,
                        icon: "error"
                    });
                }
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
    $("#deleteLabLocationBtn").on("click", function () {
        if (isDeleting) return;
        let button = $(this);
        let originalText = button.html();
        let selectedlabLocationId = $("#labLocationForm input[name='LabLocationId']").val();

        if (!selectedlabLocationId) {
            Swal.fire({
                title: "No labLocation selected",
                text: "Please select a labLocation to delete.",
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

                const url = `${labLocationDeleteUrl}/${selectedlabLocationId}`;

                $.ajax({
                    url: url,
                    type: "DELETE",
                    success: function (response) {
                        if (response.success) {
                            Swal.fire({
                                title: "Deleted!",
                                text: response.message || "labLocation has been deleted.",
                                icon: "success",
                                timer: 1500,
                                showConfirmButton: false
                            });

                            // Remove row from DataTable
                            let row = labLocationTable.row(function (idx, data, node) {
                                return data.labLocationId == selectedlabLocationId;
                            });

                            if (row) {
                                row.remove().draw(false);
                            }

                            labLocationModal.hide();
                        } else {
                            Swal.fire({
                                title: "Error",
                                text: response.message || "Failed to delete labLocation.",
                                icon: "error"
                            });
                        }
                    },
                    error: function () {
                        Swal.fire({
                            title: "Error",
                            text: "An error occurred while deleting the labLocation.",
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

    $('#labLocationModal').on('hide.bs.modal', function () {
        resetlabLocationForm();
        $("#labLocationId").val(""); 

        if (document.activeElement && $(document.activeElement).closest('#labLocationModal').length) {
            document.activeElement.blur();
        }
    });
});
