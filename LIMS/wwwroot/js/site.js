// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

function getCurrentDateTimeLocal(currentDate = null) {
    const now = currentDate ?? new Date();

    const year = now.getFullYear();
    const month = String(now.getMonth() + 1).padStart(2, '0');
    const day = String(now.getDate()).padStart(2, '0');
    const hours = String(now.getHours()).padStart(2, '0');
    const minutes = String(now.getMinutes()).padStart(2, '0');

    return `${year}-${month}-${day}T${hours}:${minutes}`;
}

// FUNCTION: Populate dropdown lists
function populateDropdown(selector, list, selectedValue, valueField, textField, placeholder) {
    const $dropdown = $(selector);
    $dropdown.empty().append(`<option value="">-- ${placeholder} --</option>`);

    if (Array.isArray(list)) {
        $.each(list, function (i, item) {
            $dropdown.append(
                $("<option>", {
                    value: item[valueField],
                    text: item[textField],
                    selected: item[valueField] === selectedValue
                })
            );
        });
    }
}