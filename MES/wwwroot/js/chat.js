////"use strict";

////var connection = new signalR.HubConnectionBuilder().withUrl("/chatHub").build();

////connection.on("UserStatus", function (firstName, lastName, connId, status, userId) {
////    var userTag = $('#' + userId);
////    if (status) {
////        userTag.find('.online-status').removeClass('offline').addClass('online');
////    } else {
////        userTag.find('.online-status').removeClass('online').addClass('offline');
////    }
////});

////async function start() {
////    try {
////        await connection.start().catch(function (err) {
////            return console.error(err.toString());
////        });
////        console.log('connected');
////    } catch (e) {
////        console.log(e);
////        setTimeout(() => start(), 5000);
////    }
////}

////connection.onclose(async () => { await start(); });

////start();



function toggleSidebar() {
    $('#chat-sidebar').toggleClass('sm-hidden');
}


function onAdditionalData() {
    return {
        text: $("#Users").val()
    };
}
//function onChange() {
//    alert($('#UserId').val());
//}

function UserSelect(e) {
    var DataItem = this.dataItem(e.item.index());
    /*$('#UserId').val(DataItem.Id);*/

    const userId = DataItem.Id;

    $.ajax({
        type: 'POST',
        url: '/Home/IsUserInHistory',
        data: { 'userId': userId },
        dataType: 'json',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            if (r) {
                selectChatRemote(userId);
            } else {
                openNewChat(userId);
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

function selectChatRemote(userId) {
    $('#chat-sidebar .list-group-item').removeClass('active');
    $('#' + userId).addClass('active');

    $.ajax({
        type: 'POST',
        url: '/Home/ChatHistory',
        data: { 'messageRoomId': $('#' + userId).data('message-room-id'), 'userId': userId },
        dataType: 'html',
        //beforeSend: function () {
        //    preloader();
        //},
        success: function (r) {
            $('#chat-content .card-body').html(r);
            $('#chat-content .user-name').text($('#chat-content #chat-partner-name').val());
            $('#chat-content .card-body').animate({ scrollTop: $('#chat-content .card-body')[0].scrollHeight }, 500);
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        //complete: function () {
        //    preloader();
        //}
    });
}

function openNewChat(userId) {
    $.ajax({
        type: 'POST',
        url: '/Home/GetUserInfoForNewRoom',
        data: { 'userId': userId },
        dataType: 'json',
        //beforeSend: function () {
        //    preloader();
        //},
        success: function (r) {
            if ($('#chat-sidebar .list-group-item').length == 0) {
                $('#no-room').remove();
            } else {
                $('#chat-sidebar .list-group-item').removeClass('active');
            }
            $('#chat-sidebar .list-group').prepend('<a id="' + r.Id + '" data-message-room-id="" href="#" class="list-group-item list-group-item-action active"><div class="row"><div class="col-auto"><span class="online-status online"></span><img src="/img/user-icon.png" class="user-avatar" /></div><div class="col"><h5 class="mb-1">' + r.Name + '</h5></div></div></a>');
            $('#chat-content .card-body').html('');
            /*$('#chat-content .user-avatar')*/
            $('#chat-content .card-header .user-name').text(r.Name);
            $('#chat-input').focus();
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        //complete: function () {
        //    preloader();
        //}
    });
}

$('#chat-sidebar .list-group-item').on('click', function (e) {
    e.preventDefault();
    if ($(this).hasClass('active')) {
        return false;
    } else {
        $('#chat-sidebar .list-group-item').removeClass('active');
        $(this).addClass('active');

        const messgeRoomId = $(this).data('message-room-id'), userId = $(this).attr('id');
        $.ajax({
            type: 'POST',
            url: '/Home/ChatHistory',
            data: { 'messageRoomId': messgeRoomId, 'userId': userId },
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                $('#chat-content .card-body').html(r);
                $('#chat-content .user-name').text($('#chat-content #chat-partner-name').val());
                $('#chat-content .card-body').animate({ scrollTop: $('#chat-content .card-body')[0].scrollHeight }, 500);
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                preloader();
            }
        });
    }
});

$('#chat-send-btn').on('click', function (e) {
    e.preventDefault();
    var thsiBtn = $(this);

    const activeItem = $('#chat-sidebar .list-group-item.active');
    if (activeItem.length == 0) {
        return false;
    }
    var chatPartnerId = activeItem.attr('id');
    var msg = $('#chat-input').val();

    if ($.trim(msg) != '') {
        $.ajax({
            type: 'POST',
            url: '/Home/SaveMessage',
            data:
            {
                'roomId': activeItem.data('message-room-id'),
                'message': msg,
                'chatPartnerId': chatPartnerId
            },
            dataType: 'json',
            beforeSend: function () {
                thsiBtn.attr('disabled', true);
                $('#chat-input').attr('disabled', true);
            },
            success: function (r) {
                $('#chat-input').val('');
                activeItem.data('message-room-id', r);
                var now = new Date();
                $('#chat-content .card-body').append('<div class="chat-ballon self"><p class="mb-1">' + msg + '</p><small>' + now.getHours() + ':' + now.getMinutes() + '</small></div>');
                $('#chat-content .card-body').animate({ scrollTop: $('#chat-content .card-body')[0].scrollHeight }, 1000);
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                thsiBtn.attr('disabled', false);
                $('#chat-input').attr('disabled', false);
            }
        });
    }
});

$(document).ready(function () {
    const activeItem = $('#chat-sidebar .list-group-item.active');

    if (activeItem.length > 0) {

        const messgeRoomId = activeItem.data('message-room-id'), userId = activeItem.attr('id');

        $.ajax({
            type: 'POST',
            url: '/Home/ChatHistory',
            data: { 'messageRoomId': messgeRoomId, 'userId': userId },
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                $('#chat-content .card-body').html(r);
                $('#chat-content .user-name').text($('#chat-content #chat-partner-name').val());
                $('#chat-content .card-body').animate({ scrollTop: $('#chat-content .card-body')[0].scrollHeight }, 500);
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                preloader();
            }
        });
    }
});