var grid;
var storageName = 'system-model-properties-options';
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

function getEdit(t) {
    var id = $(t).data('row-id');
    preloader();
    $.get($('#edit-url').val(), { 'id': id }, function (r) {
        $('#edit-modal').html(r);
    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        $('#edit-modal').modal('show');
    });
}

function doRemove(t) {
    remove($('#delete-url').val(), $(t).data('row-id'));
}

$(document).ready(function () {
    grid = $('#SystemModelProperties').data('kendoGrid');
    var options = JSON.parse(localStorage[storageName]);
    if (options) {
        var originalOptions = grid.getOptions();

        options.columns[3].template = originalOptions.columns[3].template;
        options.columns[4].template = originalOptions.columns[4].template;

        grid.setOptions(options);
    }

});