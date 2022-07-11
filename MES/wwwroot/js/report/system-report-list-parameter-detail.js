function getCreate(reportListParameterId) {
    preloader();
    $.get('/Report/CreateSystemReportListParameter', { 'reportListParameterRowId': reportListParameterId }, function (r) {
        $('#create-modal').html(r);
    }, 'html').then(function () {
        preloader();
        parseValidator('#create-form');
        $('#create-modal').modal('show');
    });
}

function getEdit(id) {
    preloader();
    $.get('/Report/EditSystemReportListParameter', { 'id': id }, function (r) {
        $('#edit-modal').html(r);
    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        $('#edit-modal').modal('show');
    });
}