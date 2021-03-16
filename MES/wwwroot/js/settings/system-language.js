function getCreate(action) {
    preloader();
    $.get(action, {}, function (r) {
        $('#create-modal').html(r);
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
function getEdit(action, id) {
    preloader();
    $.get(action, { 'id': id }, function (r) {
        $('#edit-modal').html(r);
        $('.select2-single').select2(
            {
                width: '100%',
                theme: 'bootstrap',
                dropdownParent: $('#edit-modal')
            }
        );
    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        $('#edit-modal').modal('show');
    });
}
function changeValues(tag) {
    var languageDetail = $(tag).val().split('|');
    var form = $(tag).parents('form');
    form.find('#Name').val(languageDetail[0]);
    form.find('#DisplayName').val(languageDetail[1]);
    form.find('#NativeName').val(languageDetail[2]);
    form.find('#LanguageShortName').val(languageDetail[3]);
    form.find('#RegionShortName').val(languageDetail[4]);
}