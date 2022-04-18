function getEdit(url, id) {
    preloader();
    $.get(url, { 'id': id }, function (r) {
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

function getUsersInRole(url, id) {
    preloader();
    $.get(url, { 'id': id }, function (r) {
        $('#edit-modal').html(r);
    }, 'html').then(function () {
        preloader();
        $('#edit-modal').modal('show');
    });
}

function removeFromRole(t) {
    var userId = $(t).data('user-id');
    var roleId = $('#role-id').val();

    $('#remove-modal input[name=roleId]').val(roleId);
    $('#remove-modal input[name=userId]').val(userId);

    $('#remove-modal').modal('show');
}

function submitRemoveFromRole() {
    preloader();
    $('#remove-modal form').submit();
}