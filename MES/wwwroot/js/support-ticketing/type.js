
function getEdit(rowId) {
    var action = $('#edit-url').val();
    preloader();
    $.get(action, { 'rowId': rowId }, function (r) {
        $('#edit-modal').html(r);
    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        $('#edit-modal').modal('show');
    });
}

function dropType(rowId) {
    remove($('#drop-url').val(), rowId);
}