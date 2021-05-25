var grid;

function showHistory(t) {
    preloader();
    var rowId = $(t).data('rowid');
    $.get($('#history-url').val(), { 'rowId': rowId }, function (r) {
        $('#history-modal').html(r);
    }, 'html').then(function () {
        preloader();
        $('#history-modal').modal('show');
    });
}

function resetFilter() {
    $('form.k-filter-menu button[type="reset"]').trigger('click');
}

function onDataBound(arg) {
    localStorage["supporter-list-grid-options"] = kendo.stringify(grid.getOptions());
}

function dropSupporter(t) {
    remove($('#drop-url').val(), $(t).data('rowid'));
}

$(document).ready(function () {
    grid = $("#SupporterList").data("kendoGrid");
    var options = JSON.parse(localStorage["supporter-list-grid-options"]);
    if (options) {
        var originalOptions = grid.getOptions();

        var validFromTemplate = originalOptions.columns[1].template;
        options.columns[1].template = validFromTemplate;

        var historytTemplate = originalOptions.columns[3].template;
        options.columns[3].template = historytTemplate;

        grid.setOptions(options);
    }

});