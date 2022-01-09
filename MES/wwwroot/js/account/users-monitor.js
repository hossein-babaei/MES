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

systemHubConnection.on("AddMonitorItem", function (Id, UserId, SessionId, Avatar, Fullname, DateTime, Path, IpAddress, DeviceName, Count) {
    var parentTag = $(`#${SessionId}-${UserId}`);
    if (parentTag.length > 0 && !parentTag.hasClass('removing')) {

        while (!parentTag.hasClass('remove-item')) {
            parentTag.find('.quantity').text(Count);
            parentTag.find('.session-id').text(SessionId);
            parentTag.find('.date-time').html(DateTime);
            parentTag.find('.path').text(Path);
            parentTag.find('.ip-address').text(IpAddress);
            parentTag.find('.device-name').text(DeviceName);

            if (parentTag.find(`input[value="${Id}"]`).length == 0)
                parentTag.find('div').append(`<input type="hidden" value="${Id}" />`);

            if (parentTag.hasClass('color-change-red'))
                parentTag.removeClass('color-change-red');
            parentTag.addClass('color-change-green');

            parentTag.clone(true).prependTo('#append table tbody');
            parentTag.remove();

            setTimeout(() => { $(`#${SessionId}-${UserId}`).removeClass('color-change-green'); }, 2001);
            break;
        }

    } else {

        let tr = `<tr id="${SessionId}-${UserId}" data-activity-id="${Id}" class="color-change-green"><td><span class="session-id">${SessionId}</span> <div><input type="hidden" value="${Id}" /></div></td><td>[avatar]</td><td>${Fullname} (<span class="quantity">1</span>)</td><td class="date-time">${DateTime}</td><td class="path">${Path}</td><td class="ip-address">${IpAddress}</td><td class="device-name">${DeviceName}</td><td><button class="btn btn-info btn-sm" onclick="getActivityList('${SessionId}', '${Fullname}')"><span class="fa fa-list"></span></button></td></tr>`;
        if (Avatar == null || Avatar == '')
            tr = tr.replace('[avatar]', '<i class="icon-user icons font-2xl px-2"></i>');
        else
            tr = tr.replace('[avatar]', `<img class="img-avatar" src="/img/avatar/${Avatar}">`);

        $('#append table tbody').prepend(tr);

        setTimeout(() => { $(`#${SessionId}-${UserId}`).removeClass('color-change-green'); }, 2001);
    }
});

systemHubConnection.on("RemoveMonitorItem", function (Id, DateTime, Path, IpAddress, DeviceName, Count) {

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