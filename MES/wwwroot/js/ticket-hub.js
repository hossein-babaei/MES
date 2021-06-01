const dialog = $('#ticket-dialog');

var ticketConnection = new signalR.HubConnectionBuilder().withUrl("/ticket-hub").build();

async function start() {
    try {
        await ticketConnection.start().catch(function (err) {
            return console.error(err.toString());
        });
        console.log(ticketConnection.connectionState);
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

$('#support-button').on('click', function () {
    $.ajax({
        type: 'POST',
        url: '/SupportTicketing/GetTicketDialog',
        data: {},
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            dialog.html(r);
            dialog.fadeIn(300);
            $('#support-button').animate({ 'opacity': '0' }, 100);
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
});

dialog.on('click', '.close', function () {
    dialog.fadeOut(300);
    $('#support-button').animate({ 'opacity': '1' }, 400);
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
            }, 400);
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
            funcSelect.append('<option value="' + v.id + '">' + v.title + '</option>');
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
                    dialog.find('footer').html('<div class="d-flex"><div class= "flex-grow-1"><textarea data-room-id="' + r.roomId + '" placeholder="' + $('#translate-type-here').val() + '"></textarea></div><div class="ml-3"><i class="icons font-2xl cui-paperclip d-inline-block"></i><input id="ticket-dialog-attachment-input" type="file" /></div></div>')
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
        dialog.find('footer .ml-3').html('<i class="icons font-2xl cui-paperclip d-inline-block"></i><input id="ticket-dialog-attachment-input" type="file" />');
    } else {
        dialog.find('footer .ml-3').html('<i class="icons font-2xl cui-cursor d-inline-block" role="button" onclick="sendNewTicketMessage()">');
    }
}

function textAreaKeyDown(e) {
    e = e || window.event;

    var code = e.keyCode;
    if (code == 13) {
        e.preventDefault();
        sendNewTicketMessage();
    }
}

dialog.on('change', '#ticket-dialog-attachment-input', function () {
    
});

function sendNewTicketMessage() {
    var textArea = dialog.find('footer textarea');
    var text = textArea.val();
    if ($.trim(text) != '') {
        $.ajax({
            type: 'POST',
            url: '/SupportTicketing/SaveMessage',
            data:
            {
                'roomId': textArea.data('room-id'),
                'message': text
            },
            dataType: 'json',
            success: function (r) {

                dialog.find('.body').append('<div class="clearfix"><div class="msg-ballon self">' + text + '</div></div>');
                dialog.find('.body').animate({ scrollTop: dialog.find('.body')[0].scrollHeight }, 1000);
                textArea.val('');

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
            }, 400);
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
}