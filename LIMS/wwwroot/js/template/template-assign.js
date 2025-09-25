function refreshRowNumbers() {
    $("#tblProperties tbody tr").each(function (index) {
        let rowNumber = index + 1;
        $(this).find("td:first").text(rowNumber);
    });
}

$(document).ready(function () {
    // ✅ enable sortable with consistent column widths + grab/grabbing cursor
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

    // ✅ Load templates when product type is selected
    $("#ddlProductType").change(function () {
        const productTypeId = $(this).val();
        $("#tblProperties tbody").empty();

        if (!productTypeId) return;

        $.getJSON(`/ProductTypeTemplate/GetTemplates?productTypeId=${productTypeId}`, function (data) {
            if (!data || data.length === 0) return;

            data.forEach(item => {
                let row = `
                    <tr data-id="${item.testPropertyId}" style="cursor: grab;">
                        <td>${item.rowNumber}</td>
                        <td>${item.propertyName}</td>
                        <td>${item.testMethod}</td>
                        <td>
                            <button type="button" class="btn btn-sm btn-danger btnRemove"><i class="fas fa-minus"></i></button>
                            <input type="hidden" name="TestPropertyIds" value="${item.testPropertyId}" />
                        </td>
                    </tr>`;
                $("#tblProperties tbody").append(row);
            });
            refreshRowNumbers();
        });
    });

    // ✅ Add new property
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

    // ✅ Remove row
    $(document).on("click", ".btnRemove", function () {
        $(this).closest("tr").remove();
        refreshRowNumbers();
    });

    // ✅ Save all templates (row numbers based on current order)
    $("#btnSave").click(function () {
        const productTypeId = $("#ddlProductType").val();
        if (!productTypeId) {
            Swal.fire("Warning", "Please select a Product Type first.", "warning");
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
            url: "/ProductTypeTemplate/SaveTemplates",
            method: "POST",
            contentType: "application/json",
            data: JSON.stringify({
                productTypeId: productTypeId,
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
