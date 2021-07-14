var grid;
var storageName = 'users-options';
var kendoReqCounter = 1;

function onKendoReqStart(arg) {
    if (kendoReqCounter == 1 && localStorage[storageName] != undefined) {
        kendoReqCounter++;
        arg.preventDefault();
        return false;
    }
}

function resetFilter() {
    $('form.k-filter-menu button[type="reset"]').trigger('click');
}

function onDataBound(arg) {
    localStorage[storageName] = kendo.stringify(grid.getOptions());
}

$(document).ready(function () {
    grid = $('#UserManagement').data('kendoGrid');
    var options = JSON.parse(localStorage[storageName]);
    if (options) {
        var originalOptions = grid.getOptions();

        var registerDateTemplate = originalOptions.columns[3].template;
        options.columns[3].template = registerDateTemplate;

        var resetTemplate = originalOptions.columns[4].template;
        options.columns[4].template = resetTemplate;

        var editTemplate = originalOptions.columns[5].template;
        options.columns[5].template = editTemplate;

        grid.setOptions(options);
    }

});

function getCreate(action) {
    preloader();
    $.get(action, {}, function (r) {
        $('#create-modal').html(r);
        $('.select2-multiple').select2(
            {
                width: '100%',
                theme: 'bootstrap',
                dropdownParent: $('#create-modal')
            }
        );
    }, 'html').then(function () {
        preloader();
        parseValidator('#create-form');
        $('#create-modal').modal('show');
    });
}

function submitUser() {
    var form = $('#create-form');
    var roles = form.find('#RoleName').val();
    if (roles.length == 0) {
        notify($('#create-user-role-message').val(), 'error');
        form.find('#RoleName').focus();
    } else {
        if (form.valid() == true) {
            preloader();
            form.submit();
        }
    }
}

function resetPassword(tag) {
    var userId = $(tag).data('id');
    $('#reset-form input').val(userId);
    $('#reset-modal').modal('show');
}

function submitReset() {
    var userId = $('#reset-form input').val();
    $.ajax({
        type: 'POST',
        url: $('#reset-form').prop('action'),
        data: { 'id': userId },
        dataType: 'json',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            notify(r.msg, r.status);
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
            $('#reset-modal').modal('hide');
        }
    });
}

function getUserRoles(t) {
    var userId = $(t).data('id');
    preloader();
    $.get($('#get-user-roles-url').val(), { 'id': userId }, function (r) {
        $('#create-modal').html(r);
    }, 'html').then(function () {
        preloader();
        $('#create-modal').modal('show');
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