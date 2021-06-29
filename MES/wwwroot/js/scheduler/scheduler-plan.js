var grid;
var storageName = 'scheduler-plan-grid-options';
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

$(document).ready(function () {
    grid = $("#SchedulerPlan").data("kendoGrid");
    var options = JSON.parse(localStorage[storageName]);
    if (options) {
        var originalOptions = grid.getOptions();

        options.columns[1].template = originalOptions.columns[1].template;
        options.columns[2].template = originalOptions.columns[2].template;
        options.columns[3].template = originalOptions.columns[3].template;

        grid.setOptions(options);
    }

});

function getActions(t) {
    preloader();
    var rowId = $(t).data('row-id');
    $.get($('#get-actions-url').val(), { 'rowId': rowId }, function (r) {
        $('#actions-modal #append-section').html('<div class="row"></div>');
        $.each(r, function (i, v) {
            $('#actions-modal #append-section .row').append('<div class="col-auto mb-3"><div class="btn btn-secondary">' + v.name + ' <span class="badge badge-light">' + v.type + '</span> <span class="badge badge-light">' + v.status + '</span></div></div>');
        });
    }, 'json').then(function () {
        preloader();
        $('#actions-modal').modal('show');
    });
}