function getActions(rowId) {
    preloader();
    $.get($('#get-actions-url').val(), { 'rowId': rowId }, function (r) {
        $('#actions-modal #append-section').html('<div class="row"></div>');
        $.each(r, function (i, v) {
            $('#actions-modal #append-section .row').append('<div class="col-auto mb-3"><div class="btn btn-secondary">' + v.Name + ' <span class="badge badge-light">' + v.Type + '</span> <span class="badge badge-light">' + v.Status + '</span></div></div>');
        });
    }, 'json').then(function () {
        preloader();
        $('#actions-modal').modal('show');
    });
}