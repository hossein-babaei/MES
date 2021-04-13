function getEdit(t, id) {
    preloader();
    $.get($(t).data('url'), { 'id': id }, function (r) {
        $('#edit-modal').html(r);
    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        $('#edit-modal').modal('show');
    });
}