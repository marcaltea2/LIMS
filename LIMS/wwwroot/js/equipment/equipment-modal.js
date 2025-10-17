$(document).ready(function () {
    let equipmentModal = new bootstrap.Modal(document.getElementById('equipmentModal'));
    let equipmentsTable = $('#equipments-table').DataTable();
    let isDeleting = false;

    function resetEquipmentForm() {
        let form = $("#equipmentForm");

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
    $("#addEquipmentBtn").on("click", function () {
        resetEquipmentForm();

        $("#equipmentModalLabel").text("Add Equipment");
        $("#deleteEquipmentBtn").hide();
        $("#EquipmentId").val(0);
        equipmentModal.show();
    });

    // Open modal for Edit (click on table row)
    $("#equipments-table").on("click", "tr", function () {
        let data = equipmentsTable.row(this).data(); // store equipment object in tr's data-equipment

        if (!data) return;
        
        resetEquipmentForm();

        const url = `${equipmentEditUrl}/${data.equipmentId}`;

        $.ajax({
            url: url,
            type: "GET",
            success: function (equipment) {
                if (equipment) {

                    // Fill the form with the returned client
                    for (const key in equipment) {
                        const lowerKey = key.toLowerCase();
                        $(`[name]`).each(function () {
                            if ($(this).attr("name").toLowerCase() === lowerKey) {
                                $(this).val(equipment[key]);
                            }
                        });
                    }

                    $("#equipmentModalLabel").text("Edit Equipment");
                    $("#deleteEquipmentBtn").show();
                    equipmentModal.show();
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
    $("#equipmentForm").on("submit", function (e) {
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
            url: equipmentSaveUrl,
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

                        let row = equipmentsTable.row(function (idx, data, node) {
                            return data.equipmentId === response.data.equipmentId;
                        });

                        row.data({
                            equipmentId: response.data.equipmentId,
                            name: response.data.name,
                            model: response.data.model,
                            equipmentStatus: response.data.equipmentStatus,
                            labLocation: response.data.labLocation
                        }).draw(false);

                        equipmentModal.hide();
                        $("#equipmentForm")[0].reset();
                    } else {
                        // Add new row
                        equipmentsTable.row.add({
                            equipmentId: response.data.equipmentId,
                            name: response.data.name,
                            model: response.data.model,
                            equipmentStatus: response.data.equipmentStatus,
                            labLocation: response.data.labLocation
                        }).draw(false);

                        resetEquipmentForm();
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
    $("#deleteEquipmentBtn").on("click", function () {
        if (isDeleting) return;
        let button = $(this);
        let originalText = button.html();
        let selectedEquipmentId = $("#equipmentForm input[name='EquipmentId']").val();

        if (!selectedEquipmentId) {
            Swal.fire({
                title: "No equipment selected",
                text: "Please select a equipment to delete.",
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

                const url = `${equipmentDeleteUrl}/${selectedEquipmentId}`;

                $.ajax({
                    url: url,
                    type: "DELETE",
                    success: function (response) {
                        if (response.success) {
                            Swal.fire({
                                title: "Deleted!",
                                text: response.message || "Equipment has been deleted.",
                                icon: "success",
                                timer: 1500,
                                showConfirmButton: false
                            });

                            // Remove row from DataTable
                            let row = equipmentsTable.row(function (idx, data, node) {
                                return data.equipmentId == selectedEquipmentId;
                            });

                            if (row) {
                                row.remove().draw(false);
                            }

                            equipmentModal.hide();
                        } else {
                            Swal.fire({
                                title: "Error",
                                text: response.message || "Failed to delete equipment.",
                                icon: "error"
                            });
                        }
                    },
                    error: function () {
                        Swal.fire({
                            title: "Error",
                            text: "An error occurred while deleting the equipment.",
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

    $('#equipmentModal').on('hide.bs.modal', function () {
        resetEquipmentForm();

        $("#EquipmentId").val("");

        if (document.activeElement && $(document.activeElement).closest('#equipmentModal').length) {
            document.activeElement.blur();
        }
    });
});
