//result array used to store object of SystemFunction information after recieved from formChangeHandler function
let resultArray = [];

function formatIcon(icon) {
    if (!icon.id) {
        return icon.text;
    }

    var baseUrl = '/img/navigation-map';
    var $icon = $(
        '<div class="text-center"><img src="' + baseUrl + '/' + icon.text + '" class="svg" width="30" height="30" /></div>'
    );
    return $icon;
}

function formatIconSelect(icon) {
    if (!icon.id) {
        return icon.text;
    }

    var baseUrl = '/img/navigation-map';
    var $icon = $(
        '<span><img src="' + baseUrl + '/' + icon.text + '" class="svg" width="20" height="20" /></span>'
    );
    return $icon;
};

function getEdit(id) {
    preloader();
    $.get($('#edit-url').val(), { 'id': id }, function (r) {
        $('#edit-modal').html(r);

        $('.select2-icon').select2(
            {
                templateSelection: formatIconSelect,
                templateResult: formatIcon,
                width: '100%',
                theme: 'bootstrap',
                dropdownParent: $('#edit-modal')
            }
        );
        $('.select2-single').select2(
            {
                width: '100%',
                theme: 'bootstrap',
                dropdownParent: $('#edit-modal')
            }
        );

        var navigationMapType = $('#edit-modal #Type').val();
        formChangeHandler(null, 'edit-modal', navigationMapType);

    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        $('#edit-modal').modal('show');
    });
}

function getCreate(parentId) {
    preloader();
    $.get($('#create-url').val(), { 'parentId': parentId, 'typeRowId': $('#type-row-id').val() }, function (r) {
        $('#create-modal').html(r);
        $('.select2-icon').select2(
            {
                templateSelection: formatIconSelect,
                templateResult: formatIcon,
                width: '100%',
                theme: 'bootstrap',
                dropdownParent: $('#create-modal')
            }
        );
        $('.select2-single').select2(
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

//fires when function id is changed in create or edit form
//it takes select element as input and extract the function id from selected element
function functionIdChanged(t) {
    var id = $(t).val();
    var selectedFunctionUrl = resultArray.find(a => a.id == id).url;
    if (selectedFunctionUrl == null)
        selectedFunctionUrl = '#';

    $('#append-row #Url').val(selectedFunctionUrl);

    var selectedFunctionRouteType = resultArray.find(a => a.id == id).type;
    $('#append-row #FunctionRouteType').val(selectedFunctionRouteType).data('func-id', id);

    var selectedFunctionRouteRowId = resultArray.find(a => a.id == id).routeRowId;
    $('#append-row #FunctionRouteRowId').val(selectedFunctionRouteRowId);
}

//fires when function route type is changed in create or edit form and it takes url of function system route
function changeFunctionRouteType(t) {
    var type = $(t).val();
    preloader();
    $.post($('#get-functions-route-url').val(), { 'id': $(t).data('func-id'), 'type': type }, function (r) {
        if (r.status == 'error')
            notify(r.msg, r.status);
        else {
            $('#append-row #Url').val(r.url);
            $('#append-row #FunctionRouteRowId').val(r.rowId);
        }
    }, 'json').then(function () {
        preloader();
    });
}

//Navigation map type change handler in create or edit forms

//t: this is caller select tag (value of t is null when called from edit function)
//modal: modal id without #
//inputType: NavigationMapType as byte (value of inputType is null when called from create function)
function formChangeHandler(t, modal, inputType) {
    var type;
    if (inputType != null) {
        var type = inputType;
    } else {
        var type = $(t).val();
    }

    if (type == NavigationMapTypes.folder) {
        $('#append-row').html('');
    } else if (type == NavigationMapTypes.url) {
        $('#append-row').html($('#' + modal + ' #url-input').html());
        $('#' + modal + ' #Url').val('#');
    } else {
        preloader();
        $.get($('#get-functions-url').val(), {}, function (r) {
            var firstUrl = '#';
            var firstUrlType = '0';
            var firstUrlRowId = '';
            var firstFunctionId = '';
            var options = '';

            //used in edit form
            var functionId = 0;
            if (inputType != null) {
                functionId = $('#' + modal + ' #function-id').val();
            }

            //clear resultArray from old values
            resultArray = [];
            $.each(r, function (i, v) {

                //inputType not null means we are in edit form
                if (inputType != null) {
                    if ($.trim(v.Url) == '') {
                        //function id equals to zero if is not set
                        if (functionId > 0) {
                            firstFunctionId = functionId;
                            if (functionId == v.Id)
                                options += '<option selected="selected" value="' + v.Id + '">' + '(' + v.Id + ') ' + v.Name + ' - ' + v.Code + '</option>';
                            else
                                options += '<option value="' + v.Id + '">' + '(' + v.Id + ') ' + v.Name + ' - ' + v.Code + '</option>';

                            //getting initial values from edit form
                            firstUrl = $('#edit-route-url').val();
                            firstUrlType = $('#edit-route-type').val();
                            firstUrlRowId = $('#function-route-row-id').val();

                        } else {
                            firstFunctionId = v.Id;
                            options += '<option value="' + v.Id + '">' + '(' + v.Id + ') ' + v.Name + ' - ' + v.Code + '</option>';

                        }

                        resultArray.push({ 'id': v.Id, 'url': v.Url, 'type': 0, 'routeRowId': '' });
                    } else {
                        var fArr = v.Url.split('|');
                        if (functionId > 0) {
                            firstFunctionId = functionId;
                            if (functionId == v.Id)
                                options += '<option selected="selected" value="' + v.Id + '">' + '(' + v.Id + ') ' + v.Name + ' - ' + v.Code + ' {' + fArr[0] + '}</option>';
                            else
                                options += '<option value="' + v.Id + '">' + '(' + v.Id + ') ' + v.Name + ' - ' + v.Code + ' {' + fArr[0] + '}</option>';

                            firstUrl = $('#edit-route-url').val();
                            firstUrlType = $('#edit-route-type').val();
                            firstUrlRowId = $('#function-route-row-id').val();

                        } else {
                            firstFunctionId = v.Id;
                            options += '<option value="' + v.Id + '">' + '(' + v.Id + ') ' + v.Name + ' - ' + v.Code + ' {' + fArr[0] + '}</option>';

                            if (i == 0) {
                                firstUrl = fArr[0];
                                firstUrlType = fArr[1];
                                firstUrlRowId = fArr[2];
                            }
                        }

                        resultArray.push({ 'id': v.Id, 'url': fArr[0], 'type': fArr[1], 'routeRowId': fArr[2] });
                    }
                } else {
                    if (i == 0)
                        firstFunctionId = v.Id;

                    if ($.trim(v.Url) == '') {
                        options += '<option value="' + v.Id + '">' + '(' + v.Id + ') ' + v.Name + ' - ' + v.Code + '</option>';
                        resultArray.push({ 'id': v.Id, 'url': v.Url, 'type': 0, 'routeRowId': '' });
                    } else {
                        var fArr = v.Url.split('|');
                        options += '<option value="' + v.Id + '">' + '(' + v.Id + ') ' + v.Name + ' - ' + v.Code + ' {' + fArr[0] + '}</option>';

                        if (i == 0) {
                            firstUrl = fArr[0];
                            firstUrlType = fArr[1];
                            firstUrlRowId = fArr[2];
                        }

                        resultArray.push({ 'id': v.Id, 'url': fArr[0], 'type': fArr[1], 'routeRowId': fArr[2] });
                    }
                }

            }, 'json');

            $('#' + modal + ' #append-row').html('<div class="row"><div class="col-12 form-group">' + $('#' + modal + ' #functions-label').html() + '<select name="FunctionId" onchange="functionIdChanged(this)" class="form-control select2-single">' + options + '</select></div><div class="col-12 col-md-6 form-group">' + $('#' + modal + ' #route-type-tag').html() + '</div><div class="col-12 col-md-6 form-group">' + $('#' + modal + ' #url-input').html() + '</div><div class="col-12 form-group">' + $('#' + modal + ' #function-query-string-input').html() + '</div><div class="col-12 form-group">' + $('#' + modal + ' #query-string-hint').html() + '</div></div>');
            $('#' + modal + ' #append-row #Url').val(firstUrl).attr('readonly', true);
            $('#' + modal + ' #append-row #FunctionRouteType').val(firstUrlType).data('func-id', firstFunctionId);
            $('#' + modal + ' #append-row #FunctionRouteRowId').val(firstUrlRowId);

            $('#' + modal + ' #append-row .select2-single').select2(
                {
                    width: '100%',
                    theme: 'bootstrap',
                    dropdownParent: $('#' + modal)
                }
            );
        }, 'json').then(function () {
            preloader();
        });
    }
}

//this will remove content from modals on hidden event. this prevent conflict between elements naming
$('#create-modal').on('hidden.bs.modal', function (event) {
    console.log('create modal is hidden');
    $('#create-modal').html('');
});

$('#edit-modal').on('hidden.bs.modal', function (event) {
    console.log('edit modal is hidden');
    $('#edit-modal').html('');
});

//function typeEditor(container, options) {
//    var id = options.model.Id;
//    var value = options.model.Type;
//    var template = '<select id="select-' + id + '" name="' + options.field + '">' +
//        '<option value="@((byte)NavigationMapTypes.Url)">@Localizer["Url"]</option>' +
//        '<option value="@((byte)NavigationMapTypes.Folder)">@Localizer["Folder"]</option>' +
//        '<option value="@((byte)NavigationMapTypes.Function)">@Localizer["Function"]</option>' +
//        '</select>';
//    $(template).appendTo(container);
//    $('select-' + id + ' option[value="' + value + '"]').attr("selected", "selected");
//}

//function textEditor(container, options) {
//    $('<input type="text" name="' + options.field + '"/>')
//        .appendTo(container);
//}