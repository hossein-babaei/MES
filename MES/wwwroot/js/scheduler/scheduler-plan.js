var grid;
var storageName = 'scheduler-plan-grid-options';
var kendoReqCounter = 1;

function onKendoReqStart(arg) {
    if (kendoReqCounter == 1 && localStorage[storageName] != undefined) {
        kendoReqCounter++;
        arg.preventDefault();
        return false;
    }
}

function resetFilter() {
    $('form.k-filter-menu button[type="reset"]').trigger('click');
}

function onDataBound(arg) {
    localStorage[storageName] = kendo.stringify(grid.getOptions());
}

$(document).ready(function () {
    grid = $("#SchedulerPlan").data("kendoGrid");
    var options = JSON.parse(localStorage[storageName]);
    if (options) {
        var originalOptions = grid.getOptions();

        options.columns[1].template = originalOptions.columns[1].template;
        options.columns[2].template = originalOptions.columns[2].template;
        options.columns[3].template = originalOptions.columns[3].template;

        grid.setOptions(options);
    }

});