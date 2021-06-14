var grid;
var storageName = 'group-manager-options';
var kendoReqCounter = 1;

function onKendoReqStart(arg) {
    if (kendoReqCounter == 1 && localStorage[storageName] != undefined) {
        kendoReqCounter++;
        arg.preventDefault();
        return false;
    }
}

function onDataBound(arg) {
    localStorage[storageName] = kendo.stringify(grid.getOptions());
}

$(document).ready(function () {
    grid = $('#GroupManagerGrid').data('kendoGrid');
    var options = JSON.parse(localStorage[storageName]);
    if (options) {

        var originalOptions = grid.getOptions();

        options.columns[0].template = originalOptions.columns[0].template;

        options.columns[3].template = originalOptions.columns[3].template;

        options.columns[4].template = originalOptions.columns[4].template;

        grid.setOptions(options);
    }

});

function removeFunc(t) {
    var rowId = $(t).data('row-id');
    remove($('#remove-group-url').val(), rowId);
}