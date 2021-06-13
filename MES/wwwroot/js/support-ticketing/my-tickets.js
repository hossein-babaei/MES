var grid;
var storageName = 'my-tickets-grid-options';
var kendoReqCounter = 1;

function confirmClose(t) {
    deleteForm.find('input[name=id]').val($(t).data('row-id'));
    $('#confirm-modal').modal('show');
}

function submitCloseTicket() {
    preloader();
    $('#close-form').submit();
}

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
    grid = $("#MyTicketsGrid").data("kendoGrid");

    var options = JSON.parse(localStorage[storageName]);
    if (options) {
        var originalOptions = grid.getOptions();

        options.dataSource.transport.read.url = originalOptions.dataSource.transport.read.url;

        var statusTemplate = originalOptions.columns[1].template;
        options.columns[1].template = statusTemplate;

        var updatedAtTemplate = originalOptions.columns[7].template;
        options.columns[7].template = updatedAtTemplate;

        var showTemplate = originalOptions.columns[8].template;
        options.columns[8].template = showTemplate;

        grid.setOptions(options);
    }
});