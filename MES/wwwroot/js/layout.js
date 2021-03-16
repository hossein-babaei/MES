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