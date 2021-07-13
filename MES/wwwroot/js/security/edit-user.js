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

function getUserRoles(id) {
    preloader();
    $.get($('#get-user-roles-url').val(), { 'id': id }, function (r) {
        $('#role-modal').html(r);
    }, 'html').then(function () {
        preloader();
        $('#role-modal').modal('show');
    });
}

function editUserRole(t) {
    var thisGrid = $('#UserRoles').data('kendoGrid');
    var tr = $(t).closest("tr");
    var data = thisGrid.dataItem(tr);
    var roleId = data.Id;
    var userId = $('#user-id').val();
    var value = $(t).is(':checked');

    preloader();
    $.post($('#change-user-role-url').val(), { 'userId': userId, 'roleId': roleId, 'value': value }, function (r) {
        notify(r.msg, r.status);
        if (r.status == 'error') {
            if (value)
                $(t).prop("checked", false);
            else
                $(t).prop("checked", true);
        }
    }, 'json').then(function () {
        preloader();
    });
}