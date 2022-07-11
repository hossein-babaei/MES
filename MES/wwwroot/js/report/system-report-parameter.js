function getCreate() {
    preloader();
    $.get('/Report/CreateSystemReportParameter', {}, function (r) {
        $('#create-modal').html(r);
    }, 'html').then(function () {
        preloader();
        parseValidator('#create-form');
        $('#create-modal').modal('show');
    });
}

function getEdit(id) {
    preloader();
    $.get('/Report/EditSystemReportParameter', { 'id': id }, function (r) {
        $('#edit-modal').html(r);
    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');

        let parameterType = $('#edit-form #ParameterType');
        if (parameterType.val() == parameterType.data('list-type')) 
            formParameterTypeHandler('#edit-form #list-select', parameterType.data('Id'));

        $('#edit-modal').modal('show');
    });
}

async function createFormParameterHandler(selectTag) {
    let selectedValue = $(selectTag).val(),
        listType = $(selectTag).data('list-type');

    if (selectedValue == listType)
        await formParameterTypeHandler('#create-form #list-select', null);
    else
        $('#create-form #list-select').html('');
}

async function editFormParameterHandler(selectTag) {
    let selectedValue = $(selectTag).val(),
        listType = $(selectTag).data('list-type');

    if (selectedValue == listType)
        await formParameterTypeHandler('#edit-form #list-select', $(selectTag).data('Id'));
    else
        $('#edit-form #list-select').html('');
}

function formParameterTypeHandler(selector, selectedId) {
    $.ajax({
        type: 'POST',
        url: '/Report/GetReportListParameterDetailPartial',
        data: { 'selected': selectedId },
        dataType: 'html',
        beforeSend: function () {
            blockUserAction();
        },
        success: function (r) {
            $(selector).html(r);
            $(selector + ' select').select2({ width: '100%' });
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            blockUserAction();
        }
    });
}