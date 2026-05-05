$(document).ready(function () {
    let isDeleting = false;
    let cachedProperties = [];
    let rowIndex = $("#propertiesTable tbody tr").length;

    function addRow(index = 0) {
        let row = `
            <tr>
                <td hidden>
                    <input name="TestResults[${index}].RowNumber" value="${index + 1}" class="form-control form-control-sm" readonly/>
                </td>
                <td>
                    <select name="TestResults[${index}].TestPropertyId" class="form-control form-control-sm test-property-dropdown">
                        <option value="">-- Select Test Property --</option>
                    </select>
                </td>
                <td>
                    <input name="TestResults[${index}].TestPropertyMethod" class="form-control form-control-sm text-center test-property-method" readonly/>
                </td>
                <td>
                    <input name="TestResults[${index}].RawData" class="form-control form-control-sm text-center" disabled />
                </td>
                <td>
                    <input name="TestResults[${index}].TestSpecification" class="form-control form-control-sm text-center" />
                </td>
                <td>
                    <input name="TestResults[${index}].Result" class="form-control form-control-sm" />
                </td>
                <td>
                    <button type="button" class="btn btn-danger btn-sm remove-row">
                        <i class="fas fa-minus"></i>
                    </button>
                </td>
            </tr>`;

        $("#propertiesTable tbody").append(row);
    }

    // Add new sample row
    $("#addRow").click(function () {
        addRow(rowIndex);
        rowIndex++; 

        const newRow = $("#propertiesTable tbody tr:last");
        const dropdown = newRow.find(".test-property-dropdown");

        loadProperties(dropdown);
    });

    $(".test-property-dropdown").each(function () {
        const dropdown = $(this);
        const selectedVal = dropdown.val(); // save selected value
        loadProperties(dropdown, function () {
            dropdown.val(selectedVal); 
            dropdown.trigger("change");
        });
    });

    $(document).on("change", ".test-property-dropdown", function () {
        const selectedId = parseInt($(this).val());
        const row = $(this).closest("tr");
        const methodInput = row.find(".test-property-method");
        const rawDataInput = row.find('input[name*="RawData"]');

        if (!selectedId) {
            methodInput.val("");
            rawDataInput.prop('disabled', true).val('');
            return;
        }

        const property = cachedProperties.find(p => p.testPropertyId === selectedId);
        const methodName = property?.testPropertyMethod?.testPropertyMethodName ?? "";
        const isKinematic = property?.testPropertyName?.toLowerCase().includes("kinematic viscosity");

        methodInput.val(methodName);
        rawDataInput.prop('disabled', !isKinematic);
        if (!isKinematic) rawDataInput.val('');
    });

    function loadProperties(dropdown, callback = null) {
        $.ajax({
            url: GetTestPropertiesUrl,
            type: 'GET',
            success: function (response) {
                if (!response.success) {
                    Swal.fire("Error", "Failed to load property details.", "error");
                    return;
                }
                cachedProperties = response.data;
                populateDropdown(dropdown, response.data, null, "testPropertyId", "testPropertyName", "Select Test Property");

                if (callback) callback(); // ✅ restore selected value after populate
            },
            error: function () {
                Swal.fire("Error", "Unable to fetch test property details.", "error");
            }
        });
    }

    function reindexRows() {
        $("#propertiesTable tbody tr").each(function (i, row) {
            $(row).find("select, input").each(function () {
                let name = $(this).attr("name");
                if (name) {
                    // Replace the index inside the square brackets [x]
                    name = name.replace(/\[\d+\]/, `[${i}]`);
                    $(this).attr("name", name);

                    // If it's the RowNumber field, also update its value
                    if (name.includes("RowNumber")) {
                        $(this).val(i + 1); // start from 1 instead of 0
                    }
                }
            });
        });

        // Reset the rowIndex counter
        rowIndex = $("#propertiesTable tbody tr").length;
    }

    // Remove sample row
    $(document).on("click", ".remove-row", function () {
        const rows = $("#propertiesTable tbody tr");

        if (rows.length > 1) {
            $(this).closest("tr").remove();
            reindexRows();
        }
    });

    // Save/Edit
    $("#labTestForm").on("submit", function (e) {
        e.preventDefault();

        const form = $(this);
        const submitButton = form.find('[type="submit"]');
        const propertiesTable = $("#propertiesTable tbody");
        const isReturned = $('input[name="IsReturned"]').val();
                
        // Prevent double submission
        if (form.data('submitting')) return;

        // Client-side validation check
        if (!form.valid()) {
            return;
        }

        // Remove rows where all inputs except RowNumber are empty
        propertiesTable.find("tr").each(function () {
            let hasValue = false;
            $(this).find("input").each(function () {
                if (!$(this).attr("name").includes("RowNumber") && $(this).val().trim() !== "") {
                    hasValue = true;
                    return false; // break
                }
            });
            if (!hasValue) $(this).remove();
        });

        // Reindex after cleanup
        reindexRows();

        // Ensure at least one property row exists
        if (propertiesTable.children("tr").length === 0) {
            Swal.fire({
                title: "Validation Error",
                text: "At least one test property is required.",
                icon: "warning"
            });
            return;
        }

        // Mark as submitting
        form.data('submitting', true);
        const originalButtonText = submitButton.html();
        submitButton.prop('disabled', true);
        submitButton.html('<span class="spinner-border spinner-border-sm me-2"></span>Saving...');

        const formData = form.serialize();

        const sendEmail = (data) => {
            submitButton.html('<span class="spinner-border spinner-border-sm me-2"></span>Sending Email...');

            $.ajax({
                url: labTestSendEmailUrl,
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(data),
                success: function (response) {
                    if (response.success) {
                        Swal.fire({
                            title: 'Success!',
                            text: response.message,
                            icon: 'success',
                            timer: 1500,
                            showConfirmButton: false
                        }).then(() => {
                            window.location.href = `${baseUrl}Samples/Index?category=SamplesForTesting&title=Samples%20for%20Testing`;
                        });
                    } else {
                        Swal.fire({
                            title: "Error",
                            text: response.message,
                            icon: "error"
                        });
                    }
                },
                error: function (response) {
                    Swal.fire({
                        title: "Error",
                        text: response.message + 'failed to send email.',
                        icon: "error"
                    });
                },
                complete: function () {
                    submitButton.prop('disabled', false);
                    submitButton.html(originalButtonText);
                }
            });
        };

        const sendEmailResubmit = (data) => {
            submitButton.html('<span class="spinner-border spinner-border-sm me-2"></span>Sending Email...');

            $.ajax({
                url: labTestSendEmailResubmitUrl,
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(data),
                success: function (response) {
                    if (response.success) {
                        Swal.fire({
                            title: 'Success!',
                            text: response.message,
                            icon: 'success',
                            timer: 1500,
                            showConfirmButton: false
                        }).then(() => {
                            window.location.href = `${baseUrl}Samples/Index?category=SamplesForTesting&title=Samples%20for%20Testing`;
                        });
                    } else {
                        Swal.fire({
                            title: "Error",
                            text: response.message,
                            icon: "error"
                        });
                    }
                },
                error: function (response) {
                    Swal.fire({
                        title: "Error",
                        text: response.message + 'failed to send email.',
                        icon: "error"
                    });
                },
                complete: function () {
                    submitButton.prop('disabled', false);
                    submitButton.html(originalButtonText);
                }
            });
        };

        $.ajax({
            url: labTestSaveUrl,
            type: 'POST',
            data: formData,
            success: function (response) {
                if (response.success) {
                    if (!response.isEdit) {
                        sendEmail(response.data);
                    }
                    else if (isReturned == 'True') {
                        sendEmailResubmit(response.data);
                    }
                    else {
                        Swal.fire({
                            title: 'Success!',
                            text: response.message,
                            icon: 'success',
                            timer: 1500,
                            showConfirmButton: false
                        }).then(() => {
                            window.location.href = `${baseUrl}Samples?category=TestedSamples&title=Tested%20Samples`;
                        });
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
            complete: function (response) {
                form.data('submitting', false);
                if (response?.isEdit) {
                    submitButton.prop('disabled', false);
                    submitButton.html(originalButtonText);
                }
            }
        });
    });

    // Delete
    $("#btnDelete").on("click", function () {
        if (isDeleting) return;
        let button = $(this);
        let originalText = button.html();
        let selectedLabTestId = $("#labTestForm input[name='LabTestId']").val();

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

                const url = `${labTestDeleteUrl}/${selectedLabTestId}`;

                $.ajax({
                    url: url,
                    type: "DELETE",
                    success: function (response) {
                        if (response.success) {
                            Swal.fire({
                                title: "Deleted!",
                                text: response.message || "Laboratory Test has been deleted.",
                                icon: "success",
                                timer: 1500,
                                showConfirmButton: false
                            }).then(() => {
                                window.location.href = `${baseUrl}Dashboard/Index`;
                            });
                        } else {
                            Swal.fire({
                                title: "Error",
                                text: response.message || "Failed to delete Laboratory Test.",
                                icon: "error"
                            });
                        }
                    },
                    error: function () {
                        Swal.fire({
                            title: "Error",
                            text: "An error occurred while deleting the Laboratory Test.",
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
});
