const deleteForm = $('#delete-form');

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
//reset bootstrap modal position golobally after hidden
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