"use strict";

var chatInput;
var chatTimers = [];
var sidebarTimers = [];
const ckEditorLanguage = $('#ckeditor-lang').val(), sendBtn = $('#chat-send-btn'), thisUserId = $('#this-user-id').val();

//-------------ckeditor init-------------------
ClassicEditor
    .create(document.querySelector('#chat-input'), {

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
        chatInput = editor;
    })
    .catch(error => {
        console.error('Oops, something went wrong!');
        console.error('Please, report the following error on https://github.com/ckeditor/ckeditor5/issues with the build id and the error stack trace:');
        console.warn('Build id: e6i8wt74a172-hhzo9gg92mia');
        console.error(error);
    });
//-------------ckeditor init-------------------

var connection = new signalR.HubConnectionBuilder().withUrl("/chat-hub").build();

//UserStatus real time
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

//SetClientMessgeRead real time
connection.on("SetClientMessgeRead", function () {
    var unreadMessages = $('#chat-content .chat-ballon .unread');
    if (unreadMessages.length > 0) {
        unreadMessages.each(function (i, v) {
            $(v).append(' <span></span> <img class="second-tick" width="10" src="/img/tick.svg" />');
            $(v).removeClass('unread').addClass('read');
        });
    }
})

//ReceiveMessage real time
connection.on("ReceiveMessage", function (message, itemId) {
    if ($('#' + itemId).hasClass('active')) {
        $('#chat-content .card-body').append(message);
        $('#chat-content .card-body').animate({ scrollTop: $('#chat-content .card-body')[0].scrollHeight }, 1000);
        setTimerForChatBallon();
    }
});

//UpdateSidebar real time
connection.on("UpdateSidebar", function (roomId, itemId) {
    var sidebarItem = $('#' + itemId);
    if (sidebarItem.length > 0) {

        var itemRoomId = sidebarItem.data('message-room-id');

        if (itemRoomId == roomId) {


            if (!sidebarItem.hasClass('active')) {
                var unreadQuantityBadge = sidebarItem.find('.unread-badge');
                if (unreadQuantityBadge.length == 0) {
                    sidebarItem.prepend('<div class="unread-badge badge badge-secondary">1</div>');
                } else {
                    var currentUnread = parseInt(unreadQuantityBadge.text());
                    unreadQuantityBadge.text(currentUnread + 1);
                }
            }


            var now = new Date();
            var newTime = '<small data-year="' + now.getFullYear() + '" data-month="' + (parseInt(now.getMonth()) + 1) + '" data-day="' + now.getDate() + '" data-hour="' + now.getHours() + '" data-minute="' + now.getMinutes() + '" data-second="' + now.getSeconds() + '">' + translate('Just now') + '</small>';

            //clearing timer interval from old timer
            clearInterval(sidebarItem.find('small').data('timer'));

            sidebarItem.find('small').remove();
            sidebarItem.find('.row > div.col').append(newTime);

            var html = sidebarItem.get(0).outerHTML;
            sidebarItem.remove();
            $('#chat-sidebar .list-group').prepend(html);

            var newTimer = setInterval(function () {
                myTimer(now, $('#' + itemId + ' small'));
            }, 1000);
            $('#' + itemId + ' small').data('timer', newTimer);

            //click listener
            $('#' + itemId).on('click', function (e) {
                e.preventDefault();
                sidebarClick(this);
            });
        }
    }
})

async function start() {
    try {
        await connection.start().catch(function (err) {
            return console.error(err.toString());
        });
        console.log('connected');

        const activeItem = $('#chat-sidebar .list-group-item.active');
        if (activeItem.length > 0) {

            try {
                var roomId = activeItem.data('message-room-id');

                await connection.invoke('JoinGroup', JSON.stringify(roomId));
                $.post('/Chat/SetUserRoomStatus', { 'roomRowId': roomId }, function (r) { }, 'json');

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

async function CallForRead(roomId) {
    try {
        await connection.invoke("SetClientMessgeRead", JSON.stringify(roomId));
    } catch (err) {
        console.error(err);
    }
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

//-------------timer-------------------
function myTimer(dateToCompare, tag) {
    var now = new Date();
    var timespan = now.getTime() - dateToCompare.getTime(); //in milliseconds
    var minutes = Math.floor(timespan / 60000); //convert to minutes

    if (minutes < 1) {
        tag.text(translate('Just now'));
    } else if (minutes <= 60) {
        tag.text(minutes + ' ' + translate('minutes ago'));
    } else if (minutes <= 1440) {// convert to hours
        tag.text(Math.floor(timespan / 3600000) + ' ' + translate('hours ago'));
    } else {// convert to days
        var hours = dateToCompare.getHours();
        var minutes = dateToCompare.getMinutes();
        if (hours < 10) {
            hours = '0' + hours;
        }
        if (minutes < 10) {
            minutes = '0' + minutes;
        }
        tag.text(Math.floor(timespan / 86400000) + ' ' + translate('days ago') + ' ' + hours + ':' + minutes);
    }
}
//-------------timer-------------------

function setTimerForChatBallon() {
    $('.chat-ballon small:not(.has-timer)').each(function () {
        var t = $(this);
        var d = new Date(t.data('year'), parseInt(t.data('month')) - 1, t.data('day'), t.data('hour'), t.data('minute'), t.data('second'));

        var timer = setInterval(function () {
            myTimer(d, t);
            t.addClass('has-timer');
        }, 1000);

        chatTimers.push(timer);
    });
}

function toggleSidebar() {
    $('#chat-sidebar').toggleClass('sm-hidden');
}

$('.select-single').select2({ width: '100%' });

$('#autocomplete-type').on('change', (e) => {
    var filterType = $(e.target).val();
    $('.ajax-select').data('params', `[type:${filterType}]`);
    resetSelect2Ajax('.ajax-select');

    $('.ajax-select').on('select2:select', function (e) {
        userSelect('.ajax-select');
    });
});

$('.ajax-select').on('select2:select', function (e) {
    userSelect('.ajax-select');
});

function userSelect(selector) {
    var searchType = $('#autocomplete-type').val();
    var id = $(selector).val();

    var url = "/Chat/IsUserInHistory";
    if (searchType == 'Group') {
        url = "/Chat/IsGroupInChat";
    }

    $.ajax({
        type: 'POST',
        url: url,
        data: { 'id': id },
        dataType: 'json',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            if (searchType == 'Group') {
                if (r) {
                    selectChatRemote(id, searchType);
                }
            } else {
                if (r) {
                    selectChatRemote(id, searchType);
                } else {
                    openNewChat(id);
                }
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

function goToUserChat(event, userId) {

    event.preventDefault();

    if (userId == thisUserId) {
        return false;
    }

    //if user chat exist
    if ($('#' + userId).length > 0) {
        if (!$('#' + userId).hasClass('active')) {
            selectChatRemote(userId, 'User');
        }
    } else {
        openNewChat(userId);
    }
}

function selectChatRemote(itemId, type) {
    $('#chat-sidebar .list-group-item').removeClass('active');
    $('#' + itemId).addClass('active');

    $.ajax({
        type: 'POST',
        url: '/Chat/ChatHistory',
        data: { 'messageRoomRowId': $('#' + itemId).data('message-room-id'), 'itemId': itemId, 'type': type },
        dataType: 'html',
        success: function (r) {
            $('#chat-content .card-body').html(r);
            $('#chat-content .user-name').text($('#chat-content #chat-partner-name').val());
            var avatar = $('#chat-content #chat-partner-avatar').val();
            if (avatar != '') {
                if (type == 'Group')
                    $('#chat-content .user-avatar').prop('src', '/img/chat-groups/' + avatar);
                else
                    $('#chat-content .user-avatar').prop('src', '/img/avatar/' + avatar);
            } else {
                if (type == 'Group')
                    $('#chat-content .user-avatar').prop('src', '/img/group-chat.png');
                else
                    $('#chat-content .user-avatar').prop('src', '/img/user-icon.png');
            }

            $('#chat-content .card-body').animate({ scrollTop: $('#chat-content .card-body')[0].scrollHeight }, 500);
        },
        error: function (e) {
            notify(e.responseText, 'error');
        }
    });
}

function openNewChat(userId) {
    $.ajax({
        type: 'POST',
        url: '/Chat/GetUserInfoForNewRoom',
        data: { 'userId': userId },
        dataType: 'json',
        success: function (r) {
            if ($('#chat-sidebar .list-group-item').length == 0) {
                $('#no-room').remove();
            } else {
                $('#chat-sidebar .list-group-item').removeClass('active');
            }

            if (r.Avatar == '' || r.Avatar == null) {
                $('#chat-sidebar .list-group').prepend('<a id="' + r.Id + '" data-message-room-id="" href="#" class="list-group-item list-group-item-action active"><div class="row"><div class="col-auto"><span class="online-status online"></span><img src="/img/user-icon.png" class="user-avatar" /></div><div class="col"><h5 class="mb-1">' + r.Name + '</h5></div></div></a>');
                $('#chat-content .user-avatar').prop('src', '/img/user-icon.png');
            } else {
                $('#chat-sidebar .list-group').prepend('<a id="' + r.Id + '" data-message-room-id="" href="#" class="list-group-item list-group-item-action active"><div class="row"><div class="col-auto"><span class="online-status online"></span><img src="/img/avatar/' + r.Avatar + '" class="user-avatar" /></div><div class="col"><h5 class="mb-1">' + r.Name + '</h5></div></div></a>');
                $('#chat-content .user-avatar').prop('src', '/img/avatar/' + r.Avatar);
            }

            $('#chat-content .card-body').html('');
            $('#chat-content .card-header .user-name').text(r.Name);
            $('#chat-input').focus();
        },
        error: function (e) {
            notify(e.responseText, 'error');
        }
    });
}

$('#chat-sidebar .list-group-item').on('click', function (e) {
    e.preventDefault();
    sidebarClick(this);
});

function sidebarClick(tag) {
    var clickedItem = $(tag);
    if (clickedItem.hasClass('active')) {
        return false;
    } else {
        //get current active item and removing user from the group
        RemoveFromGroup($('#chat-sidebar .list-group-item.active').data('message-room-id'));

        $('#chat-sidebar .list-group-item').removeClass('active');
        clickedItem.addClass('active');

        const messgeRoomId = clickedItem.data('message-room-id'), itemId = clickedItem.attr('id'), type = clickedItem.data('type');
        $.ajax({
            type: 'POST',
            url: '/Chat/ChatHistory',
            data: { 'messageRoomRowId': messgeRoomId, 'itemId': itemId, 'type': type },
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {

                $.each(chatTimers, function (i, v) {
                    clearInterval(v);
                });

                chatTimers = [];

                $('#chat-content .card-body').html(r);
                $('#chat-content .user-name').text($('#chat-content #chat-partner-name').val());
                var avatar = $('#chat-content #chat-partner-avatar').val();
                if (avatar != '') {
                    if (type == 'Group') {
                        $('#chat-content .user-avatar').prop('src', '/img/chat-groups/' + avatar);
                    } else {
                        $('#chat-content .user-avatar').prop('src', '/img/avatar/' + avatar);
                    }
                } else {
                    if (type == 'Group') {
                        $('#chat-content .user-avatar').prop('src', '/img/group-chat.png');
                    } else {
                        $('#chat-content .user-avatar').prop('src', '/img/user-icon.png');
                    }
                }

                setTimerForChatBallon();

                //scroll to unread message if exist
                var unreadMessage = $('#chat-content .unread-message');
                if (unreadMessage.length == 0) {
                    $('#chat-content .card-body').animate({ scrollTop: $('#chat-content .card-body')[0].scrollHeight }, 10);
                } else {
                    unreadMessage[0].scrollIntoView({ behavior: 'smooth' });
                }

                //adding user to the group
                AddToGroup(messgeRoomId);
                //setting the unread messages to read on the other client
                CallForRead(messgeRoomId);
                //setting status
                $.post('/Chat/SetUserRoomStatus', { 'roomRowId': messgeRoomId }, function (r) { }, 'json');

                //removing unread message quantity badge from chat sidebar active item
                var activeItemUnreads = clickedItem.find('.unread-badge');
                if (activeItemUnreads.length > 0) {
                    setTimeout(function () {
                        activeItemUnreads.fadeOut(500);
                    }, 3000);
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
}

function sendMessage(message) {
    const activeItem = $('#chat-sidebar .list-group-item.active');
    if (activeItem.length == 0) {
        return false;
    }

    var itemId = activeItem.attr('id');
    var receivers = activeItem.data('receivers');
    var type = activeItem.data('type');

    var data = {
        'roomId': activeItem.data('message-room-id'),
        'message': message,
        'itemId': itemId,
        'type': type,
        'messageReceivers': receivers
    };

    var isReplay = false;
    if ($('.reply-preview').hasClass('active')) {
        isReplay = true;
        data = {
            'roomId': activeItem.data('message-room-id'),
            'message': message,
            'itemId': itemId,
            'type': type,
            'messageReceivers': receivers,
            'replyMessageRowId': $('.reply-preview').data('row-id')
        };
        $('.reply-preview').data('row-id', '').removeClass('active').fadeOut(200);
    }

    if ($.trim(message) != '') {
        $.ajax({
            type: 'POST',
            url: '/Chat/SaveMessage',
            data: data,
            dataType: 'json',
            beforeSend: function () {
                $('#chat-send-btn').attr('disabled', true);
                chatInput.isReadOnly = true;
            },
            success: function (r) {
                chatInput.setData('');

                activeItem.data('message-room-id', r.roomId);
                var now = new Date();

                if (r.isRead == true) {
                    if (isReplay == true) {
                        var replyMessageContent = $('.reply-preview .d-none').get(0).outerHTML;
                        $('#chat-content .card-body').append('<div class="chat-ballon self">' + replyMessageContent.replace('d-none ', '') + '<div class="mb-1">' + message + '</div><small data-year="' + now.getFullYear() + '" data-month="' + (parseInt(now.getMonth()) + 1) + '" data-day="' + now.getDate() + '" data-hour="' + now.getHours() + '" data-minute="' + now.getMinutes() + '" data-second="' + now.getSeconds() + '" >' + translate('Just now') + '</small><span class="ml-1 read" onclick="getConversation()"><img width="10" src="/img/tick.svg" /> <span></span><img class="second-tick" width="10" src="/img/tick.svg" /></span></div>');
                    } else {
                        $('#chat-content .card-body').append('<div class="chat-ballon self"><div class="mb-1">' + message + '</div><small data-year="' + now.getFullYear() + '" data-month="' + (parseInt(now.getMonth()) + 1) + '" data-day="' + now.getDate() + '" data-hour="' + now.getHours() + '" data-minute="' + now.getMinutes() + '" data-second="' + now.getSeconds() + '" >' + translate('Just now') + '</small><span class="ml-1 read" onclick="getConversation()"><img width="10" src="/img/tick.svg" /> <span></span><img class="second-tick" width="10" src="/img/tick.svg" /></span></div>');
                    }
                } else {
                    if (isReplay == true) {
                        var replyMessageContent = $('.reply-preview .d-none').get(0).outerHTML;
                        $('#chat-content .card-body').append('<div class="chat-ballon self">' + replyMessageContent.replace('d-none ', '') + '<div class="mb-1">' + message + '</div><small data-year="' + now.getFullYear() + '" data-month="' + (parseInt(now.getMonth()) + 1) + '" data-day="' + now.getDate() + '" data-hour="' + now.getHours() + '" data-minute="' + now.getMinutes() + '" data-second="' + now.getSeconds() + '" >' + translate('Just now') + '</small><span class="ml-1 unread" onclick="getConversation()"><img width="10" src="/img/tick.svg" /></span></div>');
                    } else {
                        $('#chat-content .card-body').append('<div class="chat-ballon self"><div class="mb-1">' + message + '</div><small data-year="' + now.getFullYear() + '" data-month="' + (parseInt(now.getMonth()) + 1) + '" data-day="' + now.getDate() + '" data-hour="' + now.getHours() + '" data-minute="' + now.getMinutes() + '" data-second="' + now.getSeconds() + '" >' + translate('Just now') + '</small><span class="ml-1 unread" onclick="getConversation()"><img width="10" src="/img/tick.svg" /></span></div>');
                    }
                }

                $('#chat-content .card-body').animate({ scrollTop: $('#chat-content .card-body')[0].scrollHeight }, 1000);
                setTimerForChatBallon();

                //send message to users

                let userFullname = $('#user-fullname').val();
                if (isReplay == true) {
                    var replyMessageContent = $('.reply-preview .d-none').get(0).outerHTML;
                    connection.invoke("SendMessageToGroup", JSON.stringify(activeItem.data('message-room-id')), type, itemId, '<div class="chat-ballon other">' + replyMessageContent.replace('d-none ', '').replace('other', 'self') + '<div class="mb-1 chat-user-name"><a href="#" class="font-xxs">' + userFullname + '</a></div><div class="mb-1">' + message + '</div><small data-year="' + now.getFullYear() + '" data-month="' + (parseInt(now.getMonth()) + 1) + '" data-day="' + now.getDate() + '" data-hour="' + now.getHours() + '" data-minute="' + now.getMinutes() + '" data-second="' + now.getSeconds() + '">' + translate('Just now') + '</small><div class="reply-btn" onclick="reply(\'' + r.messageRowId + '\', this)"><span class="fa fa-mail-reply pointer"></span></div></div>');
                } else {
                    connection.invoke("SendMessageToGroup", JSON.stringify(activeItem.data('message-room-id')), type, itemId, '<div class="chat-ballon other"><div class="mb-1 chat-user-name"><a href="#" class="font-xxs">' + userFullname + '</a></div><div class="mb-1">' + message + '</div><small data-year="' + now.getFullYear() + '" data-month="' + (parseInt(now.getMonth()) + 1) + '" data-day="' + now.getDate() + '" data-hour="' + now.getHours() + '" data-minute="' + now.getMinutes() + '" data-second="' + now.getSeconds() + '">' + translate('Just now') + '</small><div class="reply-btn" onclick="reply(\'' + r.messageRowId + '\', this)"><span class="fa fa-mail-reply pointer"></span></div></div>');
                }

                connection.invoke("UpdateSidebar", type, itemId, activeItem.data('message-room-id'));

                //updating sidebar
                var newTime = '<small data-year="' + now.getFullYear() + '" data-month="' + (parseInt(now.getMonth()) + 1) + '" data-day="' + now.getDate() + '" data-hour="' + now.getHours() + '" data-minute="' + now.getMinutes() + '" data-second="' + now.getSeconds() + '">' + translate('Just now') + '</small>';

                $.each(sidebarTimers, function (i, v) {
                    /*alert(v);*/
                    clearInterval(v);
                });
                sidebarTimers = [];

                activeItem.find('small').remove();
                activeItem.find('.row > div.col').append(newTime);

                var html = activeItem.get(0).outerHTML;
                activeItem.remove();
                $('#chat-sidebar .list-group').prepend(html);

                $('#chat-sidebar .list-group-item').each(function () {
                    var timerTag = $(this).find('small');
                    var d = new Date(timerTag.data('year'), parseInt(timerTag.data('month')) - 1, timerTag.data('day'), timerTag.data('hour'), timerTag.data('minute'), timerTag.data('second'));
                    var newTimer = setInterval(function () {
                        myTimer(d, timerTag);
                    }, 1000);
                    sidebarTimers.push(newTimer);
                    /*alert(newTimer);*/
                    timerTag.data('timer', newTimer);
                });

                //click listener
                $('#chat-sidebar .list-group-item.active').on('click', function (e) {
                    e.preventDefault();
                    sidebarClick(this);
                });

            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                $('#chat-send-btn').attr('disabled', false);
                chatInput.isReadOnly = false;
            }
        });
    }
}

$('#chat-send-btn').on('click', function (e) {
    e.preventDefault();

    sendMessage(chatInput.getData());
});

//---------------------------------------------attachment upload---------------------------------------------
var tagId;
$('#chat-attachment-input').on('change', function (e) {
    const activeItem = $('#chat-sidebar .list-group-item.active');
    if (activeItem.length == 0) {
        return false;
    }
    //disabling send message button and ckeditor
    sendBtn.attr('disabled', true);
    chatInput.isReadOnly = true;

    var fileName = $(this).val();
    var fileNameArray = fileName.split('\\');
    var realFileName = fileNameArray[fileNameArray.length - 1];
    notify(realFileName + ' ' + translate('has been selected'), 'success');

    var roomId = activeItem.data('message-room-id');
    var itemId = activeItem.attr('id');
    var receivers = activeItem.data('receivers');
    var type = activeItem.data('type');

    var formData = new FormData();
    formData.append('itemId', itemId);
    formData.append('type', type);
    formData.append('receivers', receivers);
    formData.append('roomId', activeItem.data('message-room-id'));
    formData.append('file', $(this).prop('files')[0]);

    var isReplay = false;
    if ($('.reply-preview').hasClass('active')) {
        isReplay = true;
        formData.append('replyMessageRowId', $('.reply-preview').data('row-id'));
        $('.reply-preview').data('row-id', '').removeClass('active').fadeOut(200);
    }

    //log data
    //for (var pair of formData.entries()) {
    //    console.log(pair[0] + ', ' + pair[1]);
    //}

    //creating chat ballon
    var now = new Date();
    tagId = realFileName.replace('.', '-').replace(' ', '-') + '-' + roomId;
    var ballon = '<div class="chat-ballon self" id="' + tagId + '"><div class="mb-1"><a href="#" class="btn btn-outline-dark btn-sm rounded-circle mr-2"><i class="fa fa-download"></i></a><a href="#">' + realFileName + '</a></div><div class="progress" style="height: 2px; display: none"><div class="progress-bar" role="progressbar" style="width: 0" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100"></div></div><small data-year="' + now.getFullYear() + '" data-month="' + (parseInt(now.getMonth()) + 1) + '" data-day="' + now.getDate() + '" data-hour="' + now.getHours() + '" data-minute="' + now.getMinutes() + '" data-second="' + now.getSeconds() + '" >' + translate('Just now') + '</small><span class="ml-1 unread" onclick="getConversation()"><img width="10" src="/img/tick.svg" /></span></div>';

    if (isReplay == true) {
        var replyMessageContent = $('.reply-preview .d-none').get(0).outerHTML;
        ballon = '<div class="chat-ballon self" id="' + tagId + '">' + replyMessageContent.replace('d-none ', '') + '<div class="mb-1"><a href="#" class="btn btn-outline-dark btn-sm rounded-circle mr-2"><i class="fa fa-download"></i></a><a href="#">' + realFileName + '</a></div><div class="progress" style="height: 2px; display: none"><div class="progress-bar" role="progressbar" style="width: 0" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100"></div></div><small data-year="' + now.getFullYear() + '" data-month="' + (parseInt(now.getMonth()) + 1) + '" data-day="' + now.getDate() + '" data-hour="' + now.getHours() + '" data-minute="' + now.getMinutes() + '" data-second="' + now.getSeconds() + '" >' + translate('Just now') + '</small><span class="ml-1 unread" onclick="getConversation()"><img width="10" src="/img/tick.svg" /></span></div>';
    }

    $('#chat-content .card-body').append(ballon);
    $('#chat-content .card-body').animate({ scrollTop: $('#chat-content .card-body')[0].scrollHeight }, 1000);
    setTimerForChatBallon();
    //end

    //creating and sending request
    var ajax = new XMLHttpRequest();

    ajax.onreadystatechange = function () {
        if (ajax.readyState == 4) {

            //parsing response to JSON object
            var response = JSON.parse(readBody(ajax));
            console.log(response);

            //sending to receivers
            let userFullname = $('#user-fullname').val();
            if (isReplay == true) {
                var replyMessageContent = $('.reply-preview .d-none').get(0).outerHTML;
                connection.invoke("SendMessageToGroup", JSON.stringify(roomId), type, itemId, '<div class="chat-ballon other">' + replyMessageContent.replace('d-none ', '').replace('other', 'self') + '<div class="mb-1 chat-user-name"><a href="#" class="font-xxs">' + userFullname + '</a></div><div class="mb-1"><a href="' + response.downloadLink + '" class="btn btn-outline-dark btn-sm rounded-circle mr-2"><i class="fa fa-download"></i></a><a href="' + response.downloadLink + '">' + realFileName + '</a></div><small data-year="' + now.getFullYear() + '" data-month="' + (parseInt(now.getMonth()) + 1) + '" data-day="' + now.getDate() + '" data-hour="' + now.getHours() + '" data-minute="' + now.getMinutes() + '" data-second="' + now.getSeconds() + '" >' + translate('Just now') + '</small><div class="reply-btn" onclick="reply(\'' + response.messageRowId + '\', this)"><span class="fa fa-mail-reply pointer"></span></div></div>');
            } else {
                connection.invoke("SendMessageToGroup", JSON.stringify(roomId), type, itemId, '<div class="chat-ballon other"><div class="mb-1 chat-user-name"><a href="#" class="font-xxs">' + userFullname + '</a></div><div class="mb-1"><a href="' + response.downloadLink + '" class="btn btn-outline-dark btn-sm rounded-circle mr-2"><i class="fa fa-download"></i></a><a href="' + response.downloadLink + '">' + realFileName + '</a></div><small data-year="' + now.getFullYear() + '" data-month="' + (parseInt(now.getMonth()) + 1) + '" data-day="' + now.getDate() + '" data-hour="' + now.getHours() + '" data-minute="' + now.getMinutes() + '" data-second="' + now.getSeconds() + '" >' + translate('Just now') + '</small><div class="reply-btn" onclick="reply(\'' + response.messageRowId + '\', this)"><span class="fa fa-mail-reply pointer"></span></div></div>');
            }
            connection.invoke("UpdateSidebar", type, itemId, roomId);

            //updating link of file in sender browser
            $('#' + tagId + ' a').each(function () {
                $(this).attr('href', response.downloadLink);
            });

            //checking isRead
            if (response.isRead == true) {
                $('#' + tagId).find('.unread').append(' <span></span><img class="second-tick" width="10" src="/img/tick.svg" />');
                $('#' + tagId).find('.unread').removeClass('unread').addClass('read');
            }

            //updating sidebar
            var newTime = '<small data-year="' + now.getFullYear() + '" data-month="' + (parseInt(now.getMonth()) + 1) + '" data-day="' + now.getDate() + '" data-hour="' + now.getHours() + '" data-minute="' + now.getMinutes() + '" data-second="' + now.getSeconds() + '">' + translate('Just now') + '</small>';

            $.each(sidebarTimers, function (i, v) {
                clearInterval(v);
            });
            sidebarTimers = [];

            activeItem.find('small').remove();
            activeItem.find('.row > div.col').append(newTime);

            var html = activeItem.get(0).outerHTML;
            activeItem.remove();
            $('#chat-sidebar .list-group').prepend(html);

            $('#chat-sidebar .list-group-item').each(function () {
                var timerTag = $(this).find('small');
                var d = new Date(timerTag.data('year'), parseInt(timerTag.data('month')) - 1, timerTag.data('day'), timerTag.data('hour'), timerTag.data('minute'), timerTag.data('second'));
                var newTimer = setInterval(function () {
                    myTimer(d, timerTag);
                }, 1000);
                sidebarTimers.push(newTimer);
                timerTag.data('timer', newTimer);
            });

            //click listener
            $('#chat-sidebar .list-group-item.active').on('click', function (e) {
                e.preventDefault();
                sidebarClick(this);
            });

        }
    }

    ajax.upload.addEventListener('progress', progressHandler, false);
    ajax.addEventListener('load', completeHandler, false);
    ajax.addEventListener('error', transferFailed);
    ajax.open('POST', '/Chat/SaveMessageAttachment');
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
    //enabling send button
    sendBtn.attr('disabled', false);
    chatInput.isReadOnly = false;
}
function transferFailed() {
    notify(translate('An error occurred while transferring the file'), 'error');
    setTimeout(function () {
        $('#' + tagId).remove();
        //enabling send button
        sendBtn.attr('disabled', false);
        chatInput.isReadOnly = false;
    }, 1000)
}
//------------------------------------attachment upload--------------------------------------------

function chatPager(roomId, itemId, type, lastMessageInPageRowId, button) {
    $.ajax({
        type: 'POST',
        url: '/Chat/ChatHistory',
        data: { 'messageRoomRowId': roomId, 'itemId': itemId, 'type': type, 'lastMessageInPageRowId': lastMessageInPageRowId },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            //removing button
            $(button).parent().remove();
            //getting the last scroll position of messages container
            var lastHeight = $('#chat-content .card-body')[0].scrollHeight;
            //prepending new messages
            $('#chat-content .card-body').prepend(r);
            //scrolling to the last position
            $('#chat-content .card-body')[0].scrollTop = $('#chat-content .card-body')[0].scrollHeight - lastHeight;

            setTimerForChatBallon();
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
}

function reply(messageRowId, t) {
    //processing chat ballon of the message
    var messageAppendTag = $('.reply-preview .d-none');
    var message = $(t).parent().get(0).outerHTML;
    messageAppendTag.html(message);

    if (isRtl == true) {
        messageAppendTag.addClass("ml-3");
    } else {
        messageAppendTag.addClass("mr-3");
    }
    messageAppendTag.find('> div').removeAttr('id').addClass('w-100').addClass('m-0');
    messageAppendTag.find('small').removeAttr('class');
    messageAppendTag.find('.reply-btn').remove();
    messageAppendTag.find('.chat-user-name').removeClass('d-none');

    if (messageAppendTag.find('.mb-3').length > 0) {
        messageAppendTag.find('.mb-3').remove();
    }
    //

    var messageContent = $(t).parent().find('.chat-content-container').html();
    $('.reply-preview .content-area').html(messageContent);
    $('.reply-preview').data('row-id', messageRowId).addClass('active').fadeIn(200);
    chatInput.focus();
}

function cancelReply() {
    $('.reply-preview').data('row-id', '').removeClass('active').fadeOut(200);
}

function scrollToMessage(t) {
    var rowId = $(t).data('row-id');
    if (rowId == undefined) {
        rowId = $(t).find('> div').data('row-id');
    }

    var scrollToItem = '#msg-' + rowId;
    if ($(scrollToItem).length == 0) {
        const activeItem = $('#chat-sidebar .list-group-item.active');
        var messgeRoomId = activeItem.data('message-room-id'), itemId = activeItem.attr('id'), type = activeItem.data('type');
        var x = $('#chat-content .card-body .chat-ballon')[0];
        var lastMessageInPageRowId = $(x).data('row-id');
        $.ajax({
            type: 'POST',
            url: '/Chat/FindMessageInHistory',
            data: {
                'messageRoomRowId': messgeRoomId,
                'itemId': itemId,
                'type': type,
                'messageRowId': rowId,
                'lastMessageInPageRowId': lastMessageInPageRowId
            },
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                $('.load-more-container').remove();
                $('#chat-content .card-body').prepend(r);
                $(scrollToItem)[0].scrollIntoView({ behavior: 'smooth', block: 'center' });
                $(scrollToItem).addClass('animate');
                setTimeout(function () {
                    $(scrollToItem).removeClass('animate');
                }, 2500);
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                preloader();
            }
        });

    } else {
        $(scrollToItem)[0].scrollIntoView({ behavior: 'smooth', block: 'center' });
        $(scrollToItem).addClass('animate');
        setTimeout(function () {
            $(scrollToItem).removeClass('animate');
        }, 2500);
    }
}

function toBottom() {
    $('#chat-content .card-body').animate({ scrollTop: $('#chat-content .card-body')[0].scrollHeight }, 250);
}

function showSeenStatus(msgTagId) {
    var receivers = $('#' + msgTagId).data('receivers');

    preloader();
    $.post('/Chat/GetUsernames', { 'input': JSON.stringify(receivers) }, function (r) {
        var tagToAppend = $('#seen-status-modal .list-group');
        tagToAppend.html('');
        console.log(r);
        $.each(r, function (i, v) {
            let fullName = v.Item2;
            let avatar = v.Item3;
            let isRead = v.Item4;
            let date = v.Item5;
            let formatedDate = '';
            if (date != null) {
                let jsDate = new Date(date);
                formatedDate = '<p class="font-weight-light">' + fYear.format(jsDate) + '/' + fMonth.format(jsDate) + '/' + fDay.format(jsDate) + ' - ' + fTimeSimple.format(jsDate) + '</p>';
            }

            let avatarHtml = '';
            if (avatar == '' || avatar == null) {
                avatarHtml = '<img src="/img/user-icon.png" class="rounded-circle" width="45" />';
            } else {
                avatarHtml = '<img src="/img/avatar/' + avatar + '" class="rounded-circle" width="45" />';
            }

            let text = '';
            if (isRead == true) {
                text = '<strong>' + fullName + '</strong> <span>' + translate('has seen this message') + '</span>';
            } else {
                text = '<strong>' + fullName + '</strong> <span>' + translate('has not yet seen this message') + '</span>';
            }

            tagToAppend.append('<li class="list-group-item"><div class="row d-flex align-items-center"><div class="col-auto">' + avatarHtml + '</div><div class="col"><p class="font-sm">' + text + '</p>' + formatedDate + '</div></div></li>');
        });
    }, 'json').then(function () {
        preloader();
        $('#seen-status-modal').modal('show');
    });
}

function getConversation() {
    const activeItem = $('#chat-sidebar .list-group-item.active');

    if (activeItem.length > 0) {

        const messgeRoomId = activeItem.data('message-room-id'), itemId = activeItem.attr('id'), type = activeItem.data('type');

        $.ajax({
            type: 'POST',
            url: '/Chat/ChatHistory',
            data: { 'messageRoomRowId': messgeRoomId, 'itemId': itemId, 'type': type },
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                $('#chat-content .card-body').html(r);
                $('#chat-content .user-name').text($('#chat-content #chat-partner-name').val());
                var avatar = $('#chat-content #chat-partner-avatar').val();
                if (avatar != '') {
                    if (type == 'Group') {
                        $('#chat-content .user-avatar').prop('src', '/img/chat-groups/' + avatar);
                    } else {
                        $('#chat-content .user-avatar').prop('src', '/img/avatar/' + avatar);
                    }
                } else {
                    if (type == 'Group') {
                        $('#chat-content .user-avatar').prop('src', '/img/group-chat.png');
                    } else {
                        $('#chat-content .user-avatar').prop('src', '/img/user-icon.png');
                    }
                }

                //scroll to unread message if exist
                var unreadMessage = $('#chat-content .unread-message');
                if (unreadMessage.length == 0) {
                    $('#chat-content .card-body').animate({ scrollTop: $('#chat-content .card-body')[0].scrollHeight }, 10);
                } else {
                    unreadMessage[0].scrollIntoView({ behavior: 'smooth' });
                }

                setTimerForChatBallon();
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                preloader();
            }
        });
    }

    //set timer for chat sidebar items
    $('#chat-sidebar .list-group-item').each(function () {
        var t = $(this).find('small');
        var d = new Date(t.data('year'), parseInt(t.data('month')) - 1, t.data('day'), t.data('hour'), t.data('minute'), t.data('second'));

        var timer = setInterval(function () {
            myTimer(d, t);
        }, 1000);

        t.data('timer', timer);

        sidebarTimers.push(timer);
    });

    //removing unread message quantity badge from chat sidebar active item
    var activeItemUnreads = $('#chat-sidebar .list-group-item.active .unread-badge');
    if (activeItemUnreads.length > 0) {
        setTimeout(function () {
            activeItemUnreads.fadeOut(500);
        }, 4000);
    }
}

$(document).ready(function () {

    getConversation();

    $('#chat-content .card-body').scroll(function () {
        var scrollBottom = $(this)[0].scrollHeight - ($(this).scrollTop() + $(this).innerHeight());
        if (scrollBottom > 200) {
            $('#to-bottom-chat').fadeIn(300);
        } else {
            $('#to-bottom-chat').fadeOut(300);
        }
    });

    //ctrl+enter key shortcut
    shortcut.add('ctrl+enter', function () {
        var isFocused = chatInput.editing.view.document.isFocused;
        if (isFocused == true) {
            var data = chatInput.getData();
            if (data != '') {
                var message = data.substring(0, data.length - 13);
                sendMessage(message);
            }
        }
    });
});
