function getCreate(action) {
    preloader();
    $.get(action, {}, function (r) {
        $('#create-modal').html(r);
        $('.select2-single').select2(
            {
                width: '100%',
                
                dropdownParent: $('#create-modal')
            }
        );
    }, 'html').then(function () {
        preloader();
        parseValidator('#create-form');
        $('#create-modal').modal('show');
    });
}
function getEdit(action, id) {
    preloader();
    $.get(action, { 'id': id }, function (r) {
        $('#edit-modal').html(r);
        $('.select2-single').select2(
            {
                width: '100%',
                
                dropdownParent: $('#edit-modal')
            }
        );
    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        $('#edit-modal').modal('show');
    });
}

$('#create-modal').on('hidden.bs.modal', function (event) {
    $('#create-modal').html('');
});

$('#edit-modal').on('hidden.bs.modal', function (event) {
    $('#edit-modal').html('');
});


function updateResources() {
    preloader();
    $('#update-resoureces-form').submit();
}

function updateTranslateKeys() {
    preloader();
    $('#update-translate-form').submit();
}

$('#general-translation').submit(function () {
    return false;
});

function searchAnnotation(btn) {
    const firstState = $(btn).html();
    var value = $('#general-translation input[name=keyword]').val();

    if ($.trim(value) == '') {
        notify('Please enter keyword...', 'error');
    } else {
        $.ajax({
            type: 'POST',
            url: $('#general-translation').attr('action'),
            data: $('#general-translation').serialize(),
            dataType: 'json',
            beforeSend: function () {
                preloader();
                $(btn).attr('disabled', true).html('<span class="spinner-grow spinner-grow-sm" role="status" aria-hidden="true"></span>');
            },
            success: function (r) {
                if (r.length == 0) {
                    notify($('#general-translation #null-msg').val(), 'error');
                } else {
                    var modal = $('#group-translation-modal');
                    modal.find('#append-result').html('');

                    //$.each(r.data, function (i, v) {
                    //    modal.find('#append-result').append('<li class="list-group-item">' + v.key + ' <strong>==</strong> ' + v.value + ' <strong>On</strong> ' + v.language + ' <strong>| Model:</strong> ' + v.model + '</li>');
                    //});
                    //modal.find('input[name=keyword]').val(r.keyword);
                    //modal.find('input[name=languageId]').val(r.languageId);

                    var idArray = [];
                    $.each(r, function (i, v) {
                        idArray.push(v.Id);
                        modal.find('#append-result').append('<li class="list-group-item">' + v.Key + ' <strong>==</strong> ' + v.Value + ' <strong>On</strong> ' + v.Language + ' <strong>| Model:</strong> ' + v.Model + '</li>');
                    });
                    modal.find('#ids').val(idArray);
                    $('#op-modal').modal('hide');
                    modal.modal('show');
                }
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                preloader();
                $(btn).attr('disabled', false).html(firstState);
            }
        });
    }

}

function submitGroupTranslate() {
    var form = $('#submit-general-translation');
    if (form.find('input[name="newTranslate"]').val() == '') {
        notify('Please enter keyword...', 'error');
    } else {
        preloader();
        form.submit();
    }
}

$('#group-translation-modal').on('hidden.bs.modal', function (event) {
    $('#op-modal').modal('show');
});

$('#op-modal').on('hidden.bs.modal', function (event) {
    $('#op-modal input[name=keyword]').val('');
});

//function addSearchCondition() {
//    var modal = $('#search-modal');
//    var forms = modal.find('form');
//    var lastForm = forms[forms.length - 1];
//    var lastKeyword = $(lastForm).find('input[name=Keyword]').val();
//    if ($.trim(lastKeyword) == '') {
//        $(lastForm).find('input[name=Keyword]').focus();
//        notify('The last keyword is null.', 'error');
//    } else {
//        var template = $('#new-condition').html();
//        modal.find('.modal-body').append(template);
//    }
//}

//function deleteFormRow(tag) {
//    $(tag).parents('.new-row').remove();
//}

//function submitSearch() {
//    var forms = $('#search-modal form');
//    var lastForm = forms[forms.length - 1];
//    var lastKeyword = $(lastForm).find('input[name=Keyword]').val();
//    //if ($.trim(lastKeyword) == '') {
//    //    $(lastForm).find('input[name=Keyword]').focus();
//    //    notify('The keyword is null.', 'error');
//    //} else {
//    var dataList = [];
//    $.each(forms, function (i, v) {
//        var data = $(v).serialize();
//        dataList.push(data);
//    }
//    );

//    $.ajax({
//        type: 'POST',
//        url: '/settings/SearchTranslate',
//        data: {
//            'input': dataList,
//            'languageId': $('#search-modal select[name=languageId]').val(),
//            'translateType': $('#search-modal select[name=translateType]').val()
//        },
//        dataType: 'html',
//        beforeSend: function () {
//            preloader();
//        },
//        success: function (r) {
//            $('#append').html(r);
//            $('#search-modal').modal('hide');
//        },
//        error: function (e) {
//            notify(e.responseText, 'error');
//        },
//        complete: function () {
//            preloader();
//        }
//    });
//    //}
//}

//function changeSearchPageSize(tag) {
//    var dataList = [];
//    $.each($('#search-modal form'), function (i, v) {
//        var data = $(v).serialize();
//        dataList.push(data);
//    });

//    $.ajax({
//        type: 'POST',
//        url: '/settings/SearchTranslate',
//        data: {
//            'p': $(tag).data('page'),
//            'size': $(tag).val(),
//            'input': dataList,
//            'languageId': $(tag).data('language-id'),
//            'translateType': $(tag).data('translate-type')
//        },
//        dataType: 'html',
//        beforeSend: function () {
//            preloader();
//        },
//        success: function (r) {
//            $('#append').html(r);
//            $('#search-modal').modal('hide');
//            goUp();
//        },
//        error: function (e) {
//            notify(e.responseText, 'error');
//        },
//        complete: function () {
//            preloader();
//        }
//    });
//}

//disable & key
$(document).keydown(function (event) {
    if (event.keyCode == 38) {
        return false;
    }
});