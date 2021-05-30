var ticketInput;
const culture = $('#ckeditor-lang').val(), isRtl = $('#is-rtl').val(), sendBtn = $('#ticket-send-btn'), partnerId = $('#partner-id').val(), roomId = $('#room-id').val();

var fYear = new Intl.DateTimeFormat(culture, { year: 'numeric' });
var fMonth = new Intl.DateTimeFormat(culture, { month: '2-digit' });
var fDay = new Intl.DateTimeFormat(culture, { day: '2-digit' });
var fTime = new Intl.DateTimeFormat(culture, {
    hour: '2-digit',
    minute: '2-digit',
    second: '2-digit',
    hour12: false
});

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
        language: culture,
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

var connection = new signalR.HubConnectionBuilder().withUrl("/ticket-hub").build();

async function start() {
    try {
        await connection.start().catch(function (err) {
            return console.error(err.toString());
        });
        console.log('connected');

        try {
            await connection.invoke('JoinGroup', JSON.stringify(roomId));

        } catch (err) {
            console.error(err);
        }

    } catch (e) {
        console.log(e);
        setTimeout(() => start(), 5000);
    };
};

connection.on('BuildMessage', function (message, senderName) {
    var saidTranslate = $('#said-translate').val();
    var now = new Date();

    if (isRtl == 1) {
        $('.ticket-box').append('<div class="ticket-item other"><small>' + senderName + ' ' + saidTranslate + ':</small><div class="mt-2">' + message + '</div><div class="text-md-left"><small>' + fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + ' ' + fTime.format(now) + '</small></div></div>');
    } else {
        $('.ticket-box').append('<div class="ticket-item other"><small>' + senderName + ' ' + saidTranslate + ':</small><div class="mt-2">' + message + '</div><div class="text-md-right"><small>' + fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + ' ' + fTime.format(now) + '</small></div></div>');
    }

    $('.ticket-box').animate({ scrollTop: $('.ticket-box')[0].scrollHeight }, 1000);
});

connection.on('BuildMessageWithAttachment', function (senderName, realFileName, fileUrl) {
    var saidTranslate = $('#said-translate').val();
    var now = new Date();

    if (isRtl == 1) {
        $('.ticket-box').append('<div class="ticket-item other"><small>' + senderName + ' ' + saidTranslate + ':</small><div class="mt-2 mb-1"><a href="' + fileUrl + '" class="btn btn-outline-dark btn-sm rounded-circle mr-2"><i class="fa fa-download"></i></a ><a href="' + fileUrl + '">' + realFileName + '</a></div><div class="progress" style="height: 2px; display: none"><div class="progress-bar" role="progressbar" style="width: 0" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100"></div><div class="text-md-left"><small>' + fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + ' ' + fTime.format(now) + '</small></div></div>');
    } else {
        $('.ticket-box').append('<div class="ticket-item other"><small>' + senderName + ' ' + saidTranslate + ':</small><div class="mt-2 mb-1"><a href="' + fileUrl + '" class="btn btn-outline-dark btn-sm rounded-circle mr-2"><i class="fa fa-download"></i></a ><a href="' + fileUrl + '">' + realFileName + '</a></div><div class="progress" style="height: 2px; display: none"><div class="progress-bar" role="progressbar" style="width: 0" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100"></div><div class="text-md-right"><small>' + fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + ' ' + fTime.format(now) + '</small></div></div>');
    }

    $('.ticket-box').animate({ scrollTop: $('.ticket-box')[0].scrollHeight }, 1000);
});

connection.onclose(async () => { await start() });

start();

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
                'roomId': roomId,
                'message': msg
            },
            dataType: 'json',
            beforeSend: function () {
                thisBtn.attr('disabled', true);
                ticketInput.isReadOnly = true;
            },
            success: function (r) {

                ticketInput.setData('');

                var now = new Date();

                if (isRtl == 1) {
                    $('.ticket-box').append('<div class="ticket-item self"><small>' + userFullName + ' ' + saidTranslate + ':</small><div class="mt-2">' + msg + '</div><div class="text-md-left"><small>' + fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + ' ' + fTime.format(now) + '</small></div></div>');
                } else {
                    $('.ticket-box').append('<div class="ticket-item self"><small>' + userFullName + ' ' + saidTranslate + ':</small><div class="mt-2">' + msg + '</div><div class="text-md-right"><small>' + fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + ' ' + fTime.format(now) + '</small></div></div>');
                }

                $('.ticket-box').animate({ scrollTop: $('.ticket-box')[0].scrollHeight }, 1000);

                connection.invoke("SendTextMessage", JSON.stringify(roomId), msg, userFullName);

            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                thisBtn.attr('disabled', false);
                ticketInput.isReadOnly = false;
            }
        });
    } else {
        ticketInput.focus();
    }
});

//---------------------------------------------attachment upload---------------------------------------------
var tagId;
$('#ticket-attachment-input').on('change', function (e) {
    //disabling send message button and ckeditor
    sendBtn.attr('disabled', true);
    ticketInput.isReadOnly = true;
    var saidTranslate = $('#said-translate').val();
    var userFullName = $('#user-full-name').val();
    var fileInput = $(this);

    var fileName = fileInput.val();
    var fileNameArray = fileName.split('\\');
    var realFileName = fileNameArray[fileNameArray.length - 1];
    notify(realFileName + ' ' + $('#file-selected').val(), 'success');

    var formData = new FormData();
    formData.append('roomId', roomId)
    formData.append('file', fileInput.prop('files')[0]);

    //creating message ballon
    var now = new Date();
    tagId = realFileName.replace('.', '-').replace(' ', '-') + '-' + roomId;

    if (isRtl == 1) {
        $('.ticket-box').append('<div class="ticket-item self" id="' + tagId + '"><small>' + userFullName + ' ' + saidTranslate + ':</small><div class="mt-2 mb-1"><a class="btn btn-outline-dark btn-sm rounded-circle mr-2"><i class="fa fa-download"></i></a ><a>' + realFileName + '</a></div><div class="progress" style="height: 2px; display: none"><div class="progress-bar" role="progressbar" style="width: 0" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100"></div><div class="text-md-left"><small>' + fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + ' ' + fTime.format(now) + '</small></div></div>');
    } else {
        $('.ticket-box').append('<div class="ticket-item self" id="' + tagId + '"><small>' + userFullName + ' ' + saidTranslate + ':</small><div class="mt-2 mb-1"><a class="btn btn-outline-dark btn-sm rounded-circle mr-2"><i class="fa fa-download"></i></a ><a>' + realFileName + '</a></div><div class="progress" style="height: 2px; display: none"><div class="progress-bar" role="progressbar" style="width: 0" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100"></div><div class="text-md-right"><small>' + fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + ' ' + fTime.format(now) + '</small></div></div>');
    }

    $('.ticket-box').animate({ scrollTop: $('.ticket-box')[0].scrollHeight }, 1000);
    //end

    //creating and sending request
    var ajax = new XMLHttpRequest();

    ajax.onreadystatechange = function () {
        if (ajax.readyState == 4) {

            //parsing response to JSON object
            var response = JSON.parse(readBody(ajax));
            console.log(response);

            //sending to reciever
            connection.invoke("SendFile", JSON.stringify(roomId), userFullName, realFileName, response.downloadLink);

            //updating link of file in sender browser
            $('#' + tagId + ' a').each(function () {
                $(this).attr('href', response.downloadLink);
            });

            fileInput.val(null);
        }
    }

    ajax.upload.addEventListener('progress', progressHandler, false);
    ajax.addEventListener('load', completeHandler, false);
    ajax.addEventListener('error', transferFailed);
    ajax.open('POST', '/SupportTicketing/SaveTicketAttachment');
    ajax.send(formData);
});

function readBody(xhr) {
    var data;
    if (!xhr.responseType || xhr.responseType === 'text') {
        data = xhr.responseText;
    } else if (xhr.responseType === 'document') {
        data = xhr.responseXML;
    } else {
        data = xhr.response;
    }
    return data;
}
function progressHandler(event) {
    var percent = (event.loaded / event.total) * 100;
    $('#' + tagId + ' .progress').fadeIn(10);
    var bar = $('#' + tagId + ' .progress-bar');
    bar.css('width', percent);
    bar.attr("aria-valuenow", percent);
}
function completeHandler() {
    notify($('#file-complete-handler').val(), 'success');
    $('#' + tagId + ' .progress').fadeOut(700);
    //enabling send button
    sendBtn.attr('disabled', false);
    ticketInput.isReadOnly = false;
}
function transferFailed() {
    notify($('#file-error-handler').val(), 'error');
    setTimeout(function () {
        $('#' + tagId).remove();
        //enabling send button
        sendBtn.attr('disabled', false);
        ticketInput.isReadOnly = false;
    }, 1000)
}
//------------------------------------attachment upload--------------------------------------------

$(document).ready(function () {
    $('.ticket-box').animate({ scrollTop: $('.ticket-box')[0].scrollHeight }, 10);
});