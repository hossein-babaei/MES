function getCreate() {
    preloader();
    $.get('/Report/CreateSystemReportConnection', { }, function (r) {
        $('#create-modal').html(r);
    }, 'html').then(function () {
        preloader();
        parseValidator('#create-form');
        $('#create-modal').modal('show');
    });
}

function getEdit(id) {
    preloader();
    $.get('/Report/EditSystemReportConnection', { 'id': id }, function (r) {
        $('#edit-modal').html(r);
    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        $('#edit-modal').modal('show');
    });
}

function testConnectionString(databaseType, connectionString) {
    preloader();
    $.post('/Report/TestConnctionString', { 'databaseType': databaseType, 'connectionString': connectionString }, function (r) {
        alert(r);
    }, 'json').then(function () {
        preloader();
    });
}

function showTestButtonOnForm(tag) {
    let tagLength = $(tag).val().length;
    if (tagLength > 5) {
        if ($('#test-btn').length == 0) {
            $(tag).parents('.modal-body').append(`<div class="mt-3"><button class="btn btn-primary btn-sm" id="test-btn" onclick="testConnectionStringForm(this)" type="button">${translate('Test Connection')}</button></div>`);
        }
    } else 
        $('#test-btn').remove();
}

function testConnectionStringForm(btn) {
    let form = $(btn).parent().parent().find('form');
    testConnectionString(form.find('#DatabaseType').val(), form.find('#ConnectionString').val());
}