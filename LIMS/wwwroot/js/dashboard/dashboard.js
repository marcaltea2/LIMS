$(document).ready(function () {
    $.getJSON("/Dashboard/GetDashboardData", function (data) {
        console.log(data);
        // Fill counts
        $("#requestForTesting").text(data.counts.requestForTesting);
        $("#samplesForTesting").text(data.counts.samplesForTesting);
        $("#testedSamples").text(data.counts.testedSamples);
        $("#reportsForCertification").text(data.counts.reportsForCertification);
        $("#reportsForApproval").text(data.counts.reportsForApproval);
        $("#approvedReports").text(data.counts.approvedReports);
        $("#archivedReports").text(data.counts.archivedReports);
        $("#certifiedReports").text(data.counts.certifiedReports);
        $("#inventoryItems").text(data.counts.noOfStocks);
        $("#criticalItems").text(data.counts.noOfCriticalStocks);
        $("#equipments").text(data.counts.noOfEquipments);

        // Fill categories dynamically
        var $container = $("#inventoryCategories");
        $container.empty();
        $.each(data.categories, function (i, cat) {
            var box = `
                <div class="col-xl-3">
                    <div class="bg-primary small-box">
                        <div class="inner">
                            <h3>${cat.totalItems}</h3>
                            <p>${cat.categoryName}</p>
                            <small>Critical: ${cat.criticalItems}</small>
                        </div>
                        <div class="icon"><i class="fas fa-pallet"></i></div>
                        <a href="/Inventory/Index?categoryId=${cat.categoryId}" 
                           class="small-box-footer">
                           MORE INFO <i class="fas fa-arrow-circle-right"></i>
                        </a>
                    </div>
                </div>`;
            $container.append(box);
        });
    }).fail(function () {
        // In case of error
        $(".small-box h3").html("<span class='text-danger'>Error</span>");
    });
});
