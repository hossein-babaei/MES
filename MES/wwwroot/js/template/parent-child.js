$('body').data('search-source', 'cache');
let activeModalId = '', activeDynamicModalCounter = 0;

function proccessNewModal() {
    activeDynamicModalCounter++;
    activeModalId = `dynamic-modal${activeDynamicModalCounter}`;

    $('body').append('<div class="modal" id="' + activeModalId + '" tabindex="-1" role="dialog" data-backdrop="static" aria-hidden="true"></div>');
    activeModalId = '#' + activeModalId;
}

function setModalEvents() {
    $(activeModalId).on('hidden.bs.modal', function (event) {
        activeDynamicModalCounter--;
        zIndex--;
        $(activeModalId).remove();

        if (activeDynamicModalCounter > 0)
            activeModalId = `#dynamic-modal${activeDynamicModalCounter}`;
    });

    $(activeModalId).on('show.bs.modal', function (event) {

        $(activeModalId).css('z-index', zIndex);
        zIndex++;

        // set top and (right or left based on the current language) of modal
        let currentTop = parseInt($(activeModalId).css('top'));
        $(activeModalId).css('top', (currentTop + 30) * (activeDynamicModalCounter - 1));
        if (isRtl == 0) {
            let currentLeft = parseInt($(activeModalId).css('left'));
            $(activeModalId).css('left', (currentLeft + 30) * (activeDynamicModalCounter - 1));
        } else {
            let currentRight = parseInt($(activeModalId).css('right'));
            $(activeModalId).css('right', (currentRight + 30) * (activeDynamicModalCounter - 1));
        }

    });
}

function getCreate(action, cacheId) {
    preloader();
    $.get(action, { 'cacheId': cacheId }, function (r) {
        proccessNewModal();

        $(activeModalId).html(r);
        if ($(`${activeModalId} .select2-single`).length > 0) {
            $(`${activeModalId} .select2-single`).select2(
                {
                    width: '100%',
                    theme: 'bootstrap',
                    dropdownParent: $(activeModalId)
                }
            );
        }
    }, 'html').then(function () {
        preloader();
        parseValidator(activeModalId);
        $(activeModalId).modal('show');

        setModalEvents();
    });
}

function getSystemHelpCreate(action, cacheId, translateRowId) {

    proccessNewModal();

    preloader();
    $.get(action, { 'cacheId': cacheId, 'translateRowId': translateRowId }, function (r) {
        $(activeModalId).html(r);
        if ($(`${activeModalId} .select2-single`).length > 0) {
            $(`${activeModalId} .select2-single`).select2(
                {
                    width: '100%',
                    theme: 'bootstrap',
                    dropdownParent: $(activeModalId)
                }
            );
        }
    }, 'html').then(function () {

        CKEDITOR.replace('Content', {
            customConfig: '/lib/ckeditor/Config.js'
        });
        preloader();
        parseValidator(activeModalId);
        $(activeModalId).modal('show');

        setModalEvents();
    });
}

function getEdit(action, id) {

    proccessNewModal();

    preloader();
    $.get(action, { 'id': id, 'cacheId': $('input[name=CacheId]').val() }, function (r) {
        $(activeModalId).html(r);
        if ($(`${activeModalId} .select2-single`).length > 0) {
            $(`${activeModalId} .select2-single`).select2(
                {
                    width: '100%',
                    theme: 'bootstrap',
                    dropdownParent: $(activeModalId)
                }
            );
        }
    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        $(activeModalId).modal('show');

        setModalEvents();
    });
}

function getSystemHelpEdit(action, rowId, cacheId) {
    proccessNewModal();

    preloader();
    $.get(action, { 'cacheId': cacheId, 'rowId': rowId }, function (r) {
        $(activeModalId).html(r);
        if ($(`${activeModalId} .select2-single`).length > 0) {
            $(`${activeModalId} .select2-single`).select2(
                {
                    width: '100%',
                    theme: 'bootstrap',
                    dropdownParent: $(activeModalId)
                }
            );
        }
    }, 'html').then(function () {

        CKEDITOR.replace('Content', {
            customConfig: '/lib/ckeditor/Config.js'
        });
        preloader();
        parseValidator(activeModalId);
        $(activeModalId).modal('show');

        setModalEvents();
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

function submitSystemHelp(btn) {
    const modalId = $(btn).parents('.modal').attr('id'),
        form = $(btn).parents('.modal-content').find('.modal-body form');

    data = form.serialize();
    data += '&Content=' + CKEDITOR.instances['Content'].getData();

    $.ajax({
        type: form.attr('method'),
        url: form.attr('action'),
        data: data,
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $('#system-help-list-conteiner').html(r);
            $(`#${modalId}`).modal('hide');

        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });

}

//function getHelpHistory(action, rowId, cacheId) {
//    proccessNewModal();

//    preloader();
//    $.post(action, { 'translateRowId': rowId, 'cacheId': cacheId }, function (r) {
//        $(activeModalId).html(r);
//    }, 'html').then(function () {
//        $(activeModalId).modal('show');
//        preloader();

//        setModalEvents();
//    });
//}