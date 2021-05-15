var grid;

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
    localStorage['navigation-map-type-options'] = kendo.stringify(grid.getOptions());
}

$(document).ready(function () {
    grid = $('#NavigationMapType').data('kendoGrid');
    var options = JSON.parse(localStorage['navigation-map-type-options']);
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