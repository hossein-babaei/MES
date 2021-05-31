var ticketInput;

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
    var dialog = $('#ticket-dialog');
    if (!dialog.hasClass('loaded')) {

    }
    return false;
});