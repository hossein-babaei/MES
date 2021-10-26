"use strict";

var msgSound = document.getElementById('msg-sound');
msgSound.volume = 0.3;

var notificationConnection = new signalR.HubConnectionBuilder().withUrl("/notification-hub").build();

notificationConnection.on("IncreaseUnreadMessageQuantity", function (quantity) {
    var currentQuantity = parseInt($('#message-drop-toggle .badge-info').text());
    $('#message-drop-toggle .badge-info').text(currentQuantity + quantity);
    msgSound.play();
});

notificationConnection.on("DecreaseUnreadMessageQuantity", function (quantity) {
    var currentQuantity = parseInt($('#message-drop-toggle .badge-info').text());
    if (quantity <= currentQuantity) {
        var x = currentQuantity - quantity;
        $('#message-drop-toggle .badge-info').text(x);
    }
});


notificationConnection.on("IncreaseUnreadWorkflowMessageQuantity", function (quantity) {
    var currentQuantity = parseInt($('#workflow-message-quantity .badge-success').text());
    $('#workflow-message-quantity .badge-success').text(currentQuantity + quantity);
    msgSound.play();
});

notificationConnection.on("DecreaseUnreadWorkflowMessageQuantity", function (quantity) {
    var currentQuantity = parseInt($('#workflow-message-quantity .badge-success').text());
    if (quantity <= currentQuantity) {
        var x = currentQuantity - quantity;
        $('#workflow-message-quantity .badge-success').text(x);
    }
});

async function start() {
    try {
        await notificationConnection.start().catch(function (err) {
            return console.error(err.toString());
        });
        console.log('connected to /notification-hub');

    } catch (e) {
        console.log(e);
        setTimeout(() => start(), 5000);
    }
}

notificationConnection.onclose(async () => { await start(); });

start();