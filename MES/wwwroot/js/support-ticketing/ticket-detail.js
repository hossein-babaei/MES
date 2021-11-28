const receiverId = $('#receiver-id').val();

ticketConnection.on('BuildMessage', function (message, senderName) {
    var saidTranslate = translate('said');
    var now = new Date();

    if (isRtl == 1) {
        $('.ticket-box').append('<div class="ticket-item other"><small>' + senderName + ' ' + saidTranslate + ':</small><div class="mt-2">' + message + '</div><div class="text-md-left"><small>' + fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + ' ' + fTime.format(now) + '</small></div></div>');
    } else {
        $('.ticket-box').append('<div class="ticket-item other"><small>' + senderName + ' ' + saidTranslate + ':</small><div class="mt-2">' + message + '</div><div class="text-md-right"><small>' + fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + ' ' + fTime.format(now) + '</small></div></div>');
    }

    $('.ticket-box').animate({ scrollTop: $('.ticket-box')[0].scrollHeight }, 1000);
});

ticketConnection.on('BuildMessageWithAttachment', function (senderName, realFileName, fileUrl) {
    var saidTranslate = translate('said');
    var now = new Date();

    if (isRtl == 1) {
        $('.ticket-box').append('<div class="ticket-item other"><small>' + senderName + ' ' + saidTranslate + ':</small><div class="mt-2 mb-1"><a href="' + fileUrl + '" class="btn btn-outline-dark btn-sm rounded-circle mr-2"><i class="fa fa-download"></i></a ><a href="' + fileUrl + '">' + realFileName + '</a></div><div class="progress" style="height: 2px; display: none"><div class="progress-bar" role="progressbar" style="width: 0" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100"></div><div class="text-md-left"><small>' + fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + ' ' + fTime.format(now) + '</small></div></div>');
    } else {
        $('.ticket-box').append('<div class="ticket-item other"><small>' + senderName + ' ' + saidTranslate + ':</small><div class="mt-2 mb-1"><a href="' + fileUrl + '" class="btn btn-outline-dark btn-sm rounded-circle mr-2"><i class="fa fa-download"></i></a ><a href="' + fileUrl + '">' + realFileName + '</a></div><div class="progress" style="height: 2px; display: none"><div class="progress-bar" role="progressbar" style="width: 0" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100"></div><div class="text-md-right"><small>' + fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + ' ' + fTime.format(now) + '</small></div></div>');
    }

    $('.ticket-box').animate({ scrollTop: $('.ticket-box')[0].scrollHeight }, 1000);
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

function sendMessage(message) {
    var saidTranslate = translate('said');
    var userFullName = $('#user-full-name').val();

    if ($.trim(message) != '') {
        $.ajax({
            type: 'POST',
            url: '/SupportTicketing/SaveMessage',
            data:
            {
                'roomId': roomId,
                'message': message
            },
            dataType: 'json',
            beforeSend: function () {
                $('#ticket-send-btn').attr('disabled', true);
                ticketInput.isReadOnly = true;
            },
            success: function (r) {

                ticketInput.setData('');

                var now = new Date();

                if (isRtl == 1) {
                    $('.ticket-box').append('<div class="ticket-item self"><small>' + userFullName + ' ' + saidTranslate + ':</small><div class="mt-2">' + message + '</div><div class="text-md-left"><small>' + fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + ' ' + fTime.format(now) + '</small></div></div>');
                } else {
                    $('.ticket-box').append('<div class="ticket-item self"><small>' + userFullName + ' ' + saidTranslate + ':</small><div class="mt-2">' + message + '</div><div class="text-md-right"><small>' + fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + ' ' + fTime.format(now) + '</small></div></div>');
                }

                $('.ticket-box').animate({ scrollTop: $('.ticket-box')[0].scrollHeight }, 1000);

                ticketConnection.invoke("SendTextMessage", JSON.stringify(roomId), message, userFullName);

                ticketConnection.invoke("SendToDialog", receiverId, message, roomId);
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                $('#ticket-send-btn').attr('disabled', false);
                ticketInput.isReadOnly = false;
            }
        });
    } else {
        ticketInput.focus();
    }
}

$('#ticket-send-btn').on('click', function (e) {
    e.preventDefault();

    sendMessage(ticketInput.getData());
});

//---------------------------------------------attachment upload---------------------------------------------
var tagId;
$('#ticket-attachment-input').on('change', function (e) {
    //disabling send message button and ckeditor
    sendButton.attr('disabled', true);
    ticketInput.isReadOnly = true;
    var saidTranslate = translate('said');
    var userFullName = $('#user-full-name').val();
    var fileInput = $(this);

    var fileName = fileInput.val();
    var fileNameArray = fileName.split('\\');
    var realFileName = fileNameArray[fileNameArray.length - 1];
    notify(realFileName + ' ' + translate('has been selected'), 'success');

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

            //sending to receiver
            ticketConnection.invoke("SendFile", JSON.stringify(roomId), userFullName, realFileName, response.downloadLink);

            ticketConnection.invoke("SendFileToDialog", receiverId, realFileName, response.downloadLink, roomId);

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
    bar.attr('aria-valuenow', percent);
}
function completeHandler() {
    notify(translate('Your file has been uploaded successfully'), 'success');
    $('#' + tagId + ' .progress').fadeOut(700);
    //enabling send button
    sendButton.attr('disabled', false);
    ticketInput.isReadOnly = false;
}
function transferFailed() {
    notify(translate('An error occurred while transferring the file'), 'error');
    setTimeout(function () {
        $('#' + tagId).remove();
        //enabling send button
        sendButton.attr('disabled', false);
        ticketInput.isReadOnly = false;
    }, 1000);
}
//------------------------------------attachment upload--------------------------------------------

function ticketDetailPager(roomId, pageNum, button) {
    $.ajax({
        type: 'POST',
        url: '/SupportTicketing/GetTicketDetialWithPage',
        data: { 'rowId': roomId, 'p': pageNum },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            //removing button
            $(button).parent().remove();
            //getting the last scroll position of messages container
            var lastHeight = $('.ticket-box')[0].scrollHeight;
            //prepending new messages
            $('.ticket-box').prepend(r);
            //scrolling to the last position
            $('.ticket-box')[0].scrollTop = $('.ticket-box')[0].scrollHeight - lastHeight;
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
}

$(document).ready(function () {

    $('.ticket-box').animate({ scrollTop: $('.ticket-box')[0].scrollHeight }, 10);

    //ctrl+enter key shortcut
    shortcut.add('ctrl+enter', function () {
        var isFocused = ticketInput.editing.view.document.isFocused;
        if (isFocused == true) {
            var data = ticketInput.getData();
            if (data != '') {
                var message = data.substring(0, data.length - 13);
                sendMessage(message);
            }
        }
    });

});