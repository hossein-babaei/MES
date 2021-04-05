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