"use strict";

var msgSound = document.getElementById('msg-sound');
msgSound.volume = 0.3;

var systemConnection = new signalR.HubConnectionBuilder().withUrl("/system-hub").build();

systemConnection.on("IncreaseUnreadMessageQuantity", function (quantity) {
    var currentQuantity = parseInt($('#message-drop-toggle .badge-info').text());
    $('#message-drop-toggle .badge-info').text(currentQuantity + quantity);
    msgSound.play();
});

systemConnection.on("DecreaseUnreadMessageQuantity", function (quantity) {
    var currentQuantity = parseInt($('#message-drop-toggle .badge-info').text());
    if (quantity <= currentQuantity) {
        var x = currentQuantity - quantity;
        $('#message-drop-toggle .badge-info').text(x);
    }
});


systemConnection.on("IncreaseUnreadWorkflowMessageQuantity", function (quantity) {
    var currentQuantity = parseInt($('#workflow-message-quantity .badge-success').text());
    $('#workflow-message-quantity .badge-success').text(currentQuantity + quantity);
    msgSound.play();
});

systemConnection.on("DecreaseUnreadWorkflowMessageQuantity", function (quantity) {
    var currentQuantity = parseInt($('#workflow-message-quantity .badge-success').text());
    if (quantity <= currentQuantity) {
        var x = currentQuantity - quantity;
        $('#workflow-message-quantity .badge-success').text(x);
    }
});

async function start() {
    try {
        await systemConnection.start().catch(function (err) {
            return console.error(err.toString());
        });
        console.log('connected to /system-hub');

    } catch (e) {
        console.log(e);
        setTimeout(() => start(), 5000);
    }
}

systemConnection.onclose(async () => { await start(); });

start();