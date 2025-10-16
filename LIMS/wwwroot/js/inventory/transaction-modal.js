$(document).ready(function () {
    let transactionModal = new bootstrap.Modal(document.getElementById('transactionModal'));
    let transactionsTable = $('#transactions-table').DataTable();
    let isDeleting = false;

    function resetTransactionForm() {
        let form = $("#transactionForm");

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
    $("#addTransactionBtn").on("click", function () {
        resetTransactionForm();

        $("#transactionModalLabel").text("Add Transaction");
        $("#deleteTransactionBtn").hide();
        $("#TransactionId").val(0);
        transactionModal.show();
    });

    // Open modal for Edit (click on table row)
    $("#transactions-table").on("click", "tr", function () {
        let data = transactionsTable.row(this).data(); // store transaction object in tr's data-transaction

        if (!data) return;

        resetTransactionForm();

        $.ajax({
            url: `/InventoryTransaction/Edit/${data.transactionId}`,
            type: "GET",
            success: function (transaction) {
                if (transaction) {

                    // Fill the form with the returned transaction
                    for (const key in transaction) {
                        const lowerKey = key.toLowerCase();

                        const element = $(`[name]`).filter(function () {
                            return $(this).attr('name').toLowerCase() === lowerKey;
                        }).first();

                        if (element.length) {
                            let value = transaction[key];

                            // Special handling for date inputs (yyyy-MM-dd format required)
                            if (element.attr("type") === "date" && value) {
                                value = value.split("T")[0];
                            }

                            if (element.attr("name").toLowerCase() === "transactiontype") {
                                console.log("TransactionType from server:", transaction.transactionType);
                                element.val(transaction[key].toString()).trigger("change");
                            }

                            // Special handling for selects (TransactionType, LabLocationId, etc.)
                            if (element.is("select")) {
                                element.val(value).trigger("change");
                            } else {
                                element.val(value);
                            }

                            
                        }
                    }
                    $("#transactionModalLabel").text("Edit Transaction");
                    $("#deleteTransactionBtn").show();
                    transactionModal.show();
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
    $("#transactionForm").on("submit", function (e) {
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
        let originalButtonText = submitButton.html();

        // Mark as submitting and disable button
        form.data('submitting', true);
        submitButton.prop('disabled', true);
        submitButton.html('<span class="spinner-border spinner-border-sm me-2"></span>Saving...');

        const sendEmail = (item, qty) => {
            submitButton.html('<span class="spinner-border spinner-border-sm me-2"></span> Sending Email...');

            return $.ajax({
                    url: `/InventoryTransaction/SendEmailCritical`,
                    type: 'POST',
                    contentType: 'application/json',
                    data: JSON.stringify({ item, qty }),
                    success: function (response) {
                        if (response.success) {
                            Swal.fire({
                                title: "Critical Level Alert Sent",
                                text: response.message,
                                icon: "success",
                                confirmButtonText: "OK"
                            });
                        } else {
                            Swal.fire({
                                title: "Error",
                                text: response.message,
                                icon: "error"
                            });
                        }
                    },
                    error: function (response) {
                        Swal.fire({
                            title: "Error",
                            text: "An unexpected error occurred while sending the email.",
                            icon: "error"
                        });
                    },
                    complete: function () {
                        submitButton.prop("disabled", false).html(originalButtonText);
                    }
                });
        };

        $.ajax({
            url: "/InventoryTransaction/Save",
            type: "POST",
            data: formData,
            success: function (response) {
                if (response.success) {
                    if (response.isCritical) {
                        sendEmail(response.data.inventoryItem, response.latestQuantity)
                            .then(() => {
                                Swal.fire({
                                    title: "Critical Inventory Level Reached",
                                    text: "An email notification has been sent.",
                                    icon: "warning",
                                    confirmButtonText: "OK"
                                });
                            })
                            .always(() => {
                                // Reset after sending email
                                submitButton.prop('disabled', false);
                                submitButton.html(originalButtonText);
                            });
                    } else {
                        Swal.fire({
                            title: "Success!",
                            text: response.message,
                            icon: "success",
                            confirmButtonText: "OK"
                        });
                        submitButton.prop('disabled', false);
                        submitButton.html(originalButtonText);
                    }

                    // If editing an existing row
                    if (response.isEdit) {

                        let row = transactionsTable.row(function (idx, data, node) {
                            return data.transactionId === response.data.transactionId;
                        });

                        row.data({
                            transactionId: response.data.transactionId,
                            transactionDate: response.data.transactionDate,
                            inventoryItem: response.data.inventoryItem,
                            labLocation: response.data.labLocation,
                            transactionType: response.data.transactionType,
                            quantity: response.data.quantity
                        }).draw(false);

                        transactionModal.hide();
                        $("#transactionForm")[0].reset();
                    } else {
                        // Add new row
                        transactionsTable.row.add({
                            transactionId: response.data.transactionId,
                            transactionDate: response.data.transactionDate,
                            inventoryItem: response.data.inventoryItem,
                            labLocation: response.data.labLocation,
                            transactionType: response.data.transactionType,
                            quantity: response.data.quantity
                        }).draw(false);

                        resetTransactionForm();
                    }
                    
                } else {
                    Swal.fire({
                        title: "Error",
                        text: response.message,
                        icon: "error"
                    });
                    submitButton.prop('disabled', false);
                    submitButton.html(originalButtonText);
                }
            },
            error: function (xhr, status, error) {
                Swal.fire({
                    title: "Request Failed",
                    text: `Status: ${xhr.status} - ${xhr.statusText}`,
                    icon: "error"
                });
            },
            complete: function (response) {
                form.data('submitting', false);
            }
        });
    });

    // Delete
    $("#deleteTransactionBtn").on("click", function () {
        if (isDeleting) return;
        let button = $(this);
        let originalText = button.html();
        let selectedTransactionId = $("#transactionForm input[name='TransactionId']").val();

        if (!selectedTransactionId) {
            Swal.fire({
                title: "No transaction selected",
                text: "Please select a transaction to delete.",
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

                $.ajax({
                    url: `/InventoryTransaction/Delete/${selectedTransactionId}`,
                    type: "DELETE",
                    success: function (response) {
                        if (response.success) {
                            Swal.fire({
                                title: "Deleted!",
                                text: response.message || "Transaction has been deleted.",
                                icon: "success",
                                timer: 1500,
                                showConfirmButton: false
                            });

                            // Remove row from DataTable
                            let row = transactionsTable.row(function (idx, data, node) {
                                return data.transactionId == selectedTransactionId;
                            });

                            if (row) {
                                row.remove().draw(false);
                            }

                            transactionModal.hide();
                        } else {
                            Swal.fire({
                                title: "Error",
                                text: response.message || "Failed to delete transaction.",
                                icon: "error"
                            });
                        }
                    },
                    error: function () {
                        Swal.fire({
                            title: "Error",
                            text: "An error occurred while deleting the transaction.",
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

    $('#transactionModal').on('hide.bs.modal', function () {
        resetTransactionForm();

        $("#TransactionId").val("");

        if (document.activeElement && $(document.activeElement).closest('#transactionModal').length) {
            document.activeElement.blur();
        }
    });
});
