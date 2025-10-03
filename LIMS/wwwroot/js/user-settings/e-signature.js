$(document).ready(function () {
    const canvas = document.getElementById("signaturePad");
    if (!canvas) return; // some roles might not have signature pad

    const ctx = canvas.getContext("2d");
    let drawing = false;

    // 🟨 Set canvas background to white initially
    ctx.fillStyle = "white";
    ctx.fillRect(0, 0, canvas.width, canvas.height);

    // 🖼 Load existing signature image if present
    const existingSignature = canvas.dataset.signature;
    if (existingSignature) {
        const img = new Image();
        img.onload = function () {
            // Clear canvas first before drawing
            ctx.clearRect(0, 0, canvas.width, canvas.height);
            ctx.drawImage(img, 0, 0, canvas.width, canvas.height);
        };
        img.src = existingSignature;
    }

    // 📝 Drawing logic
    const getPos = (e) => {
        const rect = canvas.getBoundingClientRect();
        const clientX = e.touches ? e.touches[0].clientX : e.clientX;
        const clientY = e.touches ? e.touches[0].clientY : e.clientY;
        return { x: clientX - rect.left, y: clientY - rect.top };
    };

    const startDraw = (e) => {
        drawing = true;
        ctx.beginPath();
        const pos = getPos(e);
        ctx.moveTo(pos.x, pos.y);
        $("#clearSignatureFlag").val("false");
    };

    const draw = (e) => {
        if (!drawing) return;
        const pos = getPos(e);
        ctx.lineTo(pos.x, pos.y);
        ctx.stroke();
    };

    const stopDraw = () => {
        drawing = false;
    };

    const resetCanvas = () => {
        ctx.clearRect(0, 0, canvas.width, canvas.height);
        ctx.fillStyle = "white";
        ctx.fillRect(0, 0, canvas.width, canvas.height);
        /*$("#clearSignatureFlag").val("true");*/
        //$("#signatureUpload").val("");
    };

    resetCanvas();

    // Mouse events
    $(canvas).on("mousedown", startDraw);
    $(canvas).on("mousemove", draw);
    $(canvas).on("mouseup mouseout", stopDraw);

    // Touch events
    $(canvas).on("touchstart", startDraw);
    $(canvas).on("touchmove", draw);
    $(canvas).on("touchend touchcancel", stopDraw);

    // Upload signature image
    $("#signatureUpload").on("change", function () {
        const file = this.files[0];
        if (!file) return;
        const reader = new FileReader();
        reader.onload = (e) => {
            const img = new Image();
            img.onload = () => {
                resetCanvas();
                ctx.drawImage(img, 0, 0, canvas.width, canvas.height);
            };
            img.src = e.target.result;
        };
        reader.readAsDataURL(file);
    });

    // 🧹 Clear signature
    $("#clearSignature").on("click", function () {
        $("#clearSignatureFlag").val("true");
        $("#signatureUpload").val("");
        resetCanvas();
    });
});
