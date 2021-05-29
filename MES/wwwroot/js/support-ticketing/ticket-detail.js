var ticketInput;
const ckEditorLanguage = $('#ckeditor-lang').val(), isRtl = $('#is-rtl').val(), sendBtn = $('#ticket-send-btn');

//-------------ckeditor init-------------------
ClassicEditor
    .create(document.querySelector('#ticket-input'), {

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
        ticketInput = editor;
    })
    .catch(error => {
        console.error('Oops, something went wrong!');
        console.error('Please, report the following error on https://github.com/ckeditor/ckeditor5/issues with the build id and the error stack trace:');
        console.warn('Build id: e6i8wt74a172-hhzo9gg92mia');
        console.error(error);
    });
//-------------ckeditor init-------------------

$('#ticket-send-btn').on('click', function (e) {
    e.preventDefault();
    var thisBtn = $(this);
    var msg = ticketInput.getData();
    var saidTranslate = $('#said-translate').val();
    var userFullName = $('#user-full-name').val();

    if ($.trim(msg) != '') {
        $.ajax({
            type: 'POST',
            url: '/SupportTicketing/SaveMessage',
            data:
            {
                'roomId': thisBtn.parent().find('#room-id').val(),
                'message': msg
            },
            dataType: 'json',
            beforeSend: function () {
                thisBtn.attr('disabled', true);
                ticketInput.isReadOnly = true;
            },
            success: function (r) {

                ticketInput.setData('');

                var fYear = new Intl.DateTimeFormat(ckEditorLanguage, { year: 'numeric' });
                var fMonth = new Intl.DateTimeFormat(ckEditorLanguage, { month: '2-digit' });
                var fDay = new Intl.DateTimeFormat(ckEditorLanguage, { day: '2-digit' });
                var fTime = new Intl.DateTimeFormat(ckEditorLanguage, {
                    hour: '2-digit',
                    minute: '2-digit',
                    second: '2-digit',
                    hour12: false
                });

                var now = new Date();

                if (isRtl == 1) {
                    $('.ticket-box').append('<div class="ticket-item self"><small>' + userFullName + ' ' + saidTranslate + ':</small><div class="mt-2">' + msg + '</div><div class="text-md-left"><small>' + fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + ' ' + fTime.format(now) + '</small></div></div>');
                } else {
                    $('.ticket-box').append('<div class="ticket-item self"><small>' + userFullName + ' ' + saidTranslate + ':</small><div class="mt-2">' + msg + '</div><div class="text-md-right"><small>' + fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + ' ' + fTime.format(now) + '</small></div></div>');
                }

                //toDo: send real time message to receiver here

            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                thisBtn.attr('disabled', false);
                ticketInput.isReadOnly = false;
            }
        });
    }
});

$(document).ready(function () {
    $('.ticket-box').animate({ scrollTop: $('.ticket-box')[0].scrollHeight }, 10);
});