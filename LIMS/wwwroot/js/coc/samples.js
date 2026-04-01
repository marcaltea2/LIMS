$(document).ready(function () {
    let isDeleting = false;
    initSelect2();
    initTooltips();
    initSelect2Tooltips();
        
    let rowIndex = $("#samplesTable tbody tr").length;
    let productOptions = $("#samplesTable select.product-select:first").html();
    let productTypeOptions = $("#samplesTable select.producttype-select:first").html();
    let testOptions = $("#samplesTable select.test-select:first").html();
    let uomOptions = $("#samplesTable select.uom-select:first").html();

    function addRow(index = 0) {
        /*const today = new Date().toISOString().split('T')[0];*/
        const today = getCurrentDateTimeLocal();

        let row = `
            <tr>
                 <td>
                    <select name="ChainOfCustody.Samples[${index}].Product.ProductTypeId" class="form-select form-select-sm producttype-select" data-required="true" >${productTypeOptions}</select>
                </td>

                <td>
                    <select name="ChainOfCustody.Samples[${index}].ProductId" class="form-select form-select-sm product-select" data-required="true">${productOptions}</select>
                </td>

                <td>
                    <select name="ChainOfCustody.Samples[${index}].TestPropertyCategoryId" class="form-select form-select-sm test-select" data-required="true">${testOptions}</select>
                </td>

                <td>
                    <input name="ChainOfCustody.Samples[${index}].SampleSource" class="form-control form-control-sm" data-required="true" />
                </td>

                <td>
                    <input name="ChainOfCustody.Samples[${index}].SampledDate" type="datetime-local" class="form-control form-control-sm" data-required="true" value="${today}" />
                </td>

                <td>
                    <input name="ChainOfCustody.Samples[${index}].Quantity" class="form-control form-control-sm quantity-input text-center" type="number" min="1" value="1" data-required="true" />
                </td>

                <td>
                    <select name="ChainOfCustody.Samples[${index}].UomId" class="form-select form-select-sm uom-select" data-required="true">${uomOptions}</select>         
                </td>

                <td>
                    <input name="ChainOfCustody.Samples[${index}].Notes" class="form-control form-control-sm" data-required="true"/>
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

    // populate product dropdown based on selected product type
    $('.producttype-select').each(function () {
        var row = $(this).closest('tr');

        var productDropdown = row.find('.product-select');
        var selectedProductId = productDropdown.data('selected');

        var requiredTestDropdown = row.find('.test-select');
        var selectedTestCategoryId = requiredTestDropdown.data('selected');

        loadProducts($(this), selectedProductId);
        loadTestCategory($(this), selectedTestCategoryId);
    });

    $(document).on('change', '.producttype-select', function () {
        loadProducts($(this));
        loadTestCategory($(this));
    });

    function loadProducts(productTypeDropdown, selectedProductId = null) {

        var row = productTypeDropdown.closest('tr');
        var productDropdown = row.find('.product-select');
        var productTypeId = productTypeDropdown.val();

        if (!productTypeId) {
            productDropdown.html('<option value="">-- Select Sample --</option>');
            return;
        }
           
        $.ajax({
            url: GeProductsByProductTypeUrl,
            type: 'GET',
            data: { productTypeId: productTypeId },
            success: function (response) {

                if (!response.success) {
                    Swal.fire("Error", "Failed to load sample details.", "error");
                    return;
                }

                const { data: result } = response;

                // Populate ONLY this row's product dropdown
                const selectedValue = selectedProductId || productDropdown.val();

                populateDropdown(productDropdown, result, selectedValue, "productId", "productName", "Select Sample");
            },

            error: function () {
                Swal.fire("Error", "Unable to fetch sample details.", "error");
            }
        });
    }

    function loadTestCategory(productTypeDropdown, selectedTestCategoryId = null) {

        var row = productTypeDropdown.closest('tr');
        var testCategoryDropdown = row.find('.test-select');
        var productTypeId = productTypeDropdown.val();

        if (!productTypeId) {
            testCategoryDropdown.html('<option value="">-- Select Required Test --</option>');
            return;
        }

        $.ajax({
            url: GetCategoryByProductTypeUrl,
            type: 'GET',
            data: { productTypeId: productTypeId },
            success: function (response) {

                if (!response.success) {
                    Swal.fire("Error", "Failed to load test category details.", "error");
                    return;
                }

                const { data: result } = response;
                
                // Populate ONLY this row's product dropdown
                const selectedValue = selectedTestCategoryId || testCategoryDropdown.val();

                populateDropdown(testCategoryDropdown, result, selectedValue, "testPropertyCategoryId", "testPropertyCategoryName", "Select Required Test");
            },

            error: function () {
                Swal.fire("Error", "Unable to fetch test category details.", "error");
            }
        });
    }

    function reindexRows() {
        $("#samplesTable tbody tr").each(function (i, row) {
            $(row).find("select, input").each(function () {
                let name = $(this).attr("name");
                if (name) {
                    // Replace the index inside the square brackets [x]
                    name = name.replace(/\[\d+\]/, `[${i}]`);
                    $(this).attr("name", name);
                }
            });
        });

        // Reset the rowIndex counter
        rowIndex = $("#samplesTable tbody tr").length;
    }

    // Remove sample row
    $(document).on("click", ".remove-row", function () {
        $(this).closest("tr").remove();
        reindexRows();
    });

    function validateForm() {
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

        return isValid;
    }

    $("#cocForm").on("submit", function (e) {
        e.preventDefault();
        const form = $(this);

        if (form.data('submitting')) return;

        // **Use custom validation for all dynamic rows**
        if (!validateForm()) return;

        form.data('submitting', true);
        const submitButton = form.find('[type="submit"]');
        const originalButtonText = submitButton.html();

        submitButton.prop('disabled', true).html('Saving...');

        const formData = form.serialize();

        // Ajax save or normal submit here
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
        if (!validateForm()) return;
        //if (!form.valid()) {
        //    return;
        //}

        // Mark as submitting
        form.data('submitting', true);
        const originalButtonText = submitButton.html();

        const formData = form.serialize();

        const resetButton = () => {
            form.data('submitting', false);
            submitButton.prop('disabled', false);
            submitButton.html(originalButtonText);
        };

        const resetForm = () => {
            form[0].reset();
            initSelect2();
            initTooltips();
            $("#samplesTable tbody").empty();
            addRow(0);
            loadNextCOCNumber();
        };

        const loadNextCOCNumber = () => {
            $.ajax({
                url: '/COC/GenerateNextCOCNumber',
                type: 'GET',
                success: function (data) {
                    $("#ChainOfCustody_COCNumber").val(data);
                },
                error: function (xhr) {
                    console.error('Error fetching next COC number:', xhr);
                }
            });
        };

        const sendEmail = (cocId, isEdit) => {
            submitButton.html('<span class="spinner-border spinner-border-sm me-2"></span>Sending Email...');

            const messages = {
                success: isEdit
                    ? 'Chain of Custody updated and email sent successfully.'
                    : 'Chain of Custody saved and email sent successfully.',
                warning: isEdit
                    ? 'COC updated successfully, but '
                    : 'COC saved successfully, but '
            };

            const handlePostEmail = (alertConfig) => {
                Swal.fire(alertConfig).then(() => {
                    if (isEdit) {
                        window.location.href = cocIndexUrl;
                    } else {
                        resetForm();
                    }
                });
                resetButton();
            };

            $.ajax({
                url: cocSendEmailUrl,
                type: 'POST',
                data: { cocId, isEdit },
                success: function (emailResponse) {
                    if (emailResponse.success) {
                        handlePostEmail({
                            title: 'Success!',
                            text: emailResponse.message ||
                                (isEdit
                                    ? 'Chain of Custody updated and email sent successfully.'
                                    : 'Chain of Custody saved and email sent successfully.'),
                            icon: 'success',
                            timer: 1800,
                            showConfirmButton: false
                        });
                    } else {
                        handlePostEmail({
                            title: 'Email Sending Failed',
                            html: `
                                <p><strong>Reason:</strong> ${emailResponse.message || 'Unknown error occurred.'}</p>
                                <p class="text-muted small">Please contact your system administrator if this continues.</p>
                            `,
                            icon: 'error',
                            confirmButtonText: 'OK'
                        });
                    }
                },
                error: function (xhr, status, error) {
                    let message = 'An unexpected error occurred while sending the email.';
                    if (xhr.responseText) {
                        try {
                            const err = JSON.parse(xhr.responseText);
                            if (err.message) message = err.message;
                        } catch {
                            message = xhr.responseText;
                        }
                    }

                    handlePostEmail({
                        title: 'Server Error',
                        html: `
                            <p><strong>Status:</strong> ${xhr.status} (${status})</p>
                            <p><strong>Message:</strong> ${message}</p>
                        `,
                        icon: 'error',
                        confirmButtonText: 'Close'
                    });
                }
            });
        };

        $.ajax({
            url: cocSaveUrl,
            type: 'POST',
            data: formData,
            beforeSend: function () {
                submitButton.prop('disabled', true);
                submitButton.html('<span class="spinner-border spinner-border-sm me-2"></span>Saving...');
            },
            success: function (response) {
                if (response.success) {
                    sendEmail(response.cocId, response.isEdit);
                } else {
                    Swal.fire({
                        title: 'Error',
                        text: response.message,
                        icon: 'error'
                    });
                    resetButton();
                }
            },
            error: function () {
                Swal.fire({
                    title: 'Error',
                    text: 'Something went wrong while saving.',
                    icon: 'error'
                });
                resetButton();
            }
        });
    });

    // Delete
    $("#btnDelete").on("click", function () {
        if (isDeleting) return;
        let button = $(this);
        let originalText = button.html();
        let selectedCOCId = $("#cocForm input[name='ChainOfCustody.COCId']").val();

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

                const url = `${cocDeleteUrl}/${selectedCOCId}`;

                $.ajax({
                    url: url,
                    type: "DELETE",
                    success: function (response) {
                        if (response.success) {
                            Swal.fire({
                                title: "Deleted!",
                                text: response.message || "Chain of Custody has been deleted.",
                                icon: "success",
                                timer: 1500,
                                showConfirmButton: false
                            }).then(() => {
                                window.location.href = cocIndexUrl;
                            });
                        } else {
                            Swal.fire({
                                title: "Error",
                                text: response.message || "Failed to delete Chain of Custody.",
                                icon: "error"
                            });
                        }
                    },
                    error: function () {
                        Swal.fire({
                            title: "Error",
                            text: "An error occurred while deleting the Chain of Custody.",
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

    function initSelect2() {
        //$(".product-select").select2({
        //    theme: 'bootstrap4',
        //    placeholder: '-- Select Product --',
        //    allowClear: true,
        //    width: '100%',
        //    dropdownAutoWidth: true
        //});

        //$(".producttype-select").select2({
        //    theme: 'bootstrap4',
        //    placeholder: '-- Select Product Type --',
        //    allowClear: true,
        //    width: '100%',
        //    dropdownAutoWidth: true
        //});

        //$(".uom-select").select2({
        //    theme: 'bootstrap4',
        //    placeholder: '-- Select Unit Of Measure --',
        //    allowClear: true,
        //    width: '100%',
        //    dropdownAutoWidth: true
        //});

        //$(".test-select").select2({
        //    theme: 'bootstrap4',
        //    placeholder: '-- Select Required Test --',
        //    allowClear: true,
        //    width: '100%',
        //    dropdownAutoWidth: true
        //});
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

        $('.producttype-select').each(function () {
            const $select = $(this);
            const $container = $select.next('.select2-container');
            $container.tooltip({
                title: "This field is required",
                placement: "top",
                trigger: "manual"
            });
        });

        $('.uom-select').each(function () {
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
