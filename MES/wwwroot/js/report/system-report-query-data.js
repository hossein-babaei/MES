function getCreate() {
    preloader();
    $.get('/Report/CreateSystemReportQueryData', {}, function (r) {
        $('#create-modal').html(r);
    }, 'html').then(function () {
        preloader();
        parseValidator('#create-form');
        $('#create-modal').modal('show');
    });;
}

function getEdit(id) {
    preloader();
    $.get('/Report/EditSystemReportQueryData', { 'id': id }, function (r) {
        $('#edit-modal').html(r);
    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        $('#edit-modal').modal('show');
    });
}