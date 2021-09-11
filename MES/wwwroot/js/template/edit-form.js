function getCreate(action, parentId) {
    preloader();
    $.get(action, { 'id': parentId }, function (r) {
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
    $.get(action, { 'id': id, 'CacheId': $('input[name=CacheId]').val() }, function (r) {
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

function submitFormInModalAjax(btn) {
    const modalId = $(btn).parents('.modal').attr('id'),
        form = $(btn).parents('.modal-content').find('.modal-body form');

    let validation = form.valid();
    if (validation) {
        $.ajax({
            type: form.attr('method'),
            url: form.attr('action'),
            data: form.serialize(),
            dataType: 'json',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                console.log(r);

                if (r.status = 'success') {
                    notify(r.message, 'success');

                    refreshTable('#append .card-body table');

                    $(`#${modalId}`).modal('hide');
                }
               
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                preloader();
            }
        });
    }
        
}

$(document).ready(function () {
    $('body').data('search-source', 'cache');
});