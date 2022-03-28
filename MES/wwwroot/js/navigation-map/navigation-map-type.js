function getEdit(rowId) {
    preloader();

    $.get('/NavigationMap/EditNavigationMapType', { 'rowId': rowId }, function (r) {
        $('#edit-modal').html(r);
    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        $('#edit-modal').modal('show');
    });
}