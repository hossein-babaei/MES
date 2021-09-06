function getCreate(action) {
    preloader();
    $.get(action, {}, function (r) {
        $('#create-modal').html(r);
        if ($('#create-modal .select2-single').length > 0) {
            $('#create-modal .select2-single').select2(
                {
                    width: '100%',
                    theme: 'bootstrap',
                    dropdownParent: $('#create-modal')
                }
            );
        }
    }, 'html').then(function () {
        preloader();
        parseValidator('#create-form');
        $('#create-modal').modal('show');
    });
}

function getEdit(action, id) {
    preloader();
    $.get(action, { 'id': id }, function (r) {
        $('#edit-modal').html(r);
        if ($('#edit-modal .select2-single').length > 0) {
            $('#edit-modal .select2-single').select2(
                {
                    width: '100%',
                    theme: 'bootstrap',
                    dropdownParent: $('#edit-modal')
                }
            );
        }
    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        $('#edit-modal').modal('show');
    });
}