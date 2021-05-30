var grid;
var storageName = 'system-help-options';
var kendoReqCounter = 1;

function onKendoReqStart(arg) {
    if (kendoReqCounter == 1 && localStorage[storageName] != undefined) {
        kendoReqCounter++;
        arg.preventDefault();
        return false;
    }
}

if ($('#Content').length > 0) {
    CKEDITOR.replace('Content', {
        customConfig: '/lib/ckeditor/Config.js'
    });

    CKEDITOR.instances['Content'].setData($('#last-content').val());
}

function showContent(t) {
    CKEDITOR.instances['Content'].setData($(t).data('content'));
}

function getHelpHistory(id) {
    preloader();
    $.get('/Settings/GetHelpHistory', { 'id': id }, function (r) {
        $('#history-modal').html(r);
    }, 'html').then(function () {
        $('#history-modal').modal('show');
        preloader();
    });
}

function removeFunc(id) {
    deleteForm.attr('action', $('delete-url').val());
    deleteForm.find('input[name=id]').val(id);
    $('#delete-modal').modal('show');
}

function resetFilter() {
    $('form.k-filter-menu button[type="reset"]').trigger('click');
}

function onDataBound(arg) {
    localStorage[storageName] = kendo.stringify(grid.getOptions());
}

$(document).ready(function () {
    grid = $('#SystemHelpGrid').data('kendoGrid');
    var options = JSON.parse(localStorage[storageName]);
    if (options) {
        var originalOptions = grid.getOptions();

        var regionTemplate = originalOptions.columns[1].template;
        options.columns[1].template = regionTemplate;

        var validFromTemplate = originalOptions.columns[2].template;
        options.columns[2].template = validFromTemplate;

        var validToTemplate = originalOptions.columns[3].template;
        options.columns[3].template = validToTemplate;

        var historyTemplate = originalOptions.columns[5].template;
        options.columns[5].template = historyTemplate;

        var editTemplate = originalOptions.columns[6].template;
        options.columns[6].template = editTemplate;

        var deleteTemplate = originalOptions.columns[7].template;
        options.columns[7].template = deleteTemplate;

        grid.setOptions(options);
    }

});