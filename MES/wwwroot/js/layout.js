const deleteForm = $('#delete-form'),
    culture = $('#current-language').val(),
    isRtl = $('#is-rtl').val(),
    currentYear = $('#current-year').val(),
    sendButton = $('#ticket-send-btn'),
    roomId = $('#room-id').val(),
    url = window.location.href,
    pathName = window.location.pathname;

let ckConfig = '/lib/ckeditor/config-ltr.js', systemTranslates = [], dblClickTimeout;

if (isRtl)
    ckConfig = '/lib/ckeditor/config.js';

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
function blockUserAction() {
    let tagId = 'block-user-action';
    if ($(`#${tagId}`).length == 0)
        $('body').append(`<div id="${tagId}"></div>`);
    else
        $(`#${tagId}`).remove();
}
function parseValidator(t) {
    $.validator.setDefaults({ ignore: '' });

    $(t).data('validator', null);
    $.validator.unobtrusive.parse($(t));
}
function goUp() {
    $('html, body').animate({
        scrollTop: 0
    }, 500);
}
function submitGeneral(formId) {
    if ($(formId).data('valid') == 1) {
        if ($(formId).valid() == true) {
            preloader();
            $(formId).submit();
        }
    }
}
function resetForm(formId) {
    $(formId).get(0).reset();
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

//convert persian digits to english
const
    persianNumbers = [/۰/g, /۱/g, /۲/g, /۳/g, /۴/g, /۵/g, /۶/g, /۷/g, /۸/g, /۹/g],
    arabicNumbers = [/٠/g, /١/g, /٢/g, /٣/g, /٤/g, /٥/g, /٦/g, /٧/g, /٨/g, /٩/g],
    fixNumbers = function (str) {
        if (typeof str === 'string') {
            for (var i = 0; i < 10; i++) {
                str = str.replace(persianNumbers[i], i).replace(arabicNumbers[i], i);
            }
        }
        return str;
    };

function capitalizeFirstLetter(string) {
    return string.charAt(0).toUpperCase() + string.slice(1);
}

//remove item from array
//usage: arr = arrayRemove(arr, item);
function arrayRemove(arr, value) {
    return arr.filter(function (ele) {
        return ele != value;
    });
}

//compare two array with eachother

// Warn if overriding existing method
if (Array.prototype.equals)
    console.warn("Overriding existing Array.prototype.equals. Possible causes: New API defines the method, there's a framework conflict or you've got double inclusions in your code.");
// attach the .equals method to Array's prototype to call it on any array
Array.prototype.equals = function (array) {
    // if the other array is a falsy value, return
    if (!array)
        return false;

    // compare lengths - can save a lot of time 
    if (this.length != array.length)
        return false;

    for (var i = 0, l = this.length; i < l; i++) {
        // Check if we have nested arrays
        if (this[i] instanceof Array && array[i] instanceof Array) {
            // recurse into the nested arrays
            if (!this[i].equals(array[i]))
                return false;
        }
        else if (this[i] != array[i]) {
            // Warning - two different object instances will never be equal: {x:20} != {x:20}
            return false;
        }
    }
    return true;
}
// Hide method from for-in loops
Object.defineProperty(Array.prototype, "equals", { enumerable: false });

//compare arrays without order
function checkArrays(arrA, arrB) {

    //check if lengths are different
    if (arrA.length !== arrB.length) return false;

    //slice so we do not effect the orginal
    //sort makes sure they are in order
    var cA = arrA.slice().sort();
    var cB = arrB.slice().sort();

    for (var i = 0; i < cA.length; i++) {
        if (cA[i] !== cB[i]) return false;
    }

    return true;

}

//set value to local storage with given key and expire time

function setToLocalStorageWithExpiry(key, value, minutesToExpire) {
    const now = new Date()

    // `item` is an object which contains the original value
    // as well as the time when it's supposed to expire
    let ttl = minutesToExpire * 60000;
    const item = {
        value: value,
        expiry: now.getTime() + ttl,
    }
    localStorage.setItem(key, JSON.stringify(item))
}

//get value of local storage item with given key and checks the expire time
function getLocalStorageValueWithExpiry(key) {
    const itemStr = localStorage.getItem(key)
    // if the item doesn't exist, return null
    if (!itemStr)
        return null;

    const item = JSON.parse(itemStr)
    const now = new Date()
    // compare the expiry time of the item with the current time
    if (now.getTime() > item.expiry) {
        // If the item is expired, delete the item from storage
        // and return null
        localStorage.removeItem(key)
        return null
    }
    return item.value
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

function initializeDateTimePicker(type, selector, minimumDateEnabled = true) {
    let calType = 'persian';
    let initialValType = 'persian';
    if (isRtl == 0) {
        calType = 'gregorian';
        initialValType = 'gregorian';
    }

    switch (type) {
        case (DateTimePickerType.time):
            $(selector).persianDatepicker({
                calendarType: calType,
                initialValueType: initialValType,
                initialValue: true,
                onlyTimePicker: true,
                autoClose: true,
                position: "auto",
                format: 'HH:mm',
                timePicker: {
                    second: {
                        enabled: false
                    }
                }
            });
            break;
        case (DateTimePickerType.nullableTime):
            makeDatePickerInputResetable(selector);
            $(selector).persianDatepicker({
                calendarType: calType,
                initialValue: false,
                onlyTimePicker: true,
                autoClose: true,
                position: "auto",
                format: 'HH:mm',
                timePicker: {
                    second: {
                        enabled: false
                    }
                }
            });
            break;
        case (DateTimePickerType.date):
            $(selector).persianDatepicker({
                calendarType: calType,
                initialValueType: initialValType,
                initialValue: true,
                autoClose: true,
                minDate: minimumDateEnabled ? new persianDate().unix() * 1000 : null,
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
            break;
        case (DateTimePickerType.nullableDate):
            makeDatePickerInputResetable(selector);
            $(selector).persianDatepicker({
                calendarType: calType,
                initialValue: false,
                autoClose: true,
                minDate: minimumDateEnabled ? new persianDate().unix() * 1000 : null,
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
            break;
        case (DateTimePickerType.datetime):
            $(selector).persianDatepicker({
                calendarType: calType,
                initialValueType: initialValType,
                initialValue: true,
                autoClose: true,
                minDate: minimumDateEnabled ? new persianDate().unix() * 1000 : null,
                timePicker: {
                    enabled: true,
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
            break;
        case (DateTimePickerType.nullableDatetime):
            makeDatePickerInputResetable(selector);
            $(selector).persianDatepicker({
                calendarType: calType,
                initialValue: false,
                autoClose: true,
                minDate: minimumDateEnabled ? new persianDate().unix() * 1000 : null,
                timePicker: {
                    enabled: true,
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
            break;
        default:
            break;
    }
}

function makeDatePickerInputResetable(selector) {
    $(selector).replaceWith(`
<div class="position-relative">
    ${$(selector).prop('outerHTML')}
    <span class="fa fa-times position-absolute pointer" onclick="resetDefaultDatepickerValue(this)" style="${isRtl == 1 ? 'left: 5px' : 'right: 5px'}; top: 7px"></span>
</div>`);
}

function resetDefaultDatepickerValue(btn) {
    $(btn).prev().val('');
}

function getSystemHelpContent(key, type) {
    if ($.trim(key) != '') {
        $.ajax({
            type: 'POST',
            url: '/Home/GetSystemHelpByKey',
            data: { 'key': key, 'type': type },
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                $('#system-help-modal').html(r);
                $('#system-help-modal').modal('show');
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                preloader();
            }
        });
    } else
        notify(translate('Key is empty'), 'error');
}

function notificationCategoryHandler(select, selectType) {
    const type = $(select).data('type'),
        category = $(select).val(),
        modal = $(select).parents('.modal');

    if (selectType == 'nullable') {
        if (category != 'null') {

            if (type == 'success')
                modal.find('.modal-header').css('background-color', '#baeebf');
            else
                modal.find('.modal-header').css('background-color', '#f89a9a');

            let notifications = modal.find(`.d-none div[data-category="${category}"][data-type="${type}"]`).html();
            modal.find('#append-notification').html(notifications);

            if (type == 'success')
                $(select).parent().next().find('select').val('null');
            else
                $(select).parent().prev().find('select').val('null');

        }
    } else {
        if (type == 'success')
            modal.find('.modal-header').css('background-color', '#baeebf');
        else
            modal.find('.modal-header').css('background-color', '#f89a9a');

        let notifications = modal.find(`.d-none div[data-category="${category}"][data-type="${type}"]`).html();
        modal.find('#append-notification').html(notifications);
    }
}

function showNotificationModal(messages) {

    if (messages.length > 0)
        $.ajax({
            type: 'POST',
            url: '/Home/ShowNotificationModalByAjax',
            data: { 'messages': messages },
            dataType: 'html',
            success: function (r) {
                $('#modal-section').find('#notification-list-modal').remove();
                $('#modal-section').append(r);
                $('#notification-list-modal').modal('show');
            },
            error: function (e) {
                notify(e.responseText, 'error');
            }
        });
}

//set timeout for click event to user double click before single click
//used in workflow/index.js for workflow-sidebar-item
function debounce(func, wait, immediate) {

    const context = this,
        args = arguments;
    const later = function () {
        dblClickTimeout = null;
        if (!immediate) func.apply(context, args);
    };
    const callNow = immediate && !dblClickTimeout;
    clearTimeout(dblClickTimeout);
    dblClickTimeout = setTimeout(later, wait);
    if (callNow) func.apply(context, args);
}
function debounceSingleClickOnly(func, dblClickTimeout = 150) {
    function eventHandler(event) {
        const { detail } = event;
        if (detail > 1) {
            return;
        }

        func.apply(this, arguments);
    }

    return debounce(eventHandler, dblClickTimeout);
}

//translate the given key from system translates array
function translate(key) {
    let index = systemTranslates.findIndex(a => a.Key == key);
    if (index > -1) {
        let translate = systemTranslates[index].Value;

        if (translate != '')
            return translate;
    }
    return key;
}

//function to sort jquery elements object array and replace to the string selector
//sort type is SortType in enum.js
function sortAndReplace(elementsObject, tagToReplaceSelector, sortType) {
    if (sortType == SortType.asc)
        elementsObject = sortObjectArray(elementsObject);
    else
        elementsObject = sortObjectArrayDesc(elementsObject);

    $(tagToReplaceSelector).html(elementsObject);
}

// function to sort array of objects
function sortObjectArray(objectArray) {
    objectArray.sort(function (a, b) {
        if (a.text.toUpperCase() > b.text.toUpperCase()) return 1;
        else if (a.text.toUpperCase() < b.text.toUpperCase()) return -1;
        else return 0;
    });
    return objectArray;
}

// function to sort array of objects
function sortObjectArrayDesc(objectArray) {
    objectArray.sort(function (a, b) {
        if (a.text.toUpperCase() > b.text.toUpperCase()) return 1;
        else if (a.text.toUpperCase() < b.text.toUpperCase()) return -1;
        else return 0;
    });
    return objectArray;
}

function logThis(input, delay = 100) {
    setTimeout(() => {
        console.warn('*======================================================*');
        console.log(input);
        console.warn('*======================================================*');
    }, delay);
}

//data annotations click event to load system help
$(document).on('click', '[data-help-key]', function () {
    getSystemHelpContent($(this).data('help-key'), 'dataAnnotations');
});

$(document).ready(function () {
    //getting all cookies with help of js-cookie lib to use or set sidebar style
    var cookies = Cookies.get();
    if (cookies['SidebarShow'] == null) {
        Cookies.set('SidebarShow', '1', { sameSite: 'strict', expires: 365 });
    }

    let controllerName = pathName.split('/')[1];
    if (controllerName.toLowerCase() == 'workflow') {
        if (!$('body').hasClass('brand-minimized'))
            $('body').addClass('brand-minimized');
        if (!$('body').hasClass('sidebar-minimized'))
            $('body').addClass('sidebar-minimized');
        if (cookies['SidebarMinimized'] != null && cookies['SidebarMinimizedHistory'] == null) {
            Cookies.set('SidebarMinimizedHistory', cookies['SidebarMinimized'], { sameSite: 'strict', expires: 365 });
        }
        Cookies.set('SidebarMinimized', '1', { sameSite: 'strict', expires: 365 });
    } else {
        let history = cookies['SidebarMinimizedHistory'];
        if (history != null) {
            if (history == '1') {
                if (!$('body').hasClass('brand-minimized'))
                    $('body').addClass('brand-minimized');
                if (!$('body').hasClass('sidebar-minimized'))
                    $('body').addClass('sidebar-minimized');
                Cookies.set('SidebarMinimized', '1', { sameSite: 'strict', expires: 365 });
            } else {
                if ($('body').hasClass('brand-minimized'))
                    $('body').removeClass('brand-minimized');
                if ($('body').hasClass('sidebar-minimized'))
                    $('body').removeClass('sidebar-minimized');
                Cookies.set('SidebarMinimized', '0', { sameSite: 'strict', expires: 365 });
            }
        } else {
            if (cookies['SidebarMinimized'] == null) {
                if ($('body').hasClass('brand-minimized'))
                    $('body').removeClass('brand-minimized');
                if ($('body').hasClass('sidebar-minimized'))
                    $('body').removeClass('sidebar-minimized');
                Cookies.set('SidebarMinimized', '0', { sameSite: 'strict', expires: 365 });
            }
        }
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

    //F5 key shortcut
    let f5Enabled = true;
    shortcut.add('f5', function () {
        if (f5Enabled)
            location.reload(true);

        f5Enabled = false;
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
    }, 700);

    const notificationListModal = $('#notification-list-modal');
    //handling error modal
    if (notificationListModal.length > 0) {
        let notificationType = notificationListModal.find('#append-notification').data('type');
        if (notificationType == 'success')
            notificationListModal.find('.modal-header').css('background-color', '#baeebf');
        else
            notificationListModal.find('.modal-header').css('background-color', '#f89a9a');

        notificationListModal.modal('show');
    }

    //getting client side translates
    $.post('/Home/GetClientSideTranslates', {}, (r) => { systemTranslates = r }, 'json');
});

function resetSelect2Ajax(selector) {
    $(selector).select2('destroy');
    $(selector).off('select2:select');

    initSelect2Ajax($(selector));
}

if ($('.ajax-select').length > 0) {
    $.each($('.ajax-select'), (i, v) => {
        initSelect2Ajax($(v));
    });
}

function initSelect2Ajax(tag) {
    const parameters = tag.data('params');
    tag.select2({
        width: '100%',
        ajax: {
            url: tag.data('remote-url'),
            delay: tag.data('delay'),
            dataType: 'json',
            data: function (params) {
                if ($.trim(parameters) != '') {
                    let paramObj = {},
                        paramArr = parameters.replace('[', '').replace(']', '').split(',');
                    $.each(paramArr, (i, v) => {
                        let x = v.split(':');
                        $.extend(paramObj, { [x[0]]: x[1] })
                    })
                    return $.extend({}, paramObj, { 'key': params.term });
                }
                else
                    return { 'key': params.term };
            },
            processResults: function (data) {
                // Transforms the top-level key of the response object from 'items' to 'results'
                return {
                    results: data
                };
            },
            cache: true
        },
        placeholder: tag.data('placeholder'),
        minimumInputLength: 3,
        templateResult: formatSelect2AjaxTemplate
    });
}

//$('.ajax-select').on('select2:select', function (e) {
//    console.log(e);
//});

function formatSelect2AjaxTemplate(result) {
    if (result.loading) {
        return result.text;
    }
    var $container = $(
        `<div role="option">${result.text}</div>`
    );

    if (!$('.ajax-select').find("option[value='" + result.id + "']").length) {
        // Create a DOM Option and pre-select by default 
        var newOption = new Option(result.text, result.id, false, false);
        // Append it to the select
        $('.ajax-select').append(newOption).trigger('change');
    }

    return $container;
}

function getRndomInteger(min, max) {
    return Math.floor(Math.random() * (max - min + 1)) + min;
}

//window.addEventListener('beforeunload', function (e) {
//    e.preventDefault();
//    setToLocalStorageWithExpiry('beforeunload', 'beforeunload', 1);
//});

document.addEventListener('visibilitychange', function logData() {
    if (document.visibilityState === 'visible')
        navigator.sendBeacon('/Home/AddUserActivity?pageId=' + sessionStorage.getItem('PageId'), new FormData());
});

$(document).ready(function () {
    var pageId = sessionStorage.getItem('PageId');
    if (pageId === null) {
        pageId = new Date().getTime();
        sessionStorage.setItem('PageId', pageId);
    }
    navigator.sendBeacon('/Home/AddUserActivity?pageId=' + pageId, new FormData());
});

window.onbeforeunload = function (evt) {
    navigator.sendBeacon('/Home/BeforeUnload?pageId=' + sessionStorage.getItem('PageId'), new FormData());
};