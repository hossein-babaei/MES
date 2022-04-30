"use strict";

var msgSound = document.getElementById('msg-sound');
msgSound.volume = 0.3;

var systemHubConnection = new signalR.HubConnectionBuilder().withUrl(`/system-hub?path=${pathName}`).build();

systemHubConnection.on("IncreaseUnreadMessageQuantity", function (quantity) {
    var currentQuantity = parseInt($('#message-drop-toggle .badge-info').text());
    $('#message-drop-toggle .badge-info').text(currentQuantity + quantity);
    msgSound.play();
});

systemHubConnection.on("DecreaseUnreadMessageQuantity", function (quantity) {
    var currentQuantity = parseInt($('#message-drop-toggle .badge-info').text());
    if (quantity <= currentQuantity) {
        var x = currentQuantity - quantity;
        $('#message-drop-toggle .badge-info').text(x);
    }
});


systemHubConnection.on("IncreaseUnreadWorkflowMessageQuantity", function (quantity) {
    var currentQuantity = parseInt($('#workflow-message-quantity .badge-success').text());
    $('#workflow-message-quantity .badge-success').text(currentQuantity + quantity);
    msgSound.play();
});

systemHubConnection.on("DecreaseUnreadWorkflowMessageQuantity", function (quantity) {
    var currentQuantity = parseInt($('#workflow-message-quantity .badge-success').text());
    if (quantity <= currentQuantity) {
        var x = currentQuantity - quantity;
        $('#workflow-message-quantity .badge-success').text(x);
    }
});

systemHubConnection.on("DataChangesMade", function () {
    alert('Changed');
});

async function start() {
    try {
        await systemHubConnection.start().catch(function (err) {
            return console.error(err.toString());
        });
        console.log('connected to /system-hub');

    } catch (e) {
        console.log(e);
        setTimeout(() => start(), 5000);
    }
}

systemHubConnection.onclose(async () => { await start(); });

start();

$('.system-hub').on('hidden.bs.modal', async function (event) {
    try {
        await systemHubConnection.invoke('LeaveGroup', pathName);
    } catch (e) {
        console.error(e);
    }
});

async function addToSystemHubGroup(url) {
    try {
        await systemHubConnection.invoke('JoinGroup', url);
    } catch (e) {
        console.error(e);
    }
}