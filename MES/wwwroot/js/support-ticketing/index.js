var grid;
var storageName = 'support-ticketing-room-grid-options';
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
    grid = $("#SupportTicketingRoomGrid").data("kendoGrid");
    var options = JSON.parse(localStorage[storageName]);
    if (options) {
        var originalOptions = grid.getOptions();

        options.columns[1].template = originalOptions.columns[1].template;

        options.columns[7].template = originalOptions.columns[7].template;

        options.columns[8].template = originalOptions.columns[8].template;

        grid.setOptions(options);
    }
});