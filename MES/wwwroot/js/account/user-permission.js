let previouslySelected = [];

function setPreviouslySelected(t) {
    previouslySelected = $(t).val();
}

function typeChanged(t, id) {
    // Get newly selected elements
    let value = $(t).val();
    let newSelections = value.filter(function (element) {
        return previouslySelected.indexOf(element) == -1;
    });
    previouslySelected = value;

    if (newSelections.length) {
        // If there are multiple new selections, we'll take the last in the list
        var lastSelected = newSelections.reverse()[0];
    }

    if (value.length == 0) {
        $(t).val('NotSet');
        $(t).trigger('change');
        return false;
    }

    const indexOfNotSet = value.indexOf('NotSet'),
        indexOfDeny = value.indexOf('Deny'),
        indexOfFull = value.indexOf('Full');

    if (lastSelected !== undefined && (lastSelected == 'Full' || lastSelected == 'Deny' || lastSelected == 'NotSet') && value.length > 1) {
        $(t).val(lastSelected);
        $(t).trigger('change');
        return false;
    }

    if (indexOfNotSet > -1 && value.length > 1) {
        value = arrayRemove(value, 'NotSet');

        $(t).val(value);
        $(t).trigger('change');
        return false;
    }

    if (indexOfDeny > -1 && value.length > 1) {
        value = arrayRemove(value, 'Deny');

        $(t).val(value);
        $(t).trigger('change');
        return false;
    }

    if (indexOfFull > -1 && value.length > 1) {
        value = arrayRemove(value, 'Full');

        $(t).val(value);
        $(t).trigger('change');
        return false;
    }

    if ((indexOfDeny > -1 && indexOfFull > -1)) {
        $(t).val('Full');
        $(t).trigger('change');
        return false;
    }
  

    $.ajax({
        type: 'POST',
        url: '/Account/ChangeUserPermission',
        data: { 'id': id, 'values': value, 'cacheId': sessionStorage.getItem('serverCacheId') },
        dataType: 'html',
        beforeSend: function () {
            blockUserAction();
        },
        success: function (r) {

            $('#tree-container').html(r);

            $('.select2-multiple').select2(
                {
                    width: '100%',
                    theme: 'bootstrap'
                }
            );

            $('.select2-multiple').on('select2:opening', function (e) {
                setPreviouslySelected(e.target);
            });

            $('.select2-results__options').slideUp(300);
            setTimeout(() => { $('.select2-results__options').remove(); }, 301);

        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            blockUserAction();
        }
    });
}

function submitChanges() {
    blockUserAction();
    $('body').append('<form id="temp-form" action="/Account/SaveUserPermissionChanges" method="post"><input name="cacheId" type="hidden" value="' + sessionStorage.getItem('serverCacheId') + '" /></form>');
    $('#temp-form').submit();
}