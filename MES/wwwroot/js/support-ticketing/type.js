var grid;
var storageName = 'support-ticketing-type-grid-options';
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

function getEdit(t) {
    var action = $('#edit-url').val();
    var rowid = $(t).data('rowid');
    preloader();
    $.get(action, { 'rowId': rowid }, function (r) {
        $('#edit-modal').html(r);
    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        $('#edit-modal').modal('show');
    });
}

function dropType(t) {
    remove($('#drop-url').val(), $(t).data('rowid'));
}

function onDataBound(arg) {
    localStorage[storageName] = kendo.stringify(grid.getOptions());
}

$(document).ready(function () {
    grid = $("#SupportTicketingType").data("kendoGrid");
    var options = JSON.parse(localStorage[storageName]);
    if (options) {
        var originalOptions = grid.getOptions();

        var validFromTemplate = originalOptions.columns[1].template;
        options.columns[1].template = validFromTemplate;

        grid.setOptions(options);
    }

});