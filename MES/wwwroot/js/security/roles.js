var grid;
var storageName = 'role-manager-grid-options';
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
    grid = $("#RoleManager").data("kendoGrid");
    var options = JSON.parse(localStorage[storageName]);
    if (options) {
        var originalOptions = grid.getOptions();

        options.columns[1].template = originalOptions.columns[1].template;
        options.columns[2].template = originalOptions.columns[2].template;

        grid.setOptions(options);
    }

});

function getEdit(t) {
    preloader();
    var id = $(t).data('id');
    $.get($('#edit-url').val(), { 'id': id }, function (r) {
        $('#edit-modal').html(r);
        $('.select2-single').select2(
            {
                width: '100%',
                theme: 'bootstrap',
                dropdownParent: $('#edit-modal')
            }
        );
    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        $('#edit-modal').modal('show');
    });
}

function getUsersInRole(t) {
    var roleId = $(t).data('id');
    preloader();
    $.get($('#users-in-role-url').val(), { 'id': roleId }, function (r) {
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