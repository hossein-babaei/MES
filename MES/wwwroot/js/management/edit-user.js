function change(tag) {
    preloader();
    var val = $(tag).prop('checked');
    var roleName = $(tag).prop('name');
    var userId = $('#edit-form #Id').val();

    $.post($('#edit-user-role-url').val(), { 'userId': userId, 'roleName': roleName, 'Value': val }, function (msg) {
        if (msg == true) {
            notify($('#edit-user-role-success').val(), 'success');
        } else {
            notify($('#edit-user-role-failed').val(), 'error');
        }
    }, 'json').then(function () {
        preloader();
    });
}