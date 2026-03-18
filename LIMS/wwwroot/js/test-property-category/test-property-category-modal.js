$(document).ready(function () {
    let testPropertyCategoryModal = new bootstrap.Modal(document.getElementById('testPropertyCategoryModal'));
    let testPropertyCategoryTable = $('#test-property-categories-table').DataTable();
    let isDeleting = false;

    function resettestPropertyCategoryForm() {
        let form = $("#testPropertyCategoryForm");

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
    $("#addTestPropertyCategoryBtn").on("click", function () {
        resettestPropertyCategoryForm();

        $("#testPropertyCategoryModalLabel").text("Add Category");
        $("#deleteTestPropertyCategoryBtn").hide();
        $("#TestPropertyCategoryId").val(0);
        testPropertyCategoryModal.show();
    });

    // Open modal for Edit (click on table row)
    $("#test-property-categories-table").on("click", "tr", function () {
        let data = testPropertyCategoryTable.row(this).data(); // store testPropertyCategory object in tr's data-testPropertyCategory

        if (!data) return;

        resettestPropertyCategoryForm();

        const url = `${categoryEditUrl}/${data.testPropertyCategoryId}`;

        $.ajax({
            url: url,
            type: "GET",
            success: function (testPropertyCategory) {
                if (testPropertyCategory) {

                    // Fill the form with the returned client
                    for (const key in testPropertyCategory) {
                        const lowerKey = key.toLowerCase();
                        $(`[name]`).each(function () {
                            if ($(this).attr("name").toLowerCase() === lowerKey) {
                                $(this).val(testPropertyCategory[key]);
                            }
                        });
                    }

                    $("#testPropertyCategoryModalLabel").text("Edit Category");
                    $("#deleteTestPropertyCategoryBtn").show();
                    testPropertyCategoryModal.show();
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
    $("#testPropertyCategoryForm").on("submit", function (e) {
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
            url: categorySaveUrl,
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

                        let row = testPropertyCategoryTable.row(function (idx, data, node) {
                            return data.testPropertyCategoryId === response.data.testPropertyCategoryId;
                        });

                        row.data({
                            testPropertyCategoryId: response.data.testPropertyCategoryId,
                            testPropertyCategoryName: response.data.testPropertyCategoryName,
                            productType: response.data.productType
                        }).draw(false);

                        testPropertyCategoryModal.hide();
                        $("#testPropertyCategoryForm")[0].reset();
                    } else {
                        // Add new row
                        testPropertyCategoryTable.row.add({
                            testPropertyCategoryId: response.data.testPropertyCategoryId,
                            testPropertyCategoryName: response.data.testPropertyCategoryName,
                            productType: response.data.productType,
                        }).draw(false);

                        resettestPropertyCategoryForm();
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
    $("#deleteTestPropertyCategoryBtn").on("click", function () {
        if (isDeleting) return;
        let button = $(this);
        let originalText = button.html();
        let selectedTestPropertyCategoryId = $("#testPropertyCategoryForm input[name='TestPropertyCategoryId']").val();

        if (!selectedTestPropertyCategoryId) {
            Swal.fire({
                title: "No Category selected",
                text: "Please select a Category to delete.",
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

                const url = `${categoryDeleteUrl}/${selectedTestPropertyCategoryId}`;

                $.ajax({
                    url: url,
                    type: "DELETE",
                    success: function (response) {
                        if (response.success) {
                            Swal.fire({
                                title: "Deleted!",
                                text: response.message || "Category has been deleted.",
                                icon: "success",
                                timer: 1500,
                                showConfirmButton: false
                            });

                            // Remove row from DataTable
                            let row = testPropertyCategoryTable.row(function (idx, data, node) {
                                return data.testPropertyCategoryId == selectedTestPropertyCategoryId;
                            });

                            if (row) {
                                row.remove().draw(false);
                            }

                            testPropertyCategoryModal.hide();
                        } else {
                            Swal.fire({
                                title: "Error",
                                text: response.message || "Failed to delete Category.",
                                icon: "error"
                            });
                        }
                    },
                    error: function () {
                        Swal.fire({
                            title: "Error",
                            text: "An error occurred while deleting the Category.",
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

    $('#testPropertyCategoryModal').on('hide.bs.modal', function () {
        resettestPropertyCategoryForm();

        $("#testPropertyCategoryId").val("");

        if (document.activeElement && $(document.activeElement).closest('#testPropertyCategoryModal').length) {
            document.activeElement.blur();
        }
    });
});
