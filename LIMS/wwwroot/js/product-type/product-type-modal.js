$(document).ready(function () {
    let productTypeModal = new bootstrap.Modal(document.getElementById('productTypeModal'));
    let productTypeTable = $('#product-types-table').DataTable();
    let isDeleting = false;

    function resetproductTypeForm() {
        let form = $("#productTypeForm");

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
    $("#addProductTypeBtn").on("click", function () {
        resetproductTypeForm();

        $("#productTypeModalLabel").text("Add Product Type");
        $("#deleteProductTypeBtn").hide();
        $("#productTypeId").val(0);
        productTypeModal.show();
    });

    // Open modal for Edit (click on table row)
    $("#product-types-table").on("click", "tr", function () {
        
        let data = productTypeTable.row(this).data(); // store productType object in tr's data-productType

        if (!data) return;

        resetproductTypeForm();

        const url = `${productTypeEditUrl}/${data.productTypeId}`;

        $.ajax({
            url: url,
            type: "GET",
            success: function (productType) {
                if (productType) {

                    // Fill the form with the returned productType
                    for (const key in productType) {
                        const lowerKey = key.toLowerCase();
                        $(`[name]`).each(function () {
                            if ($(this).attr("name").toLowerCase() === lowerKey) {
                                $(this).val(productType[key]);
                            }
                        });
                    }

                    $("#productTypeModalLabel").text("Edit Product Type");
                    $("#deleteproductTypeBtn").show();
                    productTypeModal.show();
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
    $("#productTypeForm").on("submit", function (e) {
        e.preventDefault();

        let form = $(this);
        let submitButton = form.find('[type="submit"]');

        // Check if already submitting
        if (form.data('submitting')) {
            return;
        }

        // productType-side validation check
        if (!form.valid()) {
            return;
        }

        // Mark as submitting and disable button
        form.data('submitting', true);
        let originalButtonText = submitButton.html();
        submitButton.prop('disabled', true);
        submitButton.html('<span class="spinner-border spinner-border-sm me-2"></span>Saving...');

        let formData = $(this).serialize();

        $.ajax({
            url: productTypeSaveUrl,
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

                        let row = productTypeTable.row(function (idx, data, node) {
                            return data.productTypeId === response.data.productTypeId;
                        });
                                                
                        row.data({
                            productTypeId: response.data.productTypeId,
                            productTypeName: response.data.productTypeCode,
                            productTypeCode: response.data.productTypeName
                        }).draw(false);

                        productTypeModal.hide();
                        $("#productTypeForm")[0].reset();
                    } else {
                        // Add new row
                        productTypeTable.row.add({
                            productTypeId: response.data.productTypeId,
                            productTypeName: response.data.productTypeCode,
                            productTypeCode: response.data.productTypeName
                        }).draw(false);

                        resetproductTypeForm();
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
    $("#deleteProductTypeBtn").on("click", function () {
        if (isDeleting) return;
        let button = $(this);
        let originalText = button.html();
        let selectedproductTypeId = $("#productTypeForm input[name='ProductTypeId']").val();

        if (!selectedproductTypeId) {
            Swal.fire({
                title: "No productType selected",
                text: "Please select a productType to delete.",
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

                const url = `${productTypeDeleteUrl}/${selectedproductTypeId}`;

                $.ajax({
                    url: url,
                    type: "DELETE",
                    success: function (response) {
                        if (response.success) {
                            Swal.fire({
                                title: "Deleted!",
                                text: response.message || "productType has been deleted.",
                                icon: "success",
                                timer: 1500,
                                showConfirmButton: false
                            });

                            // Remove row from DataTable
                            let row = productTypeTable.row(function (idx, data, node) {
                                return data.productTypeId == selectedproductTypeId;
                            });

                            if (row) {
                                row.remove().draw(false);
                            }

                            productTypeModal.hide();
                        } else {
                            Swal.fire({
                                title: "Error",
                                text: response.message || "Failed to delete productType.",
                                icon: "error"
                            });
                        }
                    },
                    error: function () {
                        Swal.fire({
                            title: "Error",
                            text: "An error occurred while deleting the productType.",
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

    $('#productTypeModal').on('hide.bs.modal', function () {
        resetproductTypeForm();
        $("#productTypeId").val(""); 

        if (document.activeElement && $(document.activeElement).closest('#productTypeModal').length) {
            document.activeElement.blur();
        }
    });
});
