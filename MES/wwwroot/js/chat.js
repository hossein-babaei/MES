"use strict";

var connection = new signalR.HubConnectionBuilder().withUrl("/chatHub").build();

connection.on("UserStatus", function (status, userId) {
    var userTag = $('#' + userId);
    if (userTag.length > 0) {
        if (status) {
            userTag.find('.online-status').removeClass('offline').addClass('online');
        } else {
            userTag.find('.online-status').removeClass('online').addClass('offline');
        }
    }
});

connection.on("ReceiveMessage", function (message, userId) {
    if ($('#' + userId).hasClass('active')) {
        $('#chat-content .card-body').append(message);
        $('#chat-content .card-body').animate({ scrollTop: $('#chat-content .card-body')[0].scrollHeight }, 1000);
    } else {
        var now = new Date();
        $('#' + userId).find('small').text(now.getHours() + ':' + now.getMinutes());
        var html = $('#' + userId).html();
        $('#' + userId).remove();
        $('#chat-sidebar .list-group').prepend(html);
    }
});

async function start() {
    try {
        await connection.start().catch(function (err) {
            return console.error(err.toString());
        });
        console.log('connected');

        const activeItem = $('#chat-sidebar .list-group-item.active');
        if (activeItem.length > 0) {
            try {
                await connection.invoke('JoinGroup', JSON.stringify(activeItem.data('message-room-id')));
            } catch (err) {
                console.error(err);
            }
        }

    } catch (e) {
        console.log(e);
        setTimeout(() => start(), 5000);
    }
}

connection.onclose(async () => { await start(); });

start();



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
        //get curent active item and removing user from the group
        RemoveFromGroup($('#chat-sidebar .list-group-item.active').data('message-room-id'));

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

                //adding user to the group
                AddToGroup(messgeRoomId);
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
                $('#chat-content .card-body').append('<div class="chat-ballon self"><p class="mb-1">' + msg + '</p><small>' + now.getHours() + ':' + now.getMinutes() + '</small><span class="ml-1"><img width="10" src="/img/tick.svg" /></span></div>');
                $('#chat-content .card-body').animate({ scrollTop: $('#chat-content .card-body')[0].scrollHeight }, 1000);

                //send message to users
                connection.invoke("SendMessageToGroup", JSON.stringify(activeItem.data('message-room-id')), '<div class="chat-ballon other"><p class="mb-1">' + msg + '</p><small>' + now.getHours() + ':' + now.getMinutes() + '</small></div>');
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

                $('.chat-ballon small').each(function () {
                    var t = $(this);
                    var d = new Date(t.data('year'), parseInt(t.data('month')) - 1, t.data('day'), t.data('hour'), t.data('minute'), t.data('second'));

                    setInterval(function () {
                        myTimer(d, t);
                    }, 1000);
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

    $('#chat-sidebar .list-group-item').each(function () {
        var t = $(this).find('small');
        var d = new Date(t.data('year'), parseInt(t.data('month')) - 1, t.data('day'), t.data('hour'), t.data('minute'), t.data('second'));

        setInterval(function () {
            myTimer(d, t);
        }, 1000);
    });
});

function myTimer(dateToCompare, tag) {
    var now = new Date();
    var timespan = now.getTime() - dateToCompare.getTime(); //in miliseconds
    var minutes = Math.ceil(timespan / 60000); //convert to minutes

    if (minutes <= 1) {
        tag.text('Just now');
    } else if (minutes <= 60) {
        tag.text(minutes + ' minutes ago');
    } else if (minutes <= 1440) {// convert to hours
        tag.text(Math.ceil(minutes / 60) + ' hours ago'); 
    } else {// convert to days
        tag.text(Math.ceil(minutes / 1440) + ' days ago ' + dateToCompare.getHours() + ':' + dateToCompare.getHours());
    }
    console.log(minutes);
}

async function AddToGroup(roomId) {
    try {
        await connection.invoke("JoinGroup", JSON.stringify(roomId));
    } catch (err) {
        console.error(err);
    }
}

async function RemoveFromGroup(roomId) {
    try {
        await connection.invoke("LeaveGroup", JSON.stringify(roomId));
    } catch (err) {
        console.error(err);
    }
}