var grid;

function onDataBound(arg) {
    localStorage["my-tickets-grid-options"] = kendo.stringify(grid.getOptions());
}

$(document).ready(function () {
    grid = $("#MyTicketsGrid").data("kendoGrid");

    var options = JSON.parse(localStorage["my-tickets-grid-options"]);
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