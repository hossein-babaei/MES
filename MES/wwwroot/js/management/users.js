var grid;

function resetFilter() {
    $('form.k-filter-menu button[type="reset"]').trigger('click');
}

function onDataBound(arg) {
    localStorage['users-options'] = kendo.stringify(grid.getOptions());
}

$(document).ready(function () {
    grid = $('#UserManagement').data('kendoGrid');
    var options = JSON.parse(localStorage['users-options']);
    if (options) {
        var originalOptions = grid.getOptions();

        var registerDateTemplate = originalOptions.columns[3].template;
        options.columns[3].template = registerDateTemplate;

        var editTemplate = originalOptions.columns[4].template;
        options.columns[4].template = editTemplate;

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