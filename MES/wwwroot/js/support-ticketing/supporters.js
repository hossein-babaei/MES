var grid;
var storageName = 'supporter-list-grid-options';
var kendoReqCounter = 1;

function onKendoReqStart(arg) {
    if (kendoReqCounter == 1 && localStorage[storageName] != undefined) {
        kendoReqCounter++;
        arg.preventDefault();
        return false;
    }
}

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
    localStorage[storageName] = kendo.stringify(grid.getOptions());
}

function dropSupporter(t) {
    remove($('#drop-url').val(), $(t).data('rowid'));
}

$(document).ready(function () {
    grid = $("#SupporterList").data("kendoGrid");
    var options = JSON.parse(localStorage[storageName]);
    if (options) {
        var originalOptions = grid.getOptions();

        var validFromTemplate = originalOptions.columns[1].template;
        options.columns[1].template = validFromTemplate;

        var historytTemplate = originalOptions.columns[3].template;
        options.columns[3].template = historytTemplate;

        grid.setOptions(options);
    }

});