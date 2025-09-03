$(document).ready(function () {
    initSelect2();
    initTooltips();
    initSelect2Tooltips();
        
    let rowIndex = $("#samplesTable tbody tr").length;
    let productOptions = $("#samplesTable select.product-select:first").html();

    function addRow(index = 0) {
        const today = new Date().toISOString().split('T')[0];

        let row = `
            <tr>
                <td>
                    <select name="ChainOfCustody.Samples[${index}].ProductId" class="form-select form-select-sm product-select" data-required="true">${productOptions}</select>
                </td>
                <td>
                    <input name="ChainOfCustody.Samples[${index}].SampleSource" class="form-control form-control-sm" />
                </td>
                <td>
                    <input name="ChainOfCustody.Samples[${index}].SampledDate" type="date" class="form-control form-control-sm" data-required="true" value="${today}" />
                </td>
                <td>
                    <input name="ChainOfCustody.Samples[${index}].Quantity" class="form-control form-control-sm quantity-input text-center" type="number" min="1" value="1" data-required="true" />
                </td>
                <td>
                    <input name="ChainOfCustody.Samples[${index}].TestRequired" class="form-control form-control-sm" />
                </td>
                <td>
                    <input name="ChainOfCustody.Samples[${index}].Notes" class="form-control form-control-sm" />
                </td>
                <td>
                    <button type="button" class="btn btn-danger btn-sm remove-row">
                        <i class="fas fa-minus"></i>
                    </button>
                </td>
            </tr>`;

        $("#samplesTable tbody").append(row);
    }

    // Add new sample row
    $("#addRow").click(function () {
        addRow(rowIndex);
        initSelect2();
        initTooltips();
        initSelect2Tooltips();

        rowIndex++;
    });

    // Remove sample row
    $(document).on("click", ".remove-row", function () {
        $(this).closest("tr").remove();
    });

    $("form").on("submit", function (e) {
        let isValid = true;

        $('[data-required="true"]').each(function () {
            const $el = $(this);
            const val = $el.val();

            if (!val || val === '') {
                isValid = false;
                $el.addClass('is-invalid');
                $el.tooltip('show');
            } else {
                $el.removeClass('is-invalid');
                $el.tooltip('hide');
            }
        });

        if (!isValid) e.preventDefault();
    });

    // Hide tooltip on input/change
    $(document).on('input change', '[data-required="true"]', function () {
        const $el = $(this);
        if ($el.val()) {
            $el.removeClass('is-invalid').tooltip('hide');
        }
    });

    // Save/Edit
    $("#cocForm").on("submit", function (e) {
        e.preventDefault();

        const form = $(this);
        const submitButton = form.find('[type="submit"]');

        // Prevent double submission
        if (form.data('submitting')) return;

        // Client-side validation check
        if (!form.valid()) {
            return;
        }

        // Mark as submitting
        form.data('submitting', true);
        const originalButtonText = submitButton.html();
        submitButton.prop('disabled', true);
        submitButton.html('<span class="spinner-border spinner-border-sm me-2"></span>Saving...');

        const formData = form.serialize();

        $.ajax({
            url: '/COC/Save', 
            type: 'POST',
            data: formData,
            success: function (response) {
                if (response.success) {
                    Swal.fire({
                        title: 'Success!',
                        text: response.message,
                        icon: 'success',
                        timer: 1500,
                        showConfirmButton: false
                    }).then(() => {
                       /* if (response.pdfUrl) window.open(response.pdfUrl, '_blank');*/
                    });

                    // If editing, update row in table
                    if (response.isEdit) {
                        window.location.href = res.redirectUrl;
                    } else {
                        form[0].reset();
                        initSelect2();
                        initTooltips();
                        $("#samplesTable tbody").empty();
                        addRow(0);
                    }
                } else {
                    Swal.fire({
                        title: 'Error',
                        text: response.message,
                        icon: 'error'
                    });
                }
            },
            error: function () {
                Swal.fire({
                    title: 'Error',
                    text: 'Something went wrong while saving.',
                    icon: 'error'
                });
            },
            complete: function () {
                form.data('submitting', false);
                submitButton.prop('disabled', false);
                submitButton.html(originalButtonText);
            }
        });
    });
      

    function initSelect2() {
        $(".product-select").select2({
            theme: 'bootstrap4',
            placeholder: '-- Select Product --',
            allowClear: true,
            width: '100%',
            dropdownAutoWidth: true
        });
    }

    function initTooltips() {
        $('[data-required="true"]').tooltip({
            title: "This field is required",
            placement: "top",
            trigger: "manual"
        });
    }

    // If using Select2, attach tooltip to Select2 container
    function initSelect2Tooltips() {
        $('.product-select').each(function () {
            const $select = $(this);
            const $container = $select.next('.select2-container');
            $container.tooltip({
                title: "This field is required",
                placement: "top",
                trigger: "manual"
            });
        });
    }
});
