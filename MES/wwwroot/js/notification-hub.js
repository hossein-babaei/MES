"use strict";

var msgSound = document.getElementById('msg-sound');
msgSound.volume = 0.3;

var connection = new signalR.HubConnectionBuilder().withUrl("/notification-hub").build();

connection.on("IncreaseUnreadMessageQuantity", function (quantity) {
    var currentQuantity = parseInt($('#message-drop-toggle .badge-info').text());
    $('#message-drop-toggle .badge-info').text(currentQuantity + quantity);
    msgSound.play();
});

connection.on("DecreaseUnreadMessageQuantity", function (quantity) {
    var currentQuantity = parseInt($('#message-drop-toggle .badge-info').text());
    if (quantity <= currentQuantity) {
        var x = currentQuantity - quantity;
        $('#message-drop-toggle .badge-info').text(x);
    }
});

async function start() {
    try {
        await connection.start().catch(function (err) {
            return console.error(err.toString());
        });
        console.log('connected to /notification-hub');

    } catch (e) {
        console.log(e);
        setTimeout(() => start(), 5000);
    }
}

connection.onclose(async () => { await start(); });

start();