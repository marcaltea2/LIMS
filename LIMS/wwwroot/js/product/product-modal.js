$(document).ready(function () {
    let productModal = new bootstrap.Modal(document.getElementById('productModal'));
    let productsTable = $('#products-table').DataTable();
    let isDeleting = false;

    function resetProductForm() {
        let form = $("#productForm");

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
    $("#addProductBtn").on("click", function () {
        resetProductForm();

        $("#productModalLabel").text("Add Product");
        $("#deleteProductBtn").hide();
        $("#ProductId").val(0);
        productModal.show();
    });

    // Open modal for Edit (click on table row)
    $("#products-table").on("click", "tr", function () {
        let data = productsTable.row(this).data(); // store product object in tr's data-product

        if (!data) return;

        resetProductForm();

        const url = `${productEditUrl}/${data.productId}`;

        $.ajax({
            url: url,
            type: "GET",
            success: function (product) {
                if (product) {

                    // Fill the form with the returned client
                    for (const key in product) {
                        const lowerKey = key.toLowerCase();
                        $(`[name]`).each(function () {
                            if ($(this).attr("name").toLowerCase() === lowerKey) {
                                $(this).val(product[key]);
                            }
                        });
                    }

                    $("#productModalLabel").text("Edit Product");
                    $("#deleteProductBtn").show();
                    productModal.show();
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
    $("#productForm").on("submit", function (e) {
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
            url: productSaveUrl,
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

                        let row = productsTable.row(function (idx, data, node) {
                            return data.productId === response.data.productId;
                        });

                        row.data({
                            productId: response.data.productId,
                            productCode: response.data.productCode ?? "",
                            productName: response.data.productName,
                            productType: response.data.productType
                        }).draw(false);

                        productModal.hide();
                        $("#productForm")[0].reset();
                    } else {
                        // Add new row
                        productsTable.row.add({
                            productId: response.data.productId,
                            productCode: response.data.productCode ?? "",
                            productName: response.data.productName,
                            productType: response.data.productType
                        }).draw(false);

                        resetProductForm();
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
    $("#deleteProductBtn").on("click", function () {
        if (isDeleting) return;
        let button = $(this);
        let originalText = button.html();
        let selectedProductId = $("#productForm input[name='ProductId']").val();

        if (!selectedProductId) {
            Swal.fire({
                title: "No product selected",
                text: "Please select a product to delete.",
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

                const url = `${productDeleteUrl}/${selectedProductId}`;

                $.ajax({
                    url: url,
                    type: "DELETE",
                    success: function (response) {
                        if (response.success) {
                            Swal.fire({
                                title: "Deleted!",
                                text: response.message || "Product has been deleted.",
                                icon: "success",
                                timer: 1500,
                                showConfirmButton: false
                            });

                            // Remove row from DataTable
                            let row = productsTable.row(function (idx, data, node) {
                                return data.productId == selectedProductId;
                            });

                            if (row) {
                                row.remove().draw(false);
                            }

                            productModal.hide();
                        } else {
                            Swal.fire({
                                title: "Error",
                                text: response.message || "Failed to delete product.",
                                icon: "error"
                            });
                        }
                    },
                    error: function () {
                        Swal.fire({
                            title: "Error",
                            text: "An error occurred while deleting the product.",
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

    $('#productModal').on('hide.bs.modal', function () {
        resetProductForm();

        $("#ProductId").val("");

        if (document.activeElement && $(document.activeElement).closest('#productModal').length) {
            document.activeElement.blur();
        }
    });
});
