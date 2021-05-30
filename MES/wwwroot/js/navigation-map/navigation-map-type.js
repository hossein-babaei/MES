var grid;
var storageName = 'navigation-map-type-options';
var kendoReqCounter = 1;

function onKendoReqStart(arg) {
    if (kendoReqCounter == 1 && localStorage[storageName] != undefined) {
        kendoReqCounter++;
        arg.preventDefault();
        return false;
    }
}

function getEdit(t) {
    preloader();

    $.get($(t).data('url'), { 'rowId': $(t).data('rowid') }, function (r) {
        $('#edit-modal').html(r);
    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        $('#edit-modal').modal('show');
    });
}

function onDataBound(arg) {
    localStorage[storageName] = kendo.stringify(grid.getOptions());
}

$(document).ready(function () {
    grid = $('#NavigationMapType').data('kendoGrid');
    var options = JSON.parse(localStorage[storageName]);
    if (options) {

        var originalOptions = grid.getOptions();

        var titleTemplate = originalOptions.columns[0].template;
        options.columns[0].template = titleTemplate;

        var issystemicTemplate = originalOptions.columns[1].template;
        options.columns[1].template = issystemicTemplate;

        var viewTemplate = originalOptions.columns[2].template;
        options.columns[2].template = viewTemplate;

        var editTemplate = originalOptions.columns[3].template;
        options.columns[3].template = editTemplate;

        grid.setOptions(options);
    }

});