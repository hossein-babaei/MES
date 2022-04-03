function showHistory(rowId) {
    preloader();
    $.get($('#history-url').val(), { 'rowId': rowId }, function (r) {
        $('#history-modal').html(r);
    }, 'html').then(function () {
        preloader();
        $('#history-modal').modal('show');
    });
}

function dropSupporter(rowId) {
    remove($('#drop-url').val(), rowId);
}