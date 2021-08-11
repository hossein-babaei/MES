var grid;
var storageName = 'users-options';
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
    grid = $('#SystemModel').data('kendoGrid');
    var options = JSON.parse(localStorage[storageName]);
    if (options) {
        var originalOptions = grid.getOptions();

        var editTemplate = originalOptions.columns[5].template;
        options.columns[5].template = editTemplate;

        grid.setOptions(options);
    }

});