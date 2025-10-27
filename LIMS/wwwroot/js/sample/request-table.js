$(document).ready(function () {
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
            { data: 'requestStatus' },
            { data: 'remarks' }
        ],
        columnDefs: [
            { className: 'text-center', targets: '_all' },
            {
                targets: 3,
                type: 'date',
                render: function (data, type, row) {
                    if (type === 'display') {
                        return new Date(data).toLocaleDateString('en-US');
                    }
                    return data;
                }
            }
        ],
        ordering: false,
        responsive: false,
        pageLength: 10,
        language: {
            emptyTable: "No data available in table"
        }
    });

    $("#samples-table").on("click", "tr", function () {
        let data = samplesTable.row(this).data();
        if (!data) return;

        let userRole = $(".container-fluid").data("user-role");

        if (userRole === Roles.Client) {
            let cocId = data.cocId; 

            window.location.href = `${baseUrl}COC/Upsert/${cocId}`;
            return;
        }

        // Show modal only for Tester role
        if (userRole !== Roles.Tester) return;

        let sampleId = data.sampleId; 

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

                    // Sampled Date
                    if (sample.sampledDate) {
                        const date = new Date(sample.sampledDate);
                        $('input[name="SampledDate"]').val(date.toISOString().split('T')[0]);
                    } else {
                        $('input[name="SampledDate"]').val('');
                    }

                    // Received Section
                    $('#IsReceived').prop('checked', sample.isReceived).trigger('change');
                    if (sample.dateReceived) {
                        const date = new Date(sample.dateReceived);
                        $('#DateReceived').val(date.toISOString().slice(0, 16));
                    } else {
                        $('#DateReceived').val('');
                    }

                    // Returned Section
                    $('#IsReturned').prop('checked', sample.isReturned).trigger('change');
                    if (sample.dateReturned) {
                        const date = new Date(sample.dateReturned);
                        $('#DateReturned').val(date.toISOString().slice(0, 16));
                    } else {
                        $('#DateReturned').val('');
                    }

                    // Remarks
                    $('textarea[name="Remarks"]').val(sample.remarks ?? '');

                    $("#sampleModalLabel").text("Sample Details");
                    $("#sampleModal").modal("show");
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
        const currentValue = $dateReceived.val();

        if (this.checked) {
            $dateReceived.prop('disabled', false);

            if (!currentValue) {
                const now = new Date();
                const formatted = now.toISOString().slice(0, 16);
                $dateReceived.val(formatted);
            }
        } else {
            $dateReceived.prop('disabled', true);
        }
    });

    $(document).on('change', '#IsReturned', function () {
        const $dateReturned = $('#DateReturned');
        const currentValue = $dateReturned.val();

        if (this.checked) {
            $dateReturned.prop('disabled', false);

            if (!currentValue) {
                const now = new Date();
                const formatted = now.toISOString().slice(0, 16);
                $dateReturned.val(formatted);
            }
        } else {
            $dateReturned.prop('disabled', true);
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

        form.data('submitting', true);
        let originalButtonText = submitButton.html();

        let formData = $(this).serialize();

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
                        $('#sampleModal').modal('hide');
                        $("#sampleForm")[0].reset();

                        Swal.fire({
                            title: "Success!",
                            text: message.success,
                            icon: "success",
                            timer: 1500,
                            showConfirmButton: false
                        });

                        let rowIndex = samplesTable.rows().indexes().filter(function (index) {
                            return samplesTable.cell(index, 0).data() == response.data.sampleId;
                        });

                        if (rowIndex.length > 0) {
                            let row = samplesTable.row(rowIndex[0]);

                            // Format the date for display
                            let sampledDate = new Date(response.data.sampledDate);
                            let formattedDate = sampledDate.toLocaleDateString('en-US', {
                                day: '2-digit',
                                month: 'short',
                                year: '2-digit'
                            });

                            // Update each cell
                            row.cell(rowIndex[0], 2).data(response.data.clientName);
                            row.cell(rowIndex[0], 3).data(response.data.product.productName);
                            row.cell(rowIndex[0], 4).data(response.data.sampleSource);
                            row.cell(rowIndex[0], 5).data(response.data.sampledDate);
                            row.cell(rowIndex[0], 6).data(response.data.quantity);
                            row.cell(rowIndex[0], 7).data(response.data.chainOfCustody.createdByUser.userName);
                            row.cell(rowIndex[0], 8).data(
                                response.data.isReceived ? "Received" :
                                    response.data.isReturned ? "Returned" : ""
                            );
                            row.cell(rowIndex[0], 9).data(response.data.remarks);

                            // Redraw the table to reflect changes
                            samplesTable.draw(false);
                        }
                    } else {
                        Swal.fire({
                            title: "Error",
                            text: messages.warning + response.message,
                            icon: "error"
                        });
                    }
                },
                error: function () {
                    Swal.fire({
                        title: "Error",
                        text: messages.warning + 'failed to send email.',
                        icon: "error"
                    });
                },
                complete: function () {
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
});
