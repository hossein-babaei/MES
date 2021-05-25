function onDataBound(arg) {
    localStorage["support-ticketing-room-grid-options"] = kendo.stringify(grid.getOptions());
}

$(document).ready(function () {
    grid = $("#SupportTicketingRoomGrid").data("kendoGrid");
    var options = JSON.parse(localStorage["support-ticketing-room-grid-options"]);
    if (options) {
        var originalOptions = grid.getOptions();

        var updatedAtTemplate = originalOptions.columns[6].template;
        options.columns[6].template = updatedAtTemplate;

        var historytTemplate = originalOptions.columns[7].template;
        options.columns[7].template = historytTemplate;

        grid.setOptions(options);
    }

});