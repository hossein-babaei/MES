$(document).ready(function () {
    $('.select2-single').select2(
        {
            width: '100%',
            theme: 'bootstrap'
        }
    );
});

var messageContent;
const ckEditorLanguage = $('#ckeditor-lang').val();

//-------------ckeditor init-------------------
ClassicEditor
    .create(document.querySelector('#content-area'), {

        toolbar: {
            items: [
                'alignment',
                'fontColor',
                'fontSize',
                'bold',
                'italic',
                'link',
                '|',
                'undo',
                'redo',
                '|',
                'underline',
                'strikethrough'
            ]
        },
        language: ckEditorLanguage,
        licenseKey: ''
    })
    .then(editor => {
        messageContent = editor;
    })
    .catch(error => {
        console.error('Oops, something went wrong!');
        console.error('Please, report the following error on https://github.com/ckeditor/ckeditor5/issues with the build id and the error stack trace:');
        console.warn('Build id: e6i8wt74a172-hhzo9gg92mia');
        console.error(error);
    });
//-------------ckeditor init-------------------

function getFunctions(t) {
    preloader();

    $.post($(t).data('url'), { 'subModuleId': $(t).val() }, function (r) {
        var funcSelect = $('#FunctionId');
        funcSelect.html('');
        $.each(r, function (i, v) {
            funcSelect.append('<option value="' + v.id + '">' + v.title + '</option>');
        });
    }, 'json').then(function () {
        preloader();
    });
}

$('#submit-btn').on('click', function (e) {
    e.preventDefault();
    var form = $('#new-ticket-form');
    if (form.valid() == true) {
        var content = messageContent.getData();
        if ($.trim(content) == '') {
            notify($('#content-empty-error').val(), 'error');
        } else {
            form.find('#Content').val(content);
            preloader();
            form.submit();
        }
    }
})