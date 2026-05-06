$(document).ready(function () {
    initTooltips();
    const listUrl = $('#list-id-url').val();

    let samplesTable = $('#samples-table').DataTable({
        ajax: {
            url: listUrl,
            type: 'GET',
            dataSrc: ''
        },
        columns: [
            { data: 'sampleId', visible: false, searchable: false },
            { data: 'cocId', visible: false, searchable: false },
            { data: 'cocNumber' },
            { data: 'sampledDate' },
            { data: 'clientName' },
            { data: "productName" },
            { data: 'sampleSource' },
            { data: 'quantity' },
            { data: 'requestedBy' },
            { data: 'status' },
            { data: 'notes' }
        ],
        columnDefs: [
            { className: 'text-center', targets: '_all' },
            {
                targets: 2,
                render: function (data, type, row) {
                    if (!row.isRegularTAT) {
                        return '🔥 ' + data;
                    }
                    return data;
                }
            },
            {
                //targets: 3,
                //type: 'date',
                //render: function (data, type, row) {
                //    if (type === 'display') {
                //        return new Date(data).toLocaleDateString('en-US');
                //    }
                //    return data;
                //}

                targets: 3,
                type: 'date',
                render: function (data, type, row) {
                    if (type === 'display' && data) {
                        return new Date(data).toLocaleString('en-US', {
                            month: 'numeric',
                            day: 'numeric',
                            year: 'numeric',
                            hour: 'numeric',
                            minute: '2-digit',
                            hour12: true
                        });
                    }
                    return data;
                }
            }
        ],
        createdRow: function (row, data, dataIndex) {
            //if (!data.isRegularTAT) {
            //    $('td:eq(0)', row).addClass('tat-warning-cell');

            //}

            if (data.isReturned) {
                $(row).css('background-color', '#ffcccc');
            }
            else if (data.dateReturned) {
                $(row).css('background-color', '#ccffcc');
            }
            else if (data.isReceived) {
                $(row).css('background-color', '#ccffcc');
            }

        },
        ordering: false,
        responsive: false,
        pageLength: 10,
        language: {
            emptyTable: "No data available in table"
        }
    });

    $('#samples-table').wrap('<div style="overflow-x: auto; width: 100%; white-space: nowrap;"></div>');

    $("#samples-table").on("click", "tr", function () {
        let data = samplesTable.row(this).data();
        if (!data) return;

        let userRole = $(".container-fluid").data("user-role");
        let sampleId = data.sampleId; 

        if (userRole === Roles.Client && data.isReturned) {
            loadClientSample(sampleId);
        }

        // Show modal only for Tester role
        if (userRole !== Roles.Tester) return;

        const url = `${samplesGetUrl}/${sampleId}`;

        $.ajax({
            url: url,
            type: "GET",
            success: function (sample) {
                if (sample) {
                    $('input[name="SampleId"]').val(sample.sampleId);
                    $('input[name="SampleSource"]').val(sample.sampleSource ?? '');

                    // Product Name
                    $('input[name="Product.ProductName"]').val(sample.product?.productName ?? sample.productName ?? '');

                    // TAT Type
                    $('input[name="ChainOfCustody.IsRegularTAT"]').val(sample.chainOfCustody?.isRegularTAT ? 'Regular TAT' : 'Rush TAT');

                    // Sampled Date
                    if (sample.sampledDate) {
                        const date = new Date(sample.sampledDate);
                        const formattedDate = getCurrentDateTimeLocal(date);
                        $('input[name="SampledDate"]').val(formattedDate);
                    } else {
                        $('input[name="SampledDate"]').val('');
                    }

                    // Received Section
                    $('#IsReceived').prop('checked', sample.isReceived).trigger('change');
                    if (sample.dateReceived) {
                        const date = new Date(sample.dateReceived);
                        const formattedDate = getCurrentDateTimeLocal(date);
                        $('#DateReceived').val(formattedDate);
                    } else {
                        $('#DateReceived').val('');
                    }

                    // Returned Section
                    $('#IsReturned').prop('checked', sample.isReturned).trigger('change');
                    if (sample.dateReturned) {
                        const date = new Date(sample.dateReturned);
                        const formattedDate = getCurrentDateTimeLocal(date);
                        $('#DateReturned').val(formattedDate);
                    } else {
                        $('#DateReturned').val('');
                    }

                    // Remarks
                    $('textarea[name="Remarks"]').val(sample.remarks ?? '');

                    $("#sampleModalLabel").text("Sample Details");
                    $("#sampleModal").modal("show");
                    $('#receivedReturnedValidation').text('');
                } else {
                    Swal.fire({
                        title: "Error",
                        text: "Unable to load sample details.",
                        icon: "error"
                    });
                }
            },
            error: function () {
                Swal.fire({
                    title: "Error",
                    text: "An unexpected error occurred.",
                    icon: "error"
                });
            }
        });
    });

    $(document).on('change', '#IsReceived', function () {
        const $dateReceived = $('#DateReceived');
        const $isReturned = $('#IsReturned')
        const currentValue = $dateReceived.val();

        if (this.checked) {
            $dateReceived.prop('disabled', false);
            $isReturned.prop('disabled', true);

            if (!currentValue) {
                const now = new Date();
                const formatted = now.toISOString().slice(0, 16);
                $dateReceived.val(formatted);
            }
        } else {
            $dateReceived.prop('disabled', true);
            $isReturned.prop('disabled', false);
        }
    });

    $(document).on('change', '#IsReturned', function () {
        const $dateReturned = $('#DateReturned');
        const $isReceived = $('#IsReceived');
        const currentValue = $dateReturned.val();

        if (this.checked) {
            $dateReturned.prop('disabled', false);
            $isReceived.prop('disabled', true);

            if (!currentValue) {
                const now = new Date();
                const formatted = now.toISOString().slice(0, 16);
                $dateReturned.val(formatted);
            }
        } else {
            $dateReturned.prop('disabled', true);
            $isReceived.prop('disabled', false);
        }
    });


    // Save
    $("#sampleForm").on("submit", function (e) {
        e.preventDefault();

        let form = $(this);
        let submitButton = form.find('[type="submit"]');

        if (form.data('submitting')) {
            return;
        }

        // Validate Remarks
        const remarks = $('#Remarks').val()?.trim();
        if (!remarks) {
            $('#Remarks').addClass('is-invalid');
            $('#Remarks').next('.text-danger').text('Remarks is required.');
            return;
        } else {
            $('#Remarks').removeClass('is-invalid');
            $('#Remarks').next('.text-danger').text('');
        }

        const isReceived = $('#IsReceived').is(':checked');
        const isReturned = $('#IsReturned').is(':checked');

        if (!isReceived && !isReturned) {
            $('#receivedReturnedValidation').text('Either Received or Returned must be checked.');

            $('#IsReceived').focus();
            return false;
        }
        else {
            $('#receivedReturnedValidation').text('');
        }

        form.data('submitting', true);
        let originalButtonText = submitButton.html();
        let formData = $(this).serialize();

        const warningMessage = "Successfully saved but, ";

        const sendEmail = (data) => {
            submitButton.html('<span class="spinner-border spinner-border-sm me-2"></span>Sending Email...');

            if (data.isReceived) {
                message = 'Sample received and email sent to client successfully.';
            } else if (data.isReturned) {
                message = 'Sample returned and email sent to client successfully.';
            } else {
                message = 'Sample updated successfully.';
            }

            $.ajax({
                url: samplesSendEmailUrl,
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(data),
                success: function (response) {
                    if (response.success) {
                        Swal.fire({
                            title: "Success!",
                            text: message.success,
                            icon: "success",
                            timer: 1500,
                            showConfirmButton: false
                        });
                    } else {
                        Swal.fire({
                            title: "Error",
                            text: warningMessage + response.message,
                            icon: "error"
                        });
                    }
                },
                error: function () {
                    Swal.fire({
                        title: "Error",
                        text: warningMessage + 'failed to send email.',
                        icon: "error"
                    });
                },
                complete: function () {
                    $('#sampleModal').modal('hide');
                    $("#sampleForm")[0].reset();

                    form.data('submitting', false);
                    submitButton.prop('disabled', false);
                    submitButton.html(originalButtonText);
                }
            });
        };

        $.ajax({
            url: samplesUpdateStatusUrl,
            type: "POST",
            data: formData,
            beforeSend: function () {
                submitButton.prop('disabled', true);
                submitButton.html('<span class="spinner-border spinner-border-sm me-2"></span>Saving...');
            },
            success: function (response) {
                if (response.success) {
                    let rowIndex = samplesTable.rows().indexes().filter(function (index) {
                        return samplesTable.cell(index, 0).data() == response.data.sampleId;
                    });

                    if (rowIndex.length > 0) {
                        let row = samplesTable.row(rowIndex[0]);
                        let existingData = row.data();

                        if (response.data.isReceived || response.data.isReturned) {
                            $(row.node()).fadeOut(400, function () {
                                row.remove().draw(false);
                            });
                        }
                        else {
                            let updatedData = $.extend({}, existingData, response.data);

                            // update row data
                            row.data(updatedData).invalidate();

                            // move to top visually
                            let updatedRowNode = row.node();
                            $(updatedRowNode).fadeOut(200, function () {
                                let data = samplesTable.row(updatedRowNode).data();
                                row.remove();
                                let newRow = samplesTable.row.add(data).draw(false).node();
                                $('#samples-table tbody').prepend(newRow);
                                $(newRow).fadeIn(300);
                            });
                        }
                    }
                    sendEmail(response.data);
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

    // Populate products based on selected product type

    $(document).on('change', '.producttype-select', function () {
        loadProducts($(this));
        loadTestCategory($(this));
    });

    function loadProducts(productTypeDropdown, selectedProductId = null) {

        var row = productTypeDropdown.closest('tr');
        var productDropdown = row.find('.product-select');
        var productTypeId = productTypeDropdown.val();

        if (!productTypeId) {
            productDropdown.html('<option value="">-- Select Product --</option>');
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

                populateDropdown("#ProductId", result, null, "productId", "productName", "Select Sample");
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

                populateDropdown("#TestPropertyCategoryId", result, null, "testPropertyCategoryId", "testPropertyCategoryName", "Select Required Test");
            },

            error: function () {
                Swal.fire("Error", "Unable to fetch test category details.", "error");
            }
        });
    }

    // FUNCTION: Load sample data
    function loadClientSample(sampleId) {
        const url = `${samplesGetClientSampleUrl}/${sampleId}`;

        $.ajax({
            url: url,
            type: "GET",
            success: function (response) {
                if (!response.success) {
                    Swal.fire("Error", "Failed to load sample details.", "error");
                    return;
                }

                const { data: sample, products, testPropertyCategories, unitOfMeasures, productTypes } = response;

                populateDropdown("#ProductId", products, sample.productId, "productId", "productName", "Select Sample");
                populateDropdown("#ProductTypeId", productTypes, sample.product.productTypeId, "productTypeId", "productTypeName", "Select Sample Type");
                populateDropdown("#TestPropertyCategoryId", testPropertyCategories, sample.testPropertyCategoryId, "testPropertyCategoryId", "testPropertyCategoryName", "Select Required Test");
                populateDropdown("#UomId", unitOfMeasures, sample.uomId, "unitOfMeasureId", "unitOfMeasureName", "Select Unit Of Measure");

                fillSampleForm(sample);
                $("#clientSampleModal").modal("show");
            },
            error: function () {
                Swal.fire("Error", "Unable to fetch sample details.", "error");
            }
        });
    }

    // FUNCTION: Fill form fields
    function fillSampleForm(sample) {

        const date = new Date(sample.sampledDate);
        const formattedDate = getCurrentDateTimeLocal(date);

        $('input[name="SampleId"]').val(sample.sampleId);
        $('input[name="SampleSource"]').val(sample.sampleSource ?? '');
        $('input[name="Quantity"]').val(sample.quantity ?? '');
        $('textarea[name="Notes"]').val(sample.notes ?? '');
        $('textarea[name="Remarks"]').val(sample.remarks ?? 'No Remarks.');
        $('input[name="SampledDate"]').val(formattedDate);
    }

    // FUNCTION: Submit (Re-submit Returned Sample)
    function submitClientSample() {
        let $modal = $("#clientSampleModal");
        let submitButton = $("#btnClientResubmit");
        if (submitButton.data("submitting")) return;

        // Validate all required fields including dynamic rows
        if (!validateSampleDetails()) {
            // Stop submission if invalid
            return;
        }

        submitButton.data("submitting", true);
        let originalText = submitButton.html();

        const formData = {
            SampleId: $modal.find('input[name="SampleId"]').val(),
            ProductId: $modal.find("#ProductId").val(),
            testPropertyCategoryId: $modal.find("#TestPropertyCategoryId").val(),
            UomId: $modal.find("#UomId").val(),
            SampleSource: $modal.find('input[name="SampleSource"]').val(),
            Quantity: $modal.find('input[name="Quantity"]').val(),
            SampledDate: $modal.find('input[name="SampledDate"]').val(),
            Notes: $modal.find('textarea[name="Notes"]').val(),
            Remarks: $modal.find('textarea[name="Remarks"]').val(),
            IsReturned: false
        };

        $.ajax({
            url: resubmitSampleUrl,
            type: "POST",
            data: JSON.stringify(formData),
            contentType: "application/json",
            beforeSend: function () {
                submitButton.prop("disabled", true);
                submitButton.html('<span class="spinner-border spinner-border-sm me-2"></span>Re-submitting...');
            },
            success: function (res) {
                if (res.success && res.data) {
                    updateSamplesTable(res.sampleList);

                    submitButton.html('<span class="spinner-border spinner-border-sm me-2"></span>Sending Email...');

                    $.ajax({
                        url: samplesResubmitSendEmailUrl,
                        type: "POST",
                        data: JSON.stringify(res.data),
                        contentType: "application/json",
                        success: function (emailRes) {
                            if (emailRes.success) {
                                Swal.fire({
                                    title: "Success!",
                                    text: "Sample re-submitted and email sent successfully.",
                                    icon: "success",
                                    timer: 1500,
                                    showConfirmButton: false
                                });
                            } else {
                                Swal.fire({
                                    title: "Warning",
                                    text: "Successfully saved but, failed to send email.",
                                    icon: "warning"
                                });
                            }
                        },
                        error: function () {
                            Swal.fire({
                                title: "Error",
                                text: "Successfully saved but, failed to send email.",
                                icon: "error"
                            });
                        },
                        complete: function () {
                            $("#clientSampleModal").modal("hide");
                            samplesTable.ajax.reload(null, false);

                            submitButton.prop("disabled", false);
                            submitButton.html(originalText);
                            submitButton.data("submitting", false);
                        }
                    });
                } else {
                    Swal.fire("Warning", res.message || "Unable to re-submit.", "warning");
                    $("#clientSampleModal").modal("hide");
                    samplesTable.ajax.reload(null, false);

                    submitButton.prop("disabled", false);
                    submitButton.html(originalText);
                    submitButton.data("submitting", false);
                }
            },
            error: function () {
                Swal.fire("Error", "Unexpected error during re-submission.", "error");
                $("#clientSampleModal").modal("hide");
                submitButton.prop("disabled", false);
                submitButton.html(originalText);
                submitButton.data("submitting", false);
            }
        });
    }

    // FUNCTION: Update DataTable with new or updated sample
    function updateSamplesTable(updatedSample) {
        const allData = samplesTable.rows().data().toArray();

        // Remove old record (if exists) and prepend new data at the top
        const filteredData = allData.filter(x => x.sampleId !== updatedSample.sampleId);
        const newData = [updatedSample, ...filteredData];

        samplesTable.clear().rows.add(newData).draw(false);

        // Apply background colors
        samplesTable.rows().every(function () {
            const d = this.data();
            const $row = $(this.node());
            const today = new Date().toDateString();
            const dateReturned = d.dateReturned ? new Date(d.dateReturned).toDateString() : null;

            if (d.isReturned) {
                $row.css('background-color', '#ffcccc'); // light red
            } else if (dateReturned === today) {
                $row.css('background-color', '#ccffcc'); // light green
            } else {
                $row.css('background-color', '');
            }
        });
    }

    // EVENT: Button click to resubmit
    $("#btnClientResubmit").on("click", submitClientSample);

    function validateSampleDetails() {
        let isValid = true;

        // Loop through all required fields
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
    function initTooltips() {
        $('[data-required="true"]').tooltip({
            title: "",
            placement: "top",
            trigger: "manual"
        });
    }
});
