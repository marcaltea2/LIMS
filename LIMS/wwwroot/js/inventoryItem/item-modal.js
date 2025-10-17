$(document).ready(function () {
    let itemModal = new bootstrap.Modal(document.getElementById('itemModal'));
    let itemsTable = $('#items-table').DataTable();
    let isDeleting = false;

    function resetItemForm() {
        let form = $("#itemForm");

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
    $("#addItemBtn").on("click", function () {
        resetItemForm();

        $("#itemModalLabel").text("Add Item");
        $("#deleteItemBtn").hide();
        $("#ItemId").val(0);
        itemModal.show();
    });

    // Open modal for Edit (click on table row)
    $("#items-table").on("click", "tr", function () {
        let data = itemsTable.row(this).data(); // store item object in tr's data-item

        if (!data) return;

        resetItemForm();

        const url = `${itemEditUrl}/${data.itemId}`;

        $.ajax({
            url: url,
            type: "GET",
            success: function (item) {
                if (item) {

                    // Fill the form with the returned client
                    for (const key in item) {
                        const lowerKey = key.toLowerCase();
                        $(`[name]`).each(function () {
                            if ($(this).attr("name").toLowerCase() === lowerKey) {
                                $(this).val(item[key]);
                            }
                        });
                    }

                    $("#itemModalLabel").text("Edit Item");
                    $("#deleteItemBtn").show();
                    itemModal.show();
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
    $("#itemForm").on("submit", function (e) {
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
            url: itemSaveUrl,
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

                        let row = itemsTable.row(function (idx, data, node) {
                            return data.itemId === response.data.itemId;
                        });

                        row.data({
                            itemId: response.data.itemId,
                            name: response.data.name,
                            inventoryItemCategory: response.data.inventoryItemCategory,
                            criticalLevel: response.data.criticalLevel
                        }).draw(false);

                        itemModal.hide();
                        $("#itemForm")[0].reset();
                    } else {
                        // Add new row
                        itemsTable.row.add({
                            itemId: response.data.itemId,
                            name: response.data.name,
                            inventoryItemCategory: response.data.inventoryItemCategory,
                            criticalLevel: response.data.criticalLevel
                        }).draw(false);

                        resetItemForm();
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
    $("#deleteItemBtn").on("click", function () {
        if (isDeleting) return;
        let button = $(this);
        let originalText = button.html();
        let selectedItemId = $("#itemForm input[name='ItemId']").val();

        if (!selectedItemId) {
            Swal.fire({
                title: "No item selected",
                text: "Please select a item to delete.",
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

                const url = `${itemDeleteUrl}/${selectedItemId}`;

                $.ajax({
                    url: url,
                    type: "DELETE",
                    success: function (response) {
                        if (response.success) {
                            Swal.fire({
                                title: "Deleted!",
                                text: response.message || "Item has been deleted.",
                                icon: "success",
                                timer: 1500,
                                showConfirmButton: false
                            });

                            // Remove row from DataTable
                            let row = itemsTable.row(function (idx, data, node) {
                                return data.itemId == selectedItemId;
                            });

                            if (row) {
                                row.remove().draw(false);
                            }

                            itemModal.hide();
                        } else {
                            Swal.fire({
                                title: "Error",
                                text: response.message || "Failed to delete item.",
                                icon: "error"
                            });
                        }
                    },
                    error: function () {
                        Swal.fire({
                            title: "Error",
                            text: "An error occurred while deleting the item.",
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

    $('#itemModal').on('hide.bs.modal', function () {
        resetItemForm();

        $("#ItemId").val("");

        if (document.activeElement && $(document.activeElement).closest('#itemModal').length) {
            document.activeElement.blur();
        }
    });
});
