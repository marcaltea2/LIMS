function refreshRowNumbers() {
    $("#tblProperties tbody tr").each(function (index) {
        let rowNumber = index + 1;
        $(this).find("td:first").text(rowNumber);
    });
}

$(document).ready(function () {
    let isDeleting = false;
    initSelect2();
    initialLoadDropdowns();

    $("#tblProperties tbody").sortable({
        helper: function (e, ui) {
            ui.children().each(function () {
                $(this).width($(this).width());
            });
            return ui;
        },
        start: function (event, ui) {
            ui.item.css("cursor", "grabbing");
        },
        stop: function (event, ui) {
            ui.item.css("cursor", "grab");
        },
        update: function () {
            refreshRowNumbers();
        }
    }).disableSelection();

    $("#ddlProductType").change(function () {
        const productTypeId = $(this).val();
        $("#tblProperties tbody").empty();

        getTemplate(productTypeId)
    });

    $(document).on('change', '#ddlCategory', function () {
        loadTestProperty($(this));
    });

    // Add new property
    $("#btnAdd").click(function () {
        const ddl = $("#ddlTestProperty");
        const testPropertyId = ddl.val();
        const selectedText = ddl.find("option:selected").text();

        if (!testPropertyId) {
            Swal.fire("Warning", "Please select a Test Property.", "warning");
            return;
        }

        // Prevent duplicates
        let exists = $("#tblProperties tbody input[value='" + testPropertyId + "']").length > 0;
        if (exists) {
            Swal.fire("Info", "This property is already added.", "info");
            return;
        }

        let parts = selectedText.split('|');
        let property = parts[0]?.trim() || "";
        let method = parts[1]?.trim() || "";

        let row = `
            <tr data-id="${testPropertyId}" style="cursor: grab;">
                <td class="text-center"></td>
                <td>${property}</td>
                <td>${method}</td>
                <td>
                    <button type="button" class="btn btn-sm btn-danger btnRemove"><i class="fas fa-minus"></i></button>
                    <input type="hidden" name="TestPropertyIds" value="${testPropertyId}" />
                </td>
            </tr>`;
        $("#tblProperties tbody").append(row);
        refreshRowNumbers();
    });

    // Remove row
    $(document).on("click", ".btnRemove", function () {
        $(this).closest("tr").remove();
        refreshRowNumbers();
    });

    $("#btnDelete").click(function () {
        if (isDeleting) return;

        let button = $(this);
        let originalText = button.html();
        const selectedProductTypeId = $("#ddlProductType").val();
        var returnUrl = $("#returnUrl").val() || templateListUrl;
        if (!selectedProductTypeId) {
            Swal.fire({
                title: "No template selected",
                text: "Please select a template to delete.",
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
                const url = `${templateDeleteUrl}/${selectedProductTypeId}`;

                $.ajax({
                    url: url,
                    type: "DELETE",
                    success: function (response) {
                        if (response.success) {
                            Swal.fire({
                                title: "Deleted!",
                                text: response.message || "Template has been deleted.",
                                icon: "success",
                                timer: 1500,
                                showConfirmButton: false
                            }).then(() => {
                                window.location.href = returnUrl;
                            });
                        } else {
                            Swal.fire({
                                title: "Error",
                                text: response.message || "Failed to delete template.",
                                icon: "error"
                            });
                        }
                    },
                    error: function () {
                        Swal.fire({
                            title: "Error",
                            text: "An error occurred while deleting the template.",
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

    // Save all templates (row numbers based on current order)
    $("#btnSave").click(function () {
        const productTypeId = $("#ddlProductType").val();
        const testPropertyCategoryId = $("#ddlCategory").val();

        if (!productTypeId) {
            Swal.fire("Warning", "Please select a Product Type first.", "warning");
            return;
        }

        if (!testPropertyCategoryId) {
            Swal.fire("Warning", "Please select a Test Property Category first.", "warning");
            return;
        }

        const templates = [];
        $("#tblProperties tbody tr").each(function (index) {
            templates.push({
                testPropertyId: parseInt($(this).find("input[name='TestPropertyIds']").val()),
                rowNumber: index + 1
            });
        });

        if (templates.length === 0) {
            Swal.fire("Warning", "Please add at least one Test Property.", "warning");
            return;
        }

        let $btn = $("#btnSave");
        $btn.prop("disabled", true);
        let originalHtml = $btn.html();
        $btn.html(`<span class="spinner-border spinner-border-sm me-2"></span>Saving...`);


        $.ajax({
            url: templateSaveUrl,
            method: "POST",
            contentType: "application/json",
            data: JSON.stringify({
                productTypeId: productTypeId,
                testPropertyCategoryId: testPropertyCategoryId,
                templates: templates
            }),
            success: function (res) {
                if (res.success) {
                    Swal.fire("Success", "Templates saved successfully.", "success");
                } else {
                    Swal.fire("Error", "Failed to save templates.", "error");
                }
            },
            error: function () {
                Swal.fire("Error", "An error occurred while saving.", "error");
            },
            complete: function () {
                $btn.prop("disabled", false).html(originalHtml);
            }
        });
    });
});

// Initial population of dropdowns
function initialLoadDropdowns() {
    // populate product dropdown based on selected product type
    $('.producttype-select').each(function () {
        var row = $(this).closest('tr');
        var selectedProductTypeId = $(this).val();

        var testCategoryDropdown = row.find('.testcategory-select');
        var selectedCategoryId = testCategoryDropdown.data('selected');

        var testPropertyDropdown = row.find('.property-select');
        var selectedTestPropertyId = testPropertyDropdown.data('selected');

        getTemplate(selectedProductTypeId);
        $('.producttype-select').prop('disabled', true);
        $('.testcategory-select').prop('disabled', true);

        if (!selectedProductTypeId) {
            loadTestCategory($(this), selectedCategoryId);
            loadTestProperty($(this), selectedTestPropertyId);

            $('.producttype-select').prop('disabled', false);
            $('.testcategory-select').prop('disabled', false);
        }
    });
}
// Populate Test Property Categories based on selected sample type
function loadTestCategory(productTypeDropdown, selectedCategoryId = null) {

    var productTypeId = productTypeDropdown.val();
    var testCategoryDropdown = $('#ddlCategory');

    if (!productTypeId) {
        testCategoryDropdown.html('<option value="">-- Select Test Category --</option>');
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

            populateDropdown(
                "#ddlCategory",
                result,
                selectedCategoryId,
                "testPropertyCategoryId",
                "testPropertyCategoryName",
                "Select Test Category"
            );

            if (selectedCategoryId) {
                loadTestProperty($('#ddlCategory'));
            }
        },
        error: function () {
            Swal.fire("Error", "Unable to fetch test category details.", "error");
        }
    });
}
// Populate Test Properties based on selected test category
function loadTestProperty(testCategoryDropdown, selectedTestPropertyId = null) {

    var testCategoryId = testCategoryDropdown.val();
    var testDropdown = $('#ddlTestProperty');

    if (!testCategoryId) {
        testDropdown.html('<option value="">-- Select Test Property --</option>');
        return;
    }

    $.ajax({
        url: GetPropertiesByCategoryUrl,
        type: 'GET',
        data: { testCategoryId: testCategoryId },
        success: function (response) {

            if (!response.success) {
                Swal.fire("Error", "Failed to load test property details.", "error");
                return;
            }

            const { data: result } = response;
            initSelect2();
            populateDropdown(
                "#ddlTestProperty",
                result,
                selectedTestPropertyId,
                "value",
                "text",
                "Select Test Property"
            );
        },
        error: function () {
            Swal.fire("Error", "Unable to fetch test property details.", "error");
        }
    });
}
// Get template by product type
function getTemplate(selectedProductTypeId) {
    if (!selectedProductTypeId) return;

    $.getJSON(`${baseUrl}ProductTypeTemplate/GetTemplates?productTypeId=${selectedProductTypeId}`, function (data) {

        let selectedCategoryId = null;

        if (data && data.length > 0) {
            selectedCategoryId = data[0]?.testpropertyCategoryId ?? null;

            data.forEach(item => {
                let row = `
                <tr data-id="${item.testPropertyId}" style="cursor: grab;">
                    <td>${item.rowNumber}</td>
                    <td>${item.testPropertyName}</td>
                    <td>${item.testMethod}</td>
                    <td>
                        <button type="button" class="btn btn-sm btn-danger btnRemove">
                            <i class="fas fa-minus"></i>
                        </button>
                        <input type="hidden" name="TestPropertyIds" value="${item.testPropertyId}" />
                    </td>
                </tr>`;
                $("#tblProperties tbody").append(row);
            });

            refreshRowNumbers();
        }

        // ✅ Load category AFTER getting selectedCategoryId
        loadTestCategory($("#ddlProductType"), selectedCategoryId);
        loadTestProperty($("#ddlTestProperty"));
    });
}

function initSelect2() {
    $("#ddlTestProperty").select2({
        theme: 'bootstrap4',
        placeholder: '-- Select Test Property --',
        allowClear: true,
        width: '100%',
        dropdownAutoWidth: true
    });

    $("#ddlCategory").select2({
        theme: 'bootstrap4',
        placeholder: '-- Select Test Category --',
        allowClear: true,
        width: '100%',
        dropdownAutoWidth: true
    });

    $("#ddlProductType").select2({
        theme: 'bootstrap4',
        placeholder: '-- Select Sample Type --',
        allowClear: true,
        width: '100%',
        dropdownAutoWidth: true
    });
}