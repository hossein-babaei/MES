"use strict";

var connection = new signalR.HubConnectionBuilder().withUrl("/chatHub").build();

connection.on("UserStatus", function (firstName, lastName, connId, status, userId) {
    var userTag = $('#' + userId);
    if (status) {
        userTag.find('.online-status').removeClass('offline').addClass('online');
    } else {
        userTag.find('.online-status').removeClass('online').addClass('offline');
    }
});

async function start() {
    try {
        await connection.start().catch(function (err) {
            return console.error(err.toString());
        });
        console.log('connected');
    } catch (e) {
        console.log(e);
        setTimeout(() => start(), 5000);
    }
}

connection.onclose(async () => { await start(); });

start();