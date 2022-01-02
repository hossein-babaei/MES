systemHubConnection.on("AddMonitorItem", function (Id, Avatar, Fullname, DateTime, Controller, Action, IpAddress, DeviceName) {
    let tr = `<tr data-row-id="${Id}"><td>[avatar]</td><td>${Fullname}</td><td>${DateTime}</td><td>${Controller}</td><td>${Action}</td><td>${IpAddress}</td><td>${DeviceName}</td></tr>`;
    if (Avatar == '')
        tr = tr.replace('[avatar]', '<i class="icon-user icons font-2xl px-2"></i>');
    else
        tr = tr.replace('[avatar]', `<img class="img-avatar" src="/img/avatar/${Avatar}">`);

    $('#append table tbody').prepend(tr);
});

systemHubConnection.on("RemoveMonitorItem", function (Id) {
    $(`#${Id}`).fadeOut();
});