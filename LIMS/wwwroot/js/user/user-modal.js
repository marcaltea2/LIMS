$(document).ready(function () {
    let userModal = new bootstrap.Modal(document.getElementById('userModal'));
    let usersTable = $('#users-table').DataTable();
    let isDeleting = false;

   function clearFormValidation(form) {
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

    function resetUserForm() {
        let form = $("#userForm");

        // Reset form fields
        form[0].reset();

        // Clear validation
        clearFormValidation(form);
    }

    // Open modal for Add
    $("#addUserBtn").on("click", function () {
        resetUserForm();

        $("#userModalLabel").text("Add User");
        $("#deleteUserBtn").hide();
        $("#id").val(0);

        $("#Password").rules("add", {
            required: true,
            messages: {
                required: "Password is required for external accounts."
            }
        });

        $("#ClientId").rules("add", {
            required: true,
            messages: {
                required: "Client Organization is required for external accounts."
            }
        });

        userModal.show();
    });

    // Open modal for Edit (click on table row)
    $("#users-table").on("click", "tr", function () {
        resetUserForm();
        let data = usersTable.row(this).data(); // store user object in tr's data-user

        if (!data) return;

        $("#Password").rules("remove", "required");
        $("#ClientId").rules("remove", "required");

        const url = `${userEditUrl}/${data.id}`;

        $.ajax({
            url: url,
            type: "GET",
            success: function (user) {
                if (user) {

                    // Fill the form with the returned user
                    for (const key in user) {
                        const lowerKey = key.toLowerCase();

                        const element = $(`[name]`).filter(function () {
                            return $(this).attr('name').toLowerCase() === lowerKey;
                        }).first();

                        if (element.length > 0) {
                            if (element.is(':checkbox') || element.is(':radio')) {
                                element.prop('checked', Boolean(user[key]));
                                element.trigger('change');
                            } else {
                                element.val(user[key]);
                            }
                        }
                    }

                    $("#userModalLabel").text("Edit User");
                    $("#deleteUserBtn").show();
                    userModal.show();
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
    $("#userForm").on("submit", function (e) {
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
            url: userSaveUrl,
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
                       
                        let row = usersTable.row(function (idx, data, node) {
                            return data.id === response.data.id;
                        });

                        row.data({
                            id: response.data.id,
                            username: response.data.username,
                            firstName: response.data.firstName,
                            lastName: response.data.lastName,
                            middleInitial: response.data.middleInitial,
                            email: response.data.email,
                            prcLicenseNo: response.data.prcLicenseNo,
                            client: response.data.client,
                            role: response.data.role,
                            labLocation: response.data.labLocation
                        }).draw(false);

                        userModal.hide();
                        $("#userForm")[0].reset();
                    } else {
                        // Add new row
                        usersTable.row.add({
                            id: response.data.id,
                            username: response.data.username,
                            firstName: response.data.firstName,
                            lastName: response.data.lastName,
                            middleInitial: response.data.middleInitial,
                            email: response.data.email,
                            prcLicenseNo: response.data.prcLicenseNo,
                            client: response.data.client,
                            role: response.data.role,
                            labLocation: response.data.labLocation
                        }).draw(false);

                        resetUserForm();
                        $("#IsInternal").trigger("change");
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
    $("#deleteUserBtn").on("click", function () {
        if (isDeleting) return; // Prevent multiple clicks
        let button = $(this);
        let originalText = button.html();
        let userId = $("#userForm input[name='id']").val();

        if (!userId) {
            Swal.fire({
                title: "No user selected",
                text: "Please select a user to delete.",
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

                const url = `${userDeleteUrl}/${userId}`;

                $.ajax({
                    url: url,
                    type: "DELETE",
                    success: function (response) {
                        if (response.success) {
                            Swal.fire({
                                title: "Deleted!",
                                text: response.message || "User has been deleted.",
                                icon: "success",
                                timer: 1500,
                                showConfirmButton: false
                            });

                            // Remove row from DataTable
                            let row = usersTable.row(function (idx, data, node) {
                                return data.id == userId;
                            });

                            if (row) {
                                row.remove().draw(false);
                            }

                            userModal.hide();
                        } else {
                            Swal.fire({
                                title: "Error",
                                text: response.message || "Failed to delete user.",
                                icon: "error"
                            });
                        }
                    },
                    error: function () {
                        Swal.fire({
                            title: "Error",
                            text: "An error occurred while deleting the user.",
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

    $('#userModal').on('hide.bs.modal', function () {
        if (document.activeElement && $(document.activeElement).closest('#userModal').length) {
            document.activeElement.blur();
        }

        $("#IsInternalLabel").text("External Account");
        $("#usernameSuffix").addClass("d-none");
        $("#Password").prop("disabled", false);
    });

    // Internal Account checkbox logic
    $("#IsInternal").on("change", function () {
        let form = $("#userForm");
        let password = $("#Password");
        let client = $("#ClientId");
        let suffix = $("#usernameSuffix");
        let label = $("#IsInternalLabel");
        let id = $("#id").val();

        if ($(this).is(":checked")) {
            label.text("Internal Account");
            suffix.removeClass("d-none");

            password.rules("remove", "required");
            password.prop("disabled", true).val("");

            client.prop("disabled", true).val(petronCorp);
            client.rules("remove", "required");
        } else {
            label.text("External Account");
            suffix.addClass("d-none");
            password.prop("disabled", false);
            client.prop("disabled", false);

            if (id == 0 || id === "")
            {
                // Only add required rule if adding a new user)
                password.rules("add", {
                    required: true,
                    messages: {
                        required: "Password is required for external accounts."
                    }
                });
            }

            client.rules("add", {
                required: true,
                messages: {
                    required: "Client Organization is required for external accounts."
                }
            });
        }

        clearFormValidation(form);
    });
});
