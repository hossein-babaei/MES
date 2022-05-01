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
    let modalHtml = `
    <div class="modal fade" id="data-change-modal" tabindex="-1" role="dialog" aria-hidden="true" data-backdrop="static" data-keyboard="false">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">${translate('Alert')}</h5>
                </div>
                <div class="modal-body">
                    <h3>${translate('Changes to the data you were editing were applied by the server.')}</h3>
                    <p>${translate('This page will refresh in')} <b></b> ${translate('seconds')}</p>
                </div>
            </div>
        </div>
    </div>`;
    $('#modal-section').append(modalHtml);

    $('#data-change-modal').modal('show');
    
    $('#data-change-modal b').countdown(new Date().getTime() + 5000).on('update.countdown', function (event) {
        let format = '%S';
        $(this).text(event.strftime(format));
    }).on('finish.countdown', function (event) {
        location.reload(true);
    });
});

systemHubConnection.on("DataChangesMadeInModal", function (message) {
    notify(message, 'success');
    $('.system-hub').modal('hide');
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
    let keyInput = $(this).find('#DataChangeKey');
    if (keyInput.length > 0) {
        try {
            await systemHubConnection.invoke('LeaveGroup', keyInput.val());
        } catch (e) {
            console.error(e);
        }
    }
});

$('.system-hub').on('show.bs.modal', async function (event) {
    let keyInput = $(this).find('#DataChangeKey');
    if (keyInput.length > 0) {
        try {
            await systemHubConnection.invoke('JoinGroup', keyInput.val());
        } catch (e) {
            console.error(e);
        }
    }
});