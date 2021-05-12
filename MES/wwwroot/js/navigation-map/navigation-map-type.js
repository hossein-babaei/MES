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