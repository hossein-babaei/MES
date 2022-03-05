const dialog = $('#ticket-dialog');

var ticketConnection = new signalR.HubConnectionBuilder().withUrl("/ticket-hub").build();

async function start() {
    try {
        await ticketConnection.start().catch(function (err) {
            return console.error(err.toString());
        });
        console.log('connected to /ticket-hub');

        if (ticketConnection.connectionState == 'Connected') {
            if (roomId != undefined) {
                try {
                    await ticketConnection.invoke('JoinGroup', JSON.stringify(roomId));

                } catch (err) {
                    console.error(err);
                }
            }
        }

    } catch (e) {
        console.log(e);
        setTimeout(() => start(), 5000);
    };
};

ticketConnection.onclose(async () => { await start() });

start();

ticketConnection.on('DialogMessage', function (message, roomId) {

    if (url.includes('/SupportTicketing/TicketDetail')) {
        return false;
    }

    if (dialog.hasClass('invisible')) {
        //in this case, dialog is closed and we must append unread counter to support button
        var badge = $('#support-btn-badge');
        var currentQuantity = parseInt(badge.text());
        badge.text(currentQuantity + 1);

        if (!badge.hasClass('visible')) {
            badge.addClass('visible');
            badge.fadeIn(200);
        }

    } else if (dialog.find('.list-body').length > 0) {

        //in this case we have list of open tickets and we must update the list
        var listItem = $('#li-' + roomId);

        if (listItem.length > 0) {
            var now = new Date();
            listItem.find('.font-xxs').html(fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + '<br />' + fTimeSimple.format(now));
            var newListItem = listItem.get(0).outerHTML;
            listItem.remove();
            dialog.find('.list-body .list-group').prepend(newListItem);
        }

    } else if (dialog.find('> div.body').length > 0) {
        //in this case the user is in chat
        dialog.find('.body').append('<div class="clearfix"><div class="msg-ballon other">' + message + '</div></div>');
        dialog.find('.body').animate({ scrollTop: dialog.find('.body')[0].scrollHeight }, 1000);
    }
});

ticketConnection.on('BuildDialogMessageWithAttachment', function (realFileName, fileUrl, roomId) {

    if (url.includes('/SupportTicketing/TicketDetail')) {
        return false;
    }

    if (dialog.hasClass('invisible')) {
        //in this case, dialog is closed and we must append unread counter to support button
        var badge = $('#support-btn-badge');
        var currentQuantity = parseInt(badge.text());
        badge.text(currentQuantity + 1);

        if (!badge.hasClass('visible')) {
            badge.addClass('visible');
            badge.fadeIn(200);
        }

    } else if (dialog.find('> div.list-body').length > 0) {

        //in this case we have list of open tickets and we must update the list
        var listItem = $('#li-' + roomId);

        if (listItem.length > 0) {
            var now = new Date();
            listItem.find('.font-xxs').html(fYear.format(now) + '/' + fMonth.format(now) + '/' + fDay.format(now) + '<br />' + fTimeSimple.format(now));
            var html = listItem.get(0).outerHTML;
            listItem.remove();
            dialog.find('.list-body .list-group').prepend(html);
        }

    } else if (dialog.find('> div.body').length > 0) {
        //in this case the user is in chat
        dialog.find('.body').append('<div class="clearfix"><div class="msg-ballon other"><div class="mb-1"><a href="' + fileUrl + '" class="btn btn-outline-dark btn-sm rounded-circle mr-2"><i class="fa fa-download"></i></a><a href="' + fileUrl + '">' + realFileName + '</a></div></div></div>');
        dialog.find('.body').animate({ scrollTop: dialog.find('.body')[0].scrollHeight }, 1000);
    }
});

function getTicketDialog() {
    $.ajax({
        type: 'POST',
        url: '/SupportTicketing/GetTicketDialog',
        data: {},
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            dialog.find('> *').each(function (i, v) {
                $(v).animate({ 'opacity': '0' }, 400);
            });

            setTimeout(function () {

                dialog.html(r);

                if ($('.select2-single').length > 0) {
                    $('.select2-single').select2(
                        {
                            width: '100%',
                            theme: 'bootstrap'
                        }
                    );
                }

                dialog.fadeIn(300);
                $('#support-button').animate({ 'opacity': '0' }, 100);

                dialog.find('> *').each(function (i, v) {
                    $(v).animate({ 'opacity': '1' }, 400);
                });

                dialog.removeClass('invisible');
                $('#support-btn-badge').removeClass('visible').fadeOut(100);


                dialog.find('.body').scroll(function () {
                    dialogScroll(this);
                });

            }, 420);
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
}

$('#support-button').on('click', function () {

    if (url.includes('/SupportTicketing/TicketDetail')) {
        return false;
    }

    getTicketDialog();
});

dialog.on('click', '.close', function () {
    dialog.fadeOut(300);
    $('#support-button').animate({ 'opacity': '1' }, 400);
    dialog.addClass('invisible');
});

dialog.on('click', '#new-ticket-from-dialog', function () {
    $.ajax({
        type: 'POST',
        url: '/SupportTicketing/GetNewTicketFormDialog',
        data: {},
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            dialog.find('> *').each(function (i, v) {
                $(v).animate({ 'opacity': '0' }, 400);
            });
            setTimeout(function () {
                dialog.html(r);

                $('.select2-single').select2(
                    {
                        width: '100%',
                        theme: 'bootstrap'
                    }
                );

                dialog.find('> *').each(function (i, v) {
                    $(v).animate({ 'opacity': '1' }, 400);
                });
            }, 420);
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
});

function getDialogFunctions(t) {
    preloader();

    $.post($(t).data('url'), { 'subModuleId': $(t).val() }, function (r) {
        var funcSelect = dialog.find('#FunctionId');
        funcSelect.html('');
        $.each(r, function (i, v) {
            funcSelect.append('<option value="' + v.Id + '">' + v.Title + '</option>');
        });
    }, 'json').then(function () {
        preloader();
    });
}

function createNewTicket() {
    var form = dialog.find('form');
    if ($.trim(form.find('#Subject').val()) != '') {
        var text = dialog.find('footer textarea').val();
        if ($.trim(text) != '') {
            var data = form.serialize();
            data += ('&Content=' + text);

            $.ajax({
                type: 'POST',
                url: '/SupportTicketing/SaveNewTicketFromDialog',
                data: data,
                dataType: 'json',
                beforeSend: function () {
                    preloader();
                },
                success: function (r) {
                    notify(r.msg, 'success');
                    dialog.find('header > span').text(r.subject);
                    dialog.find('.body').html('<div class="clearfix"><div class="msg-ballon self">' + text + '</div></div>');
                    if (isRtl == 1) {
                        dialog.find('footer').html('<div class="d-flex"><div class= "flex-grow-1"><textarea data-room-id="' + r.roomId + '" data-receiver="' + r.receiverId + '" onkeyup="textareaKeyUp(this)" onkeydown="textAreaKeyDown(event)" placeholder="' + translate('Type here...') + '"></textarea></div><div id="ticket-btn-wrapper" class="mr-3"><i class="icons font-2xl cui-paperclip d-inline-block"></i><input id="ticket-dialog-attachment-input" type="file" /></div></div>');
                    } else {
                        dialog.find('footer').html('<div class="d-flex"><div class= "flex-grow-1"><textarea data-room-id="' + r.roomId + '" data-receiver="' + r.receiverId + '" onkeyup="textareaKeyUp(this)" onkeydown="textAreaKeyDown(event)" placeholder="' + translate('Type here...') + '"></textarea></div><div id="ticket-btn-wrapper" class="ml-3"><i class="icons font-2xl cui-paperclip d-inline-block"></i><input id="ticket-dialog-attachment-input" type="file" /></div></div>');
                    }
                    setTimeout(function () {
                        dialog.find('.body').html('<div class="clearfix"><div class="msg-ballon other">' + r.defaultMessage + '</div></div>');
                    }, 2000);
                },
                error: function (e) {
                    notify(e.responseText, 'error');
                },
                complete: function () {
                    preloader();
                }
            });

        } else {
            dialog.find('footer textarea').focus();
        }
    } else {
        form.find('#Subject').focus();
    }
}

function textareaKeyUp(t) {
    var textLength = $(t).val().length;
    if (textLength == 0) {
        dialog.find('footer #ticket-btn-wrapper').html('<i class="icons font-2xl cui-paperclip d-inline-block"></i><input id="ticket-dialog-attachment-input" type="file" />');
    } else {
        dialog.find('footer #ticket-btn-wrapper').html('<i class="icons font-2xl cui-cursor d-inline-block" role="button" onclick="sendNewTicketMessage()">');
    }
}

function textAreaKeyDown(e) {
    e = e || window.event;

    var code = e.keyCode;
    if (code == 13) {
        e.preventDefault();
        var roomId = dialog.find('footer textarea').data('room-id');
        if (roomId == undefined) {
            createNewTicket();
        } else {
            sendNewTicketMessage();
        }
    }
}

var tagId;
dialog.on('change', '#ticket-dialog-attachment-input', function (e) {
    var fileName = $(this).val();
    var fileNameArray = fileName.split('\\');
    var realFileName = fileNameArray[fileNameArray.length - 1];

    var roomId = dialog.find('footer textarea').data('room-id');
    var formData = new FormData();
    formData.append('roomId', roomId)
    formData.append('file', $(this).prop('files')[0]);

    //creating chat balloon
    tagId = realFileName.replace('.', '-').replace(' ', '-') + '-' + roomId;

    dialog.find('.body').append('<div class="clearfix"><div id="' + tagId + '" class="msg-ballon self"><div class="mb-1"><a class="btn btn-outline-dark btn-sm rounded-circle mr-2"><i class="fa fa-download"></i></a><a>' + realFileName + '</a></div><div class="progress" style="height: 2px; display: none"><div class="progress-bar" role="progressbar" style="width: 0" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100"></div></div></div>');

    dialog.find('.body').animate({ scrollTop: dialog.find('.body')[0].scrollHeight }, 1000);
    //end

    //creating and sending request
    var ajax = new XMLHttpRequest();

    ajax.onreadystatechange = function () {
        if (ajax.readyState == 4) {

            //parsing response to JSON object
            var response = JSON.parse(readBody(ajax));
            console.log(response);

            //sending to receivers
            ticketConnection.invoke("SendFileToPage", JSON.stringify(roomId), realFileName, response.downloadLink);

            ticketConnection.invoke("SendFileToDialog", dialog.find('footer textarea').data('receiver'), realFileName, response.downloadLink, roomId);


            //updating link of file in sender browser
            $('#' + tagId + ' a').each(function () {
                $(this).attr('href', response.downloadLink);
            });


            dialog.find('.body').scroll(function () {
                dialogScroll(this);
            });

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
    notify(translate('Your file has been uploaded successfully'), 'success');
    $('#' + tagId + ' .progress').fadeOut(700);
}
function transferFailed() {
    notify(translate('An error occurred while transferring the file'), 'error');
    setTimeout(function () {
        $('#' + tagId).remove();
    }, 1000)
}

function sendNewTicketMessage() {
    var textArea = dialog.find('footer textarea');
    var roomId = textArea.data('room-id');
    var text = textArea.val();
    if ($.trim(text) != '') {
        $.ajax({
            type: 'POST',
            url: '/SupportTicketing/SaveMessage',
            data:
            {
                'roomId': roomId,
                'message': text
            },
            dataType: 'json',
            success: function (r) {

                dialog.find('.body').append('<div class="clearfix"><div class="msg-ballon self">' + text + '</div></div>');
                dialog.find('.body').animate({ scrollTop: dialog.find('.body')[0].scrollHeight }, 1000);
                textArea.val('');

                ticketConnection.invoke("SendTextMessageToPage", JSON.stringify(roomId), text);

                ticketConnection.invoke("SendToDialog", textArea.data('receiver'), text, roomId);

                dialog.find('.body').scroll(function () {
                    dialogScroll(this);
                });

            },
            error: function (e) {
                notify(e.responseText, 'error');
            }
        });
    } else {
        textArea.focus();
    }
}

function showTicketConversation(roomId) {
    $.ajax({
        type: 'POST',
        url: '/SupportTicketing/GetTicketConversation',
        data: { 'rowId': roomId },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            dialog.find('> *').each(function (i, v) {
                $(v).animate({ 'opacity': '0' }, 400);
            });
            setTimeout(function () {
                dialog.html(r);

                dialog.find('.body').animate({ scrollTop: dialog.find('.body')[0].scrollHeight }, 10);

                dialog.find('> *').each(function (i, v) {
                    $(v).animate({ 'opacity': '1' }, 400);
                });

                dialog.find('.body').scroll(function () {
                    dialogScroll(this);
                });

            }, 420);
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
}

function backToOpenTicketList() {
    getTicketDialog();
}

function closeTicketPrompt() {
    dialog.find('header .end-prompt').fadeIn(250);
}

function closeTicketDeny() {
    dialog.find('header .end-prompt').fadeOut(250);
}

function colseTicketConfirm() {
    $.ajax({
        type: 'POST',
        url: '/SupportTicketing/CloseTicketAjax',
        data: { 'rowId': dialog.find('footer textarea').data('room-id') },
        dataType: 'json',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            if (r.status == 'success') {
                notify(r.msg, r.status);
                dialog.fadeOut(300);
                $('#support-button').animate({ 'opacity': '1' }, 400);
            }
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
}

function ticketPager(roomId, pageNum, button) {
    $.ajax({
        type: 'POST',
        url: '/SupportTicketing/GetTicketConversationWithPage',
        data: { 'rowId': roomId, 'p': pageNum },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            //removing button
            $(button).parent().remove();
            //getting the last scroll position of messages container
            var lastHeight = dialog.find('.body')[0].scrollHeight;
            //prepending new messages
            dialog.find('.body').prepend(r);
            //scrolling to the last position
            dialog.find('.body')[0].scrollTop = dialog.find('.body')[0].scrollHeight - lastHeight;

            dialog.find('.body').scroll(function () {
                dialogScroll(this);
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

function dialogScroll(t) {
    var scrollBottom = $(t)[0].scrollHeight - ($(t).scrollTop() + $(t).innerHeight());
    if (scrollBottom > 200) {
        $('#to-bottom-ticket-dialog').fadeIn(300);
    } else {
        $('#to-bottom-ticket-dialog').fadeOut(300);
    }
}

function toBottomDialog() {
    dialog.find('.body').animate({ scrollTop: dialog.find('.body')[0].scrollHeight }, 250);
}