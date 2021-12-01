$(document).ready(function () {
    initializeDateTimePicker(DateTimePickerType.date, '#ValidFromDateString');
    initializeDateTimePicker(DateTimePickerType.nullableDate, '#ValidToDateString');
    $('.select2-multiple').select2(
        {
            width: '100%',
            theme: 'bootstrap'
        }
    );
    $('.dynamic-tag').select2({
        width: '100%',
        theme: 'bootstrap',
        tags: true
    });
});

function submitUser() {
    var form = $('#create-form');
    var roles = form.find('#RoleName').val();
    if (roles.length == 0) {
        notify(translate('You must select at least one role for the new user.'), 'error');
        form.find('#RoleName').focus();
    } else {
        if (form.valid() == true) {
            preloader();
            form.submit();
        }
    }
}