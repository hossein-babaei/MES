var grid;
var storageName = 'scheduler-action-plan-grid-options';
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
    grid = $("#SchedulerActionPlan").data("kendoGrid");
    var options = JSON.parse(localStorage[storageName]);
    if (options) {
        var originalOptions = grid.getOptions();

        options.columns[3].template = originalOptions.columns[3].template;
        options.columns[4].template = originalOptions.columns[4].template;
        options.columns[5].template = originalOptions.columns[5].template;
        options.columns[6].template = originalOptions.columns[6].template;

        grid.setOptions(options);
    }

});