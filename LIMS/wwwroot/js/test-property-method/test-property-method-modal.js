$(document).ready(function () {
    let testPropertyMethodModal = new bootstrap.Modal(document.getElementById('testPropertyMethodModal'));
    let testPropertyMethodTable = $('#test-property-method-table').DataTable();
    let isDeleting = false;

    function resettestPropertyMethodForm() {
        let form = $("#testPropertyMethodForm");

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
    $("#addTestPropertyMethodBtn").on("click", function () {
        resettestPropertyMethodForm();

        $("#testPropertyMethodModalLabel").text("Add Method");
        $("#deleteTestPropertyMethodBtn").hide();
        $("#TestPropertyMethodId").val(0);
        testPropertyMethodModal.show();
    });

    // Open modal for Edit (click on table row)
    $("#test-property-method-table").on("click", "tr", function () {
        let data = testPropertyMethodTable.row(this).data(); // store testPropertyMethod object in tr's data-testPropertyMethod

        if (!data) return;

        resettestPropertyMethodForm();

        const url = `${methodEditUrl}/${data.testPropertyMethodId}`;

        $.ajax({
            url: url,
            type: "GET",
            success: function (testPropertyMethod) {
                if (testPropertyMethod) {

                    // Fill the form with the returned client
                    for (const key in testPropertyMethod) {
                        const lowerKey = key.toLowerCase();
                        $(`[name]`).each(function () {
                            if ($(this).attr("name").toLowerCase() === lowerKey) {
                                $(this).val(testPropertyMethod[key]);
                            }
                        });
                    }

                    $("#testPropertyMethodModalLabel").text("Edit Method");
                    $("#deleteTestPropertyMethodBtn").show();
                    testPropertyMethodModal.show();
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
    $("#testPropertyMethodForm").on("submit", function (e) {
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
            url: methodSaveUrl,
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

                        let row = testPropertyMethodTable.row(function (idx, data, node) {
                            return data.testPropertyMethodId === response.data.testPropertyMethodId;
                        });

                        row.data({
                            testPropertyMethodId: response.data.testPropertyMethodId,
                            testPropertyMethodName: response.data.testPropertyMethodName ?? ""
                        }).draw(false);

                        testPropertyMethodModal.hide();
                        $("#testPropertyMethodForm")[0].reset();
                    } else {
                        // Add new row
                        testPropertyMethodTable.row.add({
                            testPropertyMethodId: response.data.testPropertyMethodId,
                            testPropertyMethodName: response.data.testPropertyMethodName ?? "",
                        }).draw(false);

                        resettestPropertyMethodForm();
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
    $("#deleteTestPropertyMethodBtn").on("click", function () {
        if (isDeleting) return;
        let button = $(this);
        let originalText = button.html();
        let selectedTestPropertyMethodId = $("#testPropertyMethodForm input[name='TestPropertyMethodId']").val();

        if (!selectedTestPropertyMethodId) {
            Swal.fire({
                title: "No method selected",
                text: "Please select a method to delete.",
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

                const url = `${methodDeleteUrl}/${selectedTestPropertyMethodId}`;

                $.ajax({
                    url: url,
                    type: "DELETE",
                    success: function (response) {
                        if (response.success) {
                            Swal.fire({
                                title: "Deleted!",
                                text: response.message || "Method has been deleted.",
                                icon: "success",
                                timer: 1500,
                                showConfirmButton: false
                            });

                            // Remove row from DataTable
                            let row = testPropertyMethodTable.row(function (idx, data, node) {
                                return data.testPropertyMethodId == selectedTestPropertyMethodId;
                            });

                            if (row) {
                                row.remove().draw(false);
                            }

                            testPropertyMethodModal.hide();
                        } else {
                            Swal.fire({
                                title: "Error",
                                text: response.message || "Failed to delete method.",
                                icon: "error"
                            });
                        }
                    },
                    error: function () {
                        Swal.fire({
                            title: "Error",
                            text: "An error occurred while deleting the method.",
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

    $('#testPropertyMethodModal').on('hide.bs.modal', function () {
        resettestPropertyMethodForm();

        $("#testPropertyMethodId").val("");

        if (document.activeElement && $(document.activeElement).closest('#testPropertyMethodModal').length) {
            document.activeElement.blur();
        }
    });
});
