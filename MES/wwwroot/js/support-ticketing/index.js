var grid;

function onDataBound(arg) {
    localStorage["support-ticketing-room-grid-options"] = kendo.stringify(grid.getOptions());
}

$(document).ready(function () {
    grid = $("#SupportTicketingRoomGrid").data("kendoGrid");
    var options = JSON.parse(localStorage["support-ticketing-room-grid-options"]);
    if (options) {
        var originalOptions = grid.getOptions();

        var statusTemplate = originalOptions.columns[1].template;
        options.columns[1].template = statusTemplate;

        var updatedAtTemplate = originalOptions.columns[7].template;
        options.columns[7].template = updatedAtTemplate;

        var detailsTemplate = originalOptions.columns[8].template;
        options.columns[8].template = detailsTemplate;

        grid.setOptions(options);
    }

});