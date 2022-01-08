let removalArr = [], counter = 0;

systemHubConnection.on("AddMonitorItem", function (Id, UserId, SessionId, Avatar, Fullname, DateTime, Path, IpAddress, DeviceName, Count) {
    var parentTag = $(`#${SessionId}-${UserId}`);
    if (parentTag.length > 0 && !parentTag.hasClass('removing')) {

        parentTag.find('.quantity').text(Count);
        parentTag.find('.session-id').text(SessionId);
        parentTag.find('.date-time').html(DateTime);
        parentTag.find('.path').text(Path);
        parentTag.find('.ip-address').text(IpAddress);
        parentTag.find('.device-name').text(DeviceName);

        var childIdStr = parentTag.data('list');

        if (!childIdStr.includes(Id)) 
            if (childIdStr.length > 0)
                parentTag.data('list', childIdStr + ';;' + Id);
            else
                parentTag.data('list', Id);

        if (parentTag.hasClass('color-change-red'))
            parentTag.removeClass('color-change-red');
        parentTag.addClass('color-change-green');

        parentTag.clone(true).prependTo('#append table tbody');
        parentTag.remove();

        setTimeout(() => { $(`#${SessionId}-${UserId}`).removeClass('color-change-green'); }, 2001);

    } else {

        let tr = `<tr id="${SessionId}-${UserId}" data-activity-id="${Id}" data-list="${Id}" class="color-change-green"><td class="session-id">${SessionId}</td><td>[avatar]</td><td>${Fullname} (<span class="quantity">1</span>)</td><td class="date-time">${DateTime}</td><td class="path">${Path}</td><td class="ip-address">${IpAddress}</td><td class="device-name">${DeviceName}</td><td><button class="btn btn-info btn-sm" onclick="getActivityList('${SessionId}', '${Fullname}')"><span class="fa fa-list"></span></button></td></tr>`;
        if (Avatar == null || Avatar == '')
            tr = tr.replace('[avatar]', '<i class="icon-user icons font-2xl px-2"></i>');
        else
            tr = tr.replace('[avatar]', `<img class="img-avatar" src="/img/avatar/${Avatar}">`);

        $('#append table tbody').prepend(tr);

        setTimeout(() => { $(`#${SessionId}-${UserId}`).removeClass('color-change-green'); }, 2001);
    }
});

systemHubConnection.on("RemoveMonitorItem", function (Id, Count) {

    removalArr.push({ Id, Count, 'Counter': counter++ });

});

function doRemoveMonitorItem() {

    while (removalArr.length > 0) {
        removalArr.sort(function (a, b) {
            if (a.Counter > b.Counter) return 1;
            else if (a.Counter < b.Counter) return -1;
            else return 0;
        });
        const item = removalArr[0];
        var parentTag = $(`[data-list*="${item.Id}"]`);
        logThis({ removalArr, parentTag });
        //var counter = 0;
        //while (parentTag.length == 0 && counter <= 3) {
        //    setTimeout(() => { parentTag = $(`[data-list*="${Id}"]`); counter++; }, 1000);
        //}
        if (parentTag.length > 0) {

            if (parentTag.hasClass('color-change-green'))
                parentTag.removeClass('color-change-green');
            parentTag.addClass('color-change-red');
            setTimeout(() => { parentTag.removeClass('color-change-red'); }, 2001);

            let childrenCount = item.Count + 1;
            if (childrenCount > 1) {

                parentTag.find('.quantity').text(item.Count);
                let childIdArr = parentTag.data('list').split(';;');
                childIdArr = arrayRemove(childIdArr, item.Id);
                if (childIdArr.length == 1)
                    parentTag.data('list', childIdArr[0]);
                else
                    parentTag.data('list', childIdArr.join(';;'));

                logThis(parentTag.data('list'));
            } else {
                parentTag.addClass('removing');
                setTimeout(() => { parentTag.remove() }, 2002);
            }
        }

        removalArr = arrayRemove(removalArr, item);
    }
    
}

$(document).ready(function () {
    setInterval(() => {
        if (removalArr.length > 0) {
            doRemoveMonitorItem();
        }
    }, 1000);
});