$('body').data('search-source', 'cache');
let activeModalId = '', activeDynamicModalCounter = 0;

function changeValues(tag) {
    var languageDetail = $(tag).val().split('|');
    var form = $(tag).parents('form');
    form.find('#Name').val(languageDetail[0]);
    form.find('#DisplayName').val(languageDetail[1]);
    form.find('#NativeName').val(languageDetail[2]);
    form.find('#LanguageShortName').val(languageDetail[3]);
    form.find('#RegionShortName').val(languageDetail[4]);
}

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

        if (activeDynamicModalCounter > 0) {
            activeModalId = `#dynamic-modal${activeDynamicModalCounter}`;

            //handle search and sort and cache
            currentTableId = $(`${activeModalId} table.sortable`).attr('id');
            tableCacheHandler();
        } else {
            currentTableId = $('table.sortable').attr('id');
            tableCacheHandler();
        }
    });

    $(activeModalId).on('show.bs.modal', function (event) {

        $(this).css('z-index', zIndex);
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
        //handle select2
        if ($(`${activeModalId} .select2-single`).length > 0) {
            $(`${activeModalId} .select2-single`).select2(
                {
                    width: '100%',
                    theme: 'bootstrap',
                    dropdownParent: $(activeModalId)
                }
            );
        }

        //handle search and sort and cache
        if ($(`${activeModalId} table.sortable`).length > 0) {
            currentTableId = $(`${activeModalId} table.sortable`).attr('id');
            tableCacheHandler();
        }

    }, 'html').then(function () {
        preloader();
        parseValidator(activeModalId);
        setModalEvents();
        $(activeModalId).modal('show');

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

        //handle search and sort and cache
        if ($(`${activeModalId} table.sortable`).length > 0) {
            currentTableId = $(`${activeModalId} table.sortable`).attr('id');
            tableCacheHandler();
        }

    }, 'html').then(function () {

        CKEDITOR.replace('Content', {
            customConfig: '/lib/ckeditor/Config.js'
        });
        preloader();
        parseValidator(activeModalId);
        setModalEvents();
        $(activeModalId).modal('show');
    });
}

function getEdit(action, id) {

    proccessNewModal();

    preloader();
    $.get(action, { 'rowId': id, 'cacheId': $('input[name=cacheId]').val() }, function (r) {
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

        //handle search and sort and cache
        if ($(`${activeModalId} table.sortable`).length > 0) {
            currentTableId = $(`${activeModalId} table.sortable`).attr('id');
            tableCacheHandler();
        }

    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        setModalEvents();
        $(activeModalId).modal('show');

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

        //handle search and sort and cache
        if ($(`${activeModalId} table.sortable`).length > 0) {
            currentTableId = $(`${activeModalId} table.sortable`).attr('id');
            tableCacheHandler();
        }
    }, 'html').then(function () {

        CKEDITOR.replace('Content', {
            customConfig: '/lib/ckeditor/Config.js'
        });
        preloader();
        parseValidator(activeModalId);
        setModalEvents();
        $(activeModalId).modal('show');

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