// particles.js config (network style similar to your image)
particlesJS("particles-js", {
    "particles": {
        "number": { "value": 150, "density": { "enable": true, "value_area": 800 } },
        "color": { "value": "#00d4ff" },
        "shape": { "type": "circle" },
        "opacity": { "value": 0.4, "random": false },
        "size": { "value": 3, "random": true },
        "line_linked": { "enable": true, "distance": 140, "color": "#00d4ff", "opacity": 0.45, "width": 1 },
        "move": { "enable": true, "speed": 2.2, "direction": "none", "random": false, "straight": false, "out_mode": "out" }
    },
    "interactivity": {
        "detect_on": "canvas",
        "events": { "onhover": { "enable": true, "mode": "repulse" }, "onclick": { "enable": true, "mode": "push" }, "resize": true },
        "modes": { "repulse": { "distance": 100, "duration": 0.4 } }
    },
    "retina_detect": true
});

// Show SweetAlert if Azure AD redirect contains error param
document.addEventListener("DOMContentLoaded", function () {
    const urlParams = new URLSearchParams(window.location.search);
    const error = urlParams.get("error");

    if (error === "NotRegistered") {
        Swal.fire({
            icon: "error",
            title: "Access Denied",
            text: "You are not registered to access this system."
        });
    } else if (error === "NoEmail") {
        Swal.fire({
            icon: "warning",
            title: "Invalid Login",
            text: "We could not retrieve your email from Azure AD."
        });
    }


});

$("#loginForm").on("submit", function (e) {
    e.preventDefault();

    const azureBtn = $(".azure-btn");
    let form = $(this);
    let submitBtn = form.find("button[type='submit']");
    let spinner = submitBtn.find(".spinner-border");
    let btnText = submitBtn.find(".btn-text");

    // Client-side validation check
    if (!form.valid()) {
        return;
    }

    spinner.removeClass("d-none");
    btnText.text("Logging in...");
    submitBtn.prop("disabled", true);
    azureBtn.prop("disabled", true);

    let formData = $(this).serialize();

    $.ajax({
        url: "/Account/Login",
        type: "POST",
        data: formData,
        success: function (response) {
            $(".field-validation-error").text("").removeClass("field-validation-error");

            if (response.success) {
                window.location.href = response.redirectUrl || "/Dashboard";
            } else {
                spinner.addClass("d-none");
                btnText.text("Login");
                submitBtn.prop("disabled", false);
                azureBtn.prop("disabled", false);

                if (response.errors) {
                    $.each(response.errors, function (key, messages) {
                        var validationSpan = $("[data-valmsg-for='" + key + "']");
                        if (validationSpan.length > 0) {
                            validationSpan
                                .addClass("field-validation-error")
                                .removeClass("field-validation-valid")
                                .text(messages[0]); // First error message
                        }
                    });
                }

                Swal.fire({
                    title: "Login Failed",
                    text: response.message || "Invalid username or password.",
                    icon: "error"
                });
            }
        }
    });
});

$("#azureLoginForm").on("submit", function () {
    const loginBtn = $(".login-btn");
    let submitBtn = $(this).find("button[type='submit']");
    let spinner = submitBtn.find(".spinner-border");
    let btnText = submitBtn.find(".btn-text");

    // Show spinner & disable button
    spinner.removeClass("d-none");
    btnText.text("Redirecting...");
    submitBtn.prop("disabled", true);
    loginBtn.prop("disabled", true);
});