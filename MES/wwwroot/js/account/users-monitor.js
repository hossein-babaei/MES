function getActivityList(sessionId, fullName) {
    $.ajax({
        type: 'POST',
        url: '/Account/UsersMonitorDetail',
        data: { 'sessionId': sessionId },
        dataType: 'html',
        beforeSend: function () {
            blockUserAction()
        },
        success: function (r) {
            $('#detail-modal .modal-body').html(r);
            $('#detail-modal .modal-title').text(fullName);
            $('#detail-modal').data('session-id', sessionId);
            $('#detail-modal').modal('show');
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            blockUserAction();
        }
    });
}

systemHubConnection.on("AddMonitorItem", function (Model) {

    var parentTag = $(`#${Model.sessionId}-${Model.userId}`);
    if (parentTag.length > 0 && !parentTag.hasClass('removing')) {

        while (!parentTag.hasClass('remove-item')) {
            parentTag.find('.quantity').text(Model.itemCount);
            parentTag.find('.session-id').text(Model.sessionId);
            parentTag.find('.date-time').html(Model.date);
            parentTag.find('.path').text(Model.path);
            parentTag.find('.ip-address').text(Model.ipAddress);
            parentTag.find('.device-name').text(Model.deviceName);
            if (Model.FunctionName == null || Model.functionName == '')
                parentTag.find('.function-name').text('---');
            else
                parentTag.find('.function-name').text(Model.functionName);

            if (parentTag.find(`input[value="${Model.id}"]`).length == 0)
                parentTag.find('div').append(`<input type="hidden" value="${Model.id}" />`);

            if (parentTag.hasClass('color-change-red'))
                parentTag.removeClass('color-change-red');
            parentTag.addClass('color-change-green');

            parentTag.clone(true).prependTo('#append table tbody');
            parentTag.remove();

            setTimeout(() => { $(`#${Model.sessionId}-${Model.userId}`).removeClass('color-change-green'); }, 2001);
            break;
        }

    } else {

        let tr = `<tr id="${Model.sessionId}-${Model.userId}" data-activity-id="${Model.id}" class="color-change-green"><td><span class="session-id">${Model.sessionId}</span> <div><input type="hidden" value="${Model.id}" /></div></td><td>[avatar]</td><td>${Model.fullname} (<span class="quantity">1</span>)</td><td class="date-time">${Model.date}</td><td class="path">${Model.path}</td><td class="function-name">${Model.functionName}</td><td class="ip-address">${Model.ipAddress}</td><td class="device-name">${Model.deviceName}</td><td><button class="btn btn-info btn-sm" onclick="getActivityList('${Model.sessionId}', '${Model.fullname}')"><span class="fa fa-list"></span></button></td></tr>`;
        if (Model.avatar == null || Model.avatar == '')
            tr = tr.replace('[avatar]', '<i class="icon-user icons font-2xl px-2"></i>');
        else
            tr = tr.replace('[avatar]', `<img class="img-avatar" width="40" src="/img/avatar/${Model.avatar}">`);

        $('#append table tbody').prepend(tr);

        setTimeout(() => { $(`#${Model.sessionId}-${Model.userId}`).removeClass('color-change-green'); }, 2001);
    }
});

systemHubConnection.on("RemoveMonitorItem", function (Id, DateTime, Path, FunctionName, IpAddress, DeviceName, Count) {

    var parentTag = $(`input[value="${Id}"]`).parents('tr');

    if (parentTag.length > 0) {

        if (parentTag.hasClass('color-change-green'))
            parentTag.removeClass('color-change-green');
        parentTag.addClass('color-change-red');
        setTimeout(() => { parentTag.removeClass('color-change-red'); }, 2001);

        let childrenCount = Count + 1;
        if (childrenCount > 1) {

            $(`input[value="${Id}"]`).remove();

            parentTag.find('.quantity').text(Count);
            parentTag.find('.date-time').html(DateTime);
            parentTag.find('.path').text(Path);
            parentTag.find('.function-name').text(FunctionName);
            parentTag.find('.ip-address').text(IpAddress);
            parentTag.find('.device-name').text(DeviceName);
            parentTag.addClass('remove-item');
            setTimeout(() => { parentTag.removeClass('remove-item') }, 2002);

        } else {
            parentTag.addClass('removing');
            setTimeout(() => { parentTag.remove() }, 2002);
        }
    }

});

systemHubConnection.on("AddMonitorDetailItem", function (Id, SessionId, Path, Date, IpAddress, DeviceName) {
    if ($('#detail-modal').data('session-id') == SessionId) {

        if ($(`#detail-${Id}`).length > 0)
            $(`#detail-${Id}`).fadeOut();

        $('#detail-modal table tbody').prepend(`<tr id="detail-${Id}" class="color-change-green"><td>${Path}</td><td class="date-time">${Date}</td><td class="ip-address">${IpAddress}</td><td class="device-name">${DeviceName}</td></tr>`);
        setTimeout(() => { $(`#detail-${Id}`).removeClass('color-change-green'); }, 2001);
    }
});

systemHubConnection.on("RemoveMonitorDetailItem", function (Id) {
    let tag = $(`#detail-${Id}`);
    if (tag.length > 0) {
        tag.addClass('color-change-red');
        setTimeout(() => { tag.remove(); }, 2001);
    }
});