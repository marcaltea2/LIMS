$(document).ready(function () {
    const isInternal = $("#isInternal").val() === "True" || $("#isInternal").val() === "true";
    const usernameField = $("#usernameField");
    const passwordField = $("#passwordField");
    const usernameSuffix = $("#usernameSuffix");
    var form = $("#userForm");
    //const userId = $("input[name='Id']").val();

    // 🔸 Handle internal user UI logic
    if (isInternal) {
        usernameField.prop("readonly", true);
        passwordField.prop("readonly", true);
        usernameSuffix.removeClass("d-none");
    } else {
        usernameField.prop("readonly", false);
        passwordField.prop("readonly", false);
        usernameSuffix.addClass("d-none");
    }

    // Preview PRC Seal image before upload
    $("#prcSealInput").on("change", function (e) {
        const file = e.target.files[0];
        if (file) {
            const reader = new FileReader();
            reader.onload = function (ev) {
                $("#prcSealPreview").attr("src", ev.target.result);
            };
            reader.readAsDataURL(file);

            $("#clearPRCSealFlag").val("false");
        }
    });

    // 🧼 Clear PRC Seal Image
    $("#clearPrcSeal").on("click", function () {
        const defaultImage = $("#prcSealPreview").data("default");
        $("#prcSealPreview").attr("src", defaultImage || "/images/no-image.png");

        // Clear the file input so it doesn't overwrite with old file
        $("#prcSealInput").val("");

        // Mark flag to true, to tell server to delete the image
        $("#clearPRCSealFlag").val("true");
    });

    // Save
    form.on("submit", function (e) {
        e.preventDefault();

        const canvas = document.getElementById("signaturePad");
        const ctx = canvas ? canvas.getContext("2d") : null;

        const formData = new FormData(this);

        // Add signature if canvas exists
        if (canvas !== null && ctx !== null && $("#clearSignatureFlag").val() === "false") {
            const signatureData = canvas.toDataURL("image/png");
            if (signatureData && signatureData.length > 100) {
                formData.append("SignatureData", signatureData);
            }
        }

        let submitButton = form.find('[type="submit"]');

        form.data('submitting', true);
        let originalButtonText = submitButton.html();
        submitButton.prop('disabled', true);
        submitButton.html('<span class="spinner-border spinner-border-sm me-2"></span>Saving...');

        $.ajax({
            url: 'UserSettings/UpdateUser',
            type: form.attr("method"),
            data: formData,
            processData: false,
            contentType: false,
            success: function (response) {
                if (response.success) {
                    Swal.fire({
                        title: "Success!",
                        text: response.message,
                        icon: "success",
                        timer: 1500,
                        showConfirmButton: false
                    });
                } else {
                    Swal.fire({
                        title: "Error",
                        text: response.message,
                        icon: "error"
                    });
                }
            },
            error: function () {
                Swal.fire({
                    icon: "error",
                    title: "Error",
                    text: "Something went wrong while updating user settings.",
                    confirmButtonText: "OK",
                });
            },
            complete: function () {
                form.data('submitting', false);
                submitButton.prop('disabled', false);
                submitButton.html(originalButtonText);
            }
        });
    });
});
