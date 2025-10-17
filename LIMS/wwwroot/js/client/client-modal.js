$(document).ready(function () {
    let clientModal = new bootstrap.Modal(document.getElementById('clientModal'));
    let clientsTable = $('#clients-table').DataTable();
    let isDeleting = false;

    function resetClientForm() {
        let form = $("#clientForm");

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
    $("#addClientBtn").on("click", function () {
        resetClientForm();

        $("#clientModalLabel").text("Add Client");
        $("#deleteClientBtn").hide();
        $("#ClientId").val(0);
        clientModal.show();
    });

    // Open modal for Edit (click on table row)
    $("#clients-table").on("click", "tr", function () {
        
        let data = clientsTable.row(this).data(); // store client object in tr's data-client

        if (!data) return;

        resetClientForm();

        const url = `${clientEditUrl}/${data.clientId}`;

        $.ajax({
            url: url,
            type: "GET",
            success: function (client) {
                if (client) {

                    // Fill the form with the returned client
                    for (const key in client) {
                        const lowerKey = key.toLowerCase();
                        $(`[name]`).each(function () {
                            if ($(this).attr("name").toLowerCase() === lowerKey) {
                                $(this).val(client[key]);
                            }
                        });
                    }

                    $("#clientModalLabel").text("Edit Client");
                    $("#deleteClientBtn").show();
                    clientModal.show();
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
    $("#clientForm").on("submit", function (e) {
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

        // Mark as submitting and disable button
        form.data('submitting', true);
        let originalButtonText = submitButton.html();
        submitButton.prop('disabled', true);
        submitButton.html('<span class="spinner-border spinner-border-sm me-2"></span>Saving...');

        let formData = $(this).serialize();

        $.ajax({
            url: clientSaveUrl,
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

                        let row = clientsTable.row(function (idx, data, node) {
                            return data.clientId === response.data.clientId;
                        });
                                                
                        row.data({
                            clientId: response.data.clientId,
                            clientName: response.data.clientName,
                            contactPerson: response.data.contactPerson,
                            clientType: response.data.clientType,
                            phoneNo: response.data.phoneNo
                        }).draw(false);

                        clientModal.hide();
                        $("#clientForm")[0].reset();
                    } else {
                        // Add new row
                        clientsTable.row.add({
                            clientId: response.data.clientId,
                            clientName: response.data.clientName,
                            contactPerson: response.data.contactPerson,
                            clientType: response.data.clientType,
                            phoneNo: response.data.phoneNo
                        }).draw(false);

                        resetClientForm();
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
    $("#deleteClientBtn").on("click", function () {
        if (isDeleting) return;
        let button = $(this);
        let originalText = button.html();
        let selectedClientId = $("#clientForm input[name='ClientId']").val();

        if (!selectedClientId) {
            Swal.fire({
                title: "No client selected",
                text: "Please select a client to delete.",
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

                const url = `${clientDeleteUrl}/${selectedClientId}`;

                $.ajax({
                    url: url,
                    type: "DELETE",
                    success: function (response) {
                        if (response.success) {
                            Swal.fire({
                                title: "Deleted!",
                                text: response.message || "Client has been deleted.",
                                icon: "success",
                                timer: 1500,
                                showConfirmButton: false
                            });

                            // Remove row from DataTable
                            let row = clientsTable.row(function (idx, data, node) {
                                return data.clientId == selectedClientId;
                            });

                            if (row) {
                                row.remove().draw(false);
                            }

                            clientModal.hide();
                        } else {
                            Swal.fire({
                                title: "Error",
                                text: response.message || "Failed to delete client.",
                                icon: "error"
                            });
                        }
                    },
                    error: function () {
                        Swal.fire({
                            title: "Error",
                            text: "An error occurred while deleting the client.",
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

    $('#clientModal').on('hide.bs.modal', function () {
        resetClientForm();
        $("#ClientId").val(""); 

        if (document.activeElement && $(document.activeElement).closest('#clientModal').length) {
            document.activeElement.blur();
        }
    });
});
