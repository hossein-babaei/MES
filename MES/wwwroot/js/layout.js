const deleteForm = $('#delete-form'), culture = $('#current-language').val(), isRtl = $('#is-rtl').val(), sendButton = $('#ticket-send-btn'), roomId = $('#room-id').val(), url = window.location.href;

var fYear = new Intl.DateTimeFormat(culture, { year: 'numeric' });
var fMonth = new Intl.DateTimeFormat(culture, { month: '2-digit' });
var fDay = new Intl.DateTimeFormat(culture, { day: '2-digit' });
var fTime = new Intl.DateTimeFormat(culture, {
    hour: '2-digit',
    minute: '2-digit',
    second: '2-digit',
    hour12: false
});
var fTimeSimple = new Intl.DateTimeFormat(culture, {
    hour: '2-digit',
    minute: '2-digit',
    hour12: false
});

function preloader() {
    $('#preloader').fadeToggle();
}
function parseValidator(t) {
    $(t).data('validator', null);
    $.validator.unobtrusive.parse($(t));
}
function goUp() {
    $('html, body').animate({
        scrollTop: 0
    }, 500);
}
function submitGeneral(form) {
    if ($(form).data('valid') == 1) {
        if ($(form).valid() == true) {
            preloader();
            $(form).submit();
        }
    }
}
function changePageSize(tag) {
    var url = $(tag).data('action') + '?p=' + $(tag).data('page') + '&size=' + $(tag).val();
    window.location.href = url;
}
function notify(msg, type) {
    toastr.options = {
        "closeButton": true,
        "progressBar": true,
        "timeOut": "8000",
        "positionClass": "toast-bottom-right"
    }
    if (type == 'error') {
        toastr.error(msg);
    } else {
        toastr.success(msg);
    }
}
function remove(action, id) {
    deleteForm.attr('action', action);
    deleteForm.find('input[name=id]').val(id);
    $('#delete-modal').modal('show');
}
function submitRemove() {
    preloader();
    deleteForm.submit();
}
//make bootstrap modal draggable by jquery.ui
$('.modal-dialog').draggable({
    'handle': '.modal-header'
});
//reset bootstrap modal position globally after hidden
$(document).on('hidden.bs.modal', function () {
    if (!($('.modal.in').length)) {
        $('.modal-dialog').css({
            top: 0,
            left: 0
        });
    }

});
$(document).on('shown.bs.modal', function () {
    $('.modal-dialog').draggable({
        'handle': '.modal-header'
    });
});

function changeSidebarShow() {
    var cookie = Cookies.get('SidebarShow');
    if (cookie == "1") {
        Cookies.set('SidebarShow', '0', { sameSite: 'strict', expires: 365 });
    } else {
        Cookies.set('SidebarShow', '1', { sameSite: 'strict', expires: 365 });
    }
}

function sidebarMinimizer() {
    var cookie = Cookies.get('SidebarMinimized');
    if (cookie == "1") {
        Cookies.set('SidebarMinimized', '0', { sameSite: 'strict', expires: 365 });
    } else {
        Cookies.set('SidebarMinimized', '1', { sameSite: 'strict', expires: 365 });
    }
}


function error_handler(e) {
    if (e.errors) {
        var message = "Errors:\n";
        $.each(e.errors, function (key, value) {
            if ('errors' in value) {
                $.each(value.errors, function () {
                    message += this + "\n";
                });
            }
        });
        alert(message);
    }
}

function templateCell(data) {
    var template = "";
    if (data.dirtyFields.Category) {
        template += "<span class='k-dirty'></span>"
    }
    template += data.Category.CategoryName;
    return template;
}

// Prevent sorting when new record without Product Name is added
function onSort(e) {
    var gridData = e.sender.dataSource.data()
    gridData.forEach(function (element) {
        if (!element.ProductName) {
            e.preventDefault()
        }
    });
}

$('nav.sidebar-nav').on('submit', '#nav-search > form', function (e) {
    e.preventDefault();
    var appendTag = $(this).parents('.nav');
    const formHtml = '<li id="nav-search" class="nav-item">' + $(this).parent().html() + '</li>';
    var keyword = $(this).find('input').val();
    var action = $(this).attr('action');
    $.ajax({
        type: 'POST',
        url: action,
        data: { 'keyword': keyword },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            if ($.trim(keyword) != '') {
                appendTag.html(formHtml);
                $('#nav-search > form input').val(keyword);
                appendTag.append(r);
            } else {
                appendTag.html(r);
            }

            $('img.svg').each(function () {
                imgToSvg(this);
            });
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
});

function resetNavbarSearch() {
    var form = $('#nav-search > form');
    if ($.trim(form.find('input').val()) == '') {
        return false;
    }
    var appendTag = form.parents('nav.sidebar-nav');
    $.ajax({
        type: 'POST',
        url: form.attr('action'),
        data: { 'keyword': '' },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            appendTag.html(r);

            $('img.svg').each(function () {
                imgToSvg(this);
            });
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
}

$('#message-drop-toggle').on('click', function (e) {
    e.preventDefault();
    var menu = $('#message-dropdown-menu');

    if (menu.hasClass('loaded')) {
        menu.toggle();
        menu.removeClass('loaded');
    } else {
        $.ajax({
            type: 'POST',
            url: $(this).data('url'),
            data: {},
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                menu.html(r);
                menu.toggle();
                menu.addClass('loaded');
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                preloader();
            }
        });
    }
});

function redirectToFunction() {
    var code = $('#redirect-to-function input').val();
    if ($.trim(code) != '') {
        preloader();
        $('#redirect-to-function form').submit();
    } else {
        $('#redirect-to-function input').focus();
    }
}

//remove item from array
//usage: arr = arrayRemove(arr, item);
function arrayRemove(arr, value) {
    return arr.filter(function (ele) {
        return ele != value;
    });
}

// Replace all SVG images with inline SVG
function imgToSvg(tag) {
    var $img = $(tag);
    var imgID = $img.attr('id');
    var imgClass = $img.attr('class');
    var imgURL = $img.data('src');
    var imgWidth = $img.attr('width');
    var imgHeight = $img.attr('height');

    jQuery.get(imgURL, function (data) {
        // Get the SVG tag, ignore the rest
        var $svg = $(data).find('svg');

        // Add replaced image's ID to the new SVG
        if (typeof imgID !== 'undefined') {
            $svg = $svg.attr('id', imgID);
        }
        // Add replaced image's classes to the new SVG
        if (typeof imgClass !== 'undefined') {
            $svg = $svg.attr('class', imgClass + ' replaced-svg');
        }

        // Remove any invalid XML tags as per http://validator.w3.org
        $svg = $svg.removeAttr('xmlns:a');

        if (imgWidth !== undefined) {
            $svg = $svg.attr('width', imgWidth);
        }
        if (imgHeight !== undefined) {
            $svg = $svg.attr('height', imgHeight);
        }

        // Replace image with new SVG
        $img.replaceWith($svg);

    }, 'xml');
}

$('img.svg').each(function () {
    imgToSvg(this);
});

function standardSearch(url, modalId) {
    if ($.trim(url) == '' || $.trim(modalId) == '')
        return false;

    let path = window.location.pathname.split('/');

    $.ajax({
        type: 'POST',
        url: url,
        data: { 'action': path[2] },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $(modalId).html(r);

            //handling datepicker
            let calType = 'persian';
            let initialValType = 'persian';
            if (isRtl == 0) {
                calType = 'gregorian';
                initialValType = 'gregorian';
            }

            var datePicker = $(modalId).find('.date-picker');
            var dateTimePicker = $(modalId).find('.datetime-picker');

            if (datePicker.length > 0) {
                datePicker.persianDatepicker({
                    calendarType: calType,
                    initialValueType: initialValType,
                    initialValue: true,
                    autoClose: true,
                    minDate: new persianDate().unix() * 1000,
                    timePicker: {
                        enabled: false
                    },
                    format: 'YYYY/MM/DD',
                    position: "auto",
                    navigator: {
                        enabled: true,
                        scroll: {
                            "enabled": false
                        }
                    },
                    toolbox: {
                        calendarSwitch: {
                            enabled: false
                        }
                    }
                });
            }
            if (dateTimePicker.length) {
                dateTimePicker.persianDatepicker({
                    calendarType: calType,
                    initialValueType: initialValType,
                    initialValue: true,
                    autoClose: true,
                    minDate: new persianDate().unix() * 1000,
                    timePicker: {
                        second: {
                            enabled: false
                        }
                    },
                    format: 'YYYY/MM/DD HH:mm',
                    position: "auto",
                    navigator: {
                        enabled: true,
                        scroll: {
                            "enabled": false
                        }
                    },
                    toolbox: {
                        calendarSwitch: {
                            enabled: false
                        }
                    }
                });
            }

            $(modalId).modal('show');
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
}

function capitalizeFirstLetter(string) {
    return string.charAt(0).toUpperCase() + string.slice(1);
}

function generateminimizedConditionTitle(glue, colName, status, queryType, keyword) {
    if (queryType == '%a%')
        queryType = 'Contains';
    else if (queryType == 'a%')
        queryType = 'Start with';
    else if (queryType == '%a')
        queryType = 'Ends with';

    let minimizedConditionTitle;
    if (glue == 'initial') {
        if (status == 0)
            minimizedConditionTitle = `!(${colName} ${queryType} ${keyword})`;
        else
            minimizedConditionTitle = `${colName} ${queryType} ${keyword}`;
    } else {
        if (status == 0)
            minimizedConditionTitle = `${capitalizeFirstLetter(glue)} !(${colName} ${queryType} ${keyword})`;
        else
            minimizedConditionTitle = `${capitalizeFirstLetter(glue)} ${colName} ${queryType} ${keyword}`;
    }

    return minimizedConditionTitle;
}

var searchModal;

function advancedSearch(modelName, modalId) {
    if ($.trim(modelName) == '' || $.trim(modalId) == '')
        return false;

    $.ajax({
        type: 'POST',
        url: '/advanced-search',
        data: { 'modelName': modelName },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $(modalId).html(r);
            $(modalId).modal('show');
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
    searchModal = $(modalId);
}

function newSearchCondition() {
    const forms = searchModal.find('.modal-body form');
    let lastForm = forms[forms.length - 1];
    let lastKeyword = $(lastForm).find('input[name=Keyword]').val();
    if ($.trim(lastKeyword) == '') {
        $(lastForm).find('input[name=Keyword]').get(0).focus();
        notify('The last value is null.', 'error');
    } else {
        //minimize last condition
        const formToMinimizeObject = $(lastForm).serializeArray();

        let glue = formToMinimizeObject[0].value;
        let colType = formToMinimizeObject[1].value;
        let colName = formToMinimizeObject[2].value;
        let status = formToMinimizeObject[3].value; //0 for Antonym and 1 for normal
        let queryType = formToMinimizeObject[4].value;
        let keyword = formToMinimizeObject[5].value;

        let minimizedConditionTitle = generateminimizedConditionTitle(glue, colName, status, queryType, keyword);
        let newId = `condition-${Date.now()}`;
        let minimizedConditionTemplate = '<div class="col-auto min-con-container" id="' + newId + '"><div class="minimized-condition"><div class="d-none">' + $(lastForm).parent().get(0).outerHTML + '</div><span class="condition-title">' + minimizedConditionTitle + '</span><span class="fa fa-times" title="Remove" onclick="removeMinimizedSearchCondition(this)"></span><span class="fa fa-pencil" title="Edit" onclick="editMinimizedSearchCondition(this)"></span></div></div>';
        searchModal.find('.head-row').append(minimizedConditionTemplate);
        //setting form values
        let newForm = $(`#${newId} form`);
        if (glue == 'initial')
            newForm.find('input[name=Glue]').val(glue);
        else
            newForm.find('select[name=Glue]').val(glue);
        newForm.find('select[name=Column]').val(colName);
        newForm.find('select[name=Status]').val(status);
        newForm.find('select[name=Type]').val(queryType);
        if (colType == 'bool' || colType == 'bool?')
            newForm.find('input:radio[name="Keyword"]').filter('[value="' + keyword + '"]').attr('checked', true);
        else
            newForm.find('input[name=Keyword]').val(keyword);
        //remove old form
        $(lastForm).parent().remove();
        //get new condition template
        let template = searchModal.find('#new-condition').html();
        searchModal.find('.modal-body').append(template);
    }
}

//this function removes minimized search condition element and form from advanced search modal
function removeMinimizedSearchCondition(t) {
    //get minimized search condition list from modal
    let minimizedConditions = searchModal.find('.min-con-container');
    let firstItemId = minimizedConditions[0].attributes.id.nodeValue;

    let conditionToRemove = $(t).parents('.min-con-container');
    let thisItemId = conditionToRemove.attr('id');

    if (firstItemId == thisItemId) {
        if (minimizedConditions.length > 1) {
            //make next condition looks like first condition :)
            let nextConditionId = minimizedConditions[1].attributes.id.nodeValue;
            let nextCondition = searchModal.find(`#${nextConditionId}`);
            let nextConditionTitle = nextCondition.find('.condition-title').text();
            nextConditionTitle = nextConditionTitle.replace('And ', '').replace('Or ', '');
            nextCondition.find('.condition-title').text(nextConditionTitle);
            let nextConHiddenForm = nextCondition.find('.d-none form');
            nextConHiddenForm.find('.col-3').addClass('col-4').removeClass('col-3');
            let colType = nextConHiddenForm.find('input[name=ColumnType]').val();
            nextConHiddenForm.find('.col-2').remove();
            nextConHiddenForm.prepend('<input name="Glue" value="initial" type="hidden" /><input name="ColumnType" value="' + colType + '" type="hidden" />');
        } else {
            let hiddenForm = conditionToRemove.find('.d-none > div').html();
            searchModal.find('.modal-body .new-row').html(hiddenForm);
        }
    }

    conditionToRemove.remove();
}

function editMinimizedSearchCondition(t) {
    const append = '#edit-condition-modal .modal-body';
    $(append).html('');
    //getting form from minimized condition
    const itemId = $(t).parents('.min-con-container').attr('id');
    const form = $(t).parents('.minimized-condition').find('form');
    //clone form into memory
    let copy = form.clone();
    //set user selected values
    form.find('select').each(function (i, v) {
        let selectedValue = $(v).find('option:selected').val();
        $(copy.find('select')[i]).find('option[value="' + selectedValue + '"]').attr('selected', 'selected');
    });
    //append
    copy.appendTo(append);
    $(append).append('<input name="id" value="' + itemId + '" type="hidden" />');

    $('#edit-condition-modal').modal('show');
}

function saveAdvancedSearchEditCondition() {
    const body = $('#edit-condition-modal .modal-body');
    const form = body.find('form');
    const minimizedConditionId = body.find('input[name=id]').val();

    let glue = form.find('input[name=Glue]').val();
    if (glue == '')
        glue = form.find('select[name=Glue]').val();

    let colName = form.find('select[name=Column]').val();
    let status = form.find('select[name=Status]').val();
    let queryType = form.find('select[name=Type]').val();
    let keyword = form.find('input[name=Keyword]').val();

    let minimizedConditionTitle = generateminimizedConditionTitle(glue, colName, status, queryType, keyword);

    //clone form into memory
    let copy = form.clone(true);
    //set user selected values
    form.find('select').each(function (i, v) {
        let selectedValue = $(v).find('option:selected').val();
        $(copy.find('select')[i]).find('option[value="' + selectedValue + '"]').attr('selected', 'selected');
    });

    $(`#${minimizedConditionId} .d-none > div`).html('');
    copy.appendTo((`#${minimizedConditionId} .d-none > div`));
    $(`#${minimizedConditionId} .condition-title`).text(minimizedConditionTitle);

    $('#edit-condition-modal').modal('hide');
}

function searchColumnChange(t) {
    const colType = $(t).find(':selected').data('type');
    const form = $(t).parents('form');
    form.find('input[name=ColumnType]').val(colType);

    let input = '';
    let searchType = '<option value="%a%" selected="selected">' + $('#contains-translate').val() + '</option>' +
        '<option value="a%">' + $('#start-with-translate').val() + '</option>' +
        '<option value="%a">' + $('#end-with-translate').val() + '</option>' +
        '<option value="=">' + $('#equals-to-translate').val() + '</option>' +
        '<option value=">">></option><option value="<"><</option><option value=">=">>=</option><option value="<="><=</option>';

    if (colType == 'int' || colType == 'long' || colType == 'int?' || colType == 'long?') {

        input = '<input name="Keyword" class="form-control form-control-sm" type="number">';
        searchType = '<option value="=" selected="selected">' + $('#equals-to-translate').val() + '</option>' +
            '<option value=">">></option><option value="<"><</option><option value=">=">>=</option><option value="<="><=</option>';

    }
    else if (colType == 'bool' || colType == 'bool?') {
        input = '<div class="form-check form-check-inline"><input class="form-check-input" type="radio" name="Keyword" value="1" checked><label class="form-check-label">True</label></div><div class="form-check form-check-inline"> <input class="form-check-input" type="radio" name="Keyword" value="0"><label class="form-check-label">False</label></div>';
        searchType = '<option value="=" selected="selected">' + $('#equals-to-translate').val() + '</option>';
    }
    else if (colType == 'DateTime' || colType == 'DateTime?')
        input = '';
    else
        input = '<input name="Keyword" class="form-control form-control-sm" type="text" placeholder="' + $('#type-here-translate').val() + '">';

    form.find('select[name=Type]').html(searchType);
    form.find('.keyword').html(input);
}

function submitSearch() {
    const forms = searchModal.find('.modal-body form');
    var lastForm = forms[forms.length - 1];
    var lastKeyword = $(lastForm).find('input[name=Keyword]').val();
    //if ($.trim(lastKeyword) == '') {
    //    $(lastForm).find('input[name=Keyword]').focus();
    //    notify('The keyword is null.', 'error');
    //} else {
    var dataList = [];
    $.each(forms, function (i, v) {
        var data = $(v).serialize();
        dataList.push(data);
    }
    );

    console.log(dataList);

    //$.ajax({
    //    type: 'POST',
    //    url: window.location.pathname,
    //    data: {
    //        'input': dataList
    //    },
    //    dataType: 'html',
    //    beforeSend: function () {
    //        preloader();
    //    },
    //    success: function (r) {
    //        $('#append').html(r);
    //        searchModal.modal('hide');
    //    },
    //    error: function (e) {
    //        notify(e.responseText, 'error');
    //    },
    //    complete: function () {
    //        preloader();
    //    }
    //});


    //}
}

$(document).ready(function () {
    //getting all cookies with help of js-cookie lib to use or set sidebar style
    var cookies = Cookies.get();
    if (cookies['SidebarShow'] == null) {
        Cookies.set('SidebarShow', '1', { sameSite: 'strict', expires: 365 });
    }
    if (cookies['SidebarMinimized'] == null) {
        Cookies.set('SidebarMinimized', '0', { sameSite: 'strict', expires: 365 });
    }
    //

    //getting unread message quantity from desktop component tag and write it to mobile dropdown
    var unreadMessageQuantity = $('#message-drop-toggle .badge-info').text();
    $('.dropdown-item.msg.d-lg-none .badge').text(unreadMessageQuantity);

    //F3 key shortcut
    shortcut.add('f3', function () {
        $('#redirect-to-function').modal('show');
        setTimeout(function () {
            $('#redirect-to-function input').focus();
        }, 500);
    });

    //ctrl+s key shortcut
    shortcut.add('ctrl+s', function () {
        var btn = $('.submit-btn');
        if (btn.length > 0) {
            btn.click();
        }
    });
    //ctrl+enter key shortcut in chat.js and ticket detail.js

    setTimeout(function () {
        $('#support-button').fadeIn(600)
    }, 700)
});