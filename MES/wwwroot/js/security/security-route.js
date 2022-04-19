function updateRoutes(action) {
    preloader();
    window.location.href = action;
}

function getEdit(id) {
    preloader();
    $.get($('#edit-url').val(), { 'id': id }, function (r) {
        $('#edit-modal').html(r);
        $('.select2-single').select2(
            {
                width: '100%',
                
                dropdownParent: $('#edit-modal')
            }
        );
    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        $('#edit-modal').modal('show');
    });
}