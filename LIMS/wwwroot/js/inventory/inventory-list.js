$(document).ready(function () {
    const listUrl = $('#list-id-url').val();

    let inventoryTable = $('#inventory-table').DataTable({
                        ajax: {
                            url: listUrl,
                            type: 'GET',
                            dataSrc: ''
                        },
                        columns: [
                            { data: 'itemId', visible: false, searchable: false },
                            { data: "itemName", width: "60%" },
                            { data: "availableStock", width: "20%" },
                            {
                                data: "isCritical",
                                width: "20%",
                                render: function (data, type, row) {
                                    if (data === true) {
                                        return '<span style="background-color:red; color:white; padding:2px 6px; border-radius:4px;">Critical</span>';
                                    } else {
                                        return '<span style="background-color:green; color:white; padding:2px 6px; border-radius:4px;">Safe</span>';
                                    }
                                }
                            }
                        ],
                        columnDefs: [
                            { className: 'text-center', targets: '_all' }
                        ],
                        responsive: false,
                        pageLength: 10,
                        language: {
                            emptyTable: "No data available in table"
                        }
                    });

    // Open Transactions of the Item (click on table row)
    $("#inventory-table").on("click", "tr", function () {
        let data = inventoryTable.row(this).data(); // store transaction object in tr's data-transaction

        if (!data) return;

        const params = new URLSearchParams({ itemId: data.itemId, itemName: data.itemName });
        window.location.href = `${urlInventoryTransaction}?${params.toString()}`;
    });
});
