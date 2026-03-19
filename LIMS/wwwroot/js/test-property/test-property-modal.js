$(document).ready(function () {
    let testPropertyModal = new bootstrap.Modal(document.getElementById('testPropertyModal'));
    let testPropertyTable = $('#test-properties-table').DataTable();
    let isDeleting = false;

    function resettestPropertyForm() {
        let form = $("#testPropertyForm");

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
    $("#addTestPropertyBtn").on("click", function () {
        resettestPropertyForm();

        $("#testPropertyModalLabel").text("Add Property");
        $("#deleteTestPropertyBtn").hide();
        $("#TestPropertyId").val(0);
        testPropertyModal.show();
    });

    // Open modal for Edit (click on table row)
    $("#test-properties-table").on("click", "tr", function () {
        let data = testPropertyTable.row(this).data(); // store testProperty object in tr's data-testProperty

        if (!data) return;

        resettestPropertyForm();

        const url = `${propertyEditUrl}/${data.testPropertyId}`;

        $.ajax({
            url: url,
            type: "GET",
            success: function (testProperty) {
                if (testProperty) {

                    // Fill the form with the returned client
                    for (const key in testProperty) {
                        const lowerKey = key.toLowerCase();
                        $(`[name]`).each(function () {
                            if ($(this).attr("name").toLowerCase() === lowerKey) {
                                $(this).val(testProperty[key]);
                            }
                        });
                    }

                    $("#testPropertyModalLabel").text("Edit Property");
                    $("#deleteTestPropertyBtn").show();
                    testPropertyModal.show();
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
    $("#testPropertyForm").on("submit", function (e) {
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
            url: propertySaveUrl,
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

                        let row = testPropertyTable.row(function (idx, data, node) {
                            return data.testPropertyId === response.data.testPropertyId;
                        });

                        row.data({
                            testPropertyId: response.data.testPropertyId,
                            testPropertyName: response.data.testPropertyName ?? "",
                            testPropertyMethod: response.data.testPropertyMethod,
                            testPropertyCategory: response.data.testPropertyCategory
                        }).draw(false);

                        testPropertyModal.hide();
                        $("#testPropertyForm")[0].reset();
                    } else {
                        // Add new row
                        testPropertyTable.row.add({
                            testPropertyId: response.data.testPropertyId,
                            testPropertyName: response.data.testPropertyName ?? "",
                            testPropertyMethod: response.data.testPropertyMethod,
                            testPropertyCategory: response.data.testPropertyCategory
                        }).draw(false);

                        resettestPropertyForm();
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
    $("#deleteTestPropertyBtn").on("click", function () {
        if (isDeleting) return;
        let button = $(this);
        let originalText = button.html();
        let selectedTestPropertyId = $("#testPropertyForm input[name='TestPropertyId']").val();

        if (!selectedTestPropertyId) {
            Swal.fire({
                title: "No property selected",
                text: "Please select a property to delete.",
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

                const url = `${propertyDeleteUrl}/${selectedTestPropertyId}`;

                $.ajax({
                    url: url,
                    type: "DELETE",
                    success: function (response) {
                        if (response.success) {
                            Swal.fire({
                                title: "Deleted!",
                                text: response.message || "Property has been deleted.",
                                icon: "success",
                                timer: 1500,
                                showConfirmButton: false
                            });

                            // Remove row from DataTable
                            let row = testPropertyTable.row(function (idx, data, node) {
                                return data.testPropertyId == selectedTestPropertyId;
                            });

                            if (row) {
                                row.remove().draw(false);
                            }

                            testPropertyModal.hide();
                        } else {
                            Swal.fire({
                                title: "Error",
                                text: response.message || "Failed to delete property.",
                                icon: "error"
                            });
                        }
                    },
                    error: function () {
                        Swal.fire({
                            title: "Error",
                            text: "An error occurred while deleting the property.",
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

    $('#testPropertyModal').on('hide.bs.modal', function () {
        resettestPropertyForm();

        $("#testPropertyId").val("");

        if (document.activeElement && $(document.activeElement).closest('#testPropertyModal').length) {
            document.activeElement.blur();
        }
    });
});
