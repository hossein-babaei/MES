"use strict";

var connection = new signalR.HubConnectionBuilder().withUrl("/chatHub").build();

//Disable send button until connection is established
document.getElementById("sendButton").disabled = true;

connection.on("ReceiveMessage", function (user, message) {
    var msg = message.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
    var encodedMsg = user + " says " + msg;
    var li = document.createElement("li");
    li.textContent = encodedMsg;
    document.getElementById("messagesList").appendChild(li);
});

connection.start().then(function () {
    document.getElementById("sendButton").disabled = false;
}).catch(function (err) {
    return console.error(err.toString());
});

document.getElementById("sendButton").addEventListener("click", function (event) {
    var user = document.getElementById("userInput").value;
    var message = document.getElementById("messageInput").value;
    connection.invoke("SendMessage", user, message).catch(function (err) {
        return console.error(err.toString());
    });
    event.preventDefault();
});

connection.on("UserStatus", function (firstName, lastName, connId, status, userId) {
    /*var appendTag = $('#user-list');*/
    //var onlineUsers = appendTag.data('has-user');
    //if (status) {

    //    var tag = '<li id="' + userId + '" class="list-group-item" data-conn-id="' + connId + '">' + firstName + ' ' + lastName + '</li>';

    //    if (onlineUsers == 1) {
    //        appendTag.append(tag);
    //    } else {
    //        appendTag.html(tag);
    //        appendTag.data('has-user', 1);
    //    }

    //} else {
    //    $('#' + userId).fadeOut(800);
    //    setTimeout(function () {
    //        $('#' + userId).remove();
    //        if (appendTag.children().length == 0) {
    //            appendTag.html('<li class="list-group-item">There are currently no online users</li>');
    //            appendTag.data('has-user', 0);
    //        }
    //    }, 801);
    //}

    var userTag = $('#' + userId);
    if (status) {
        userTag.find('.online-status').removeClass('offline').addClass('online');
    } else {
        userTag.find('.online-status').removeClass('online').addClass('offline');
    }
})