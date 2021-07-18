var tree;

function treeListBound(e) {
    $('.select2-multiple').select2(
        {
            width: '100%',
            theme: 'bootstrap'
        }
    );
}

var previouslySelected = [];
function typeChanged(e, t) {

    // Get newly selected elements
    var value = $(t).val();
    var newSelections = value.filter(function (element) {
        return previouslySelected.indexOf(element) == -1;
    });
    previouslySelected = value;

    if (newSelections.length) {
        // If there are multiple new selections, we'll take the last in the list
        var lastSelected = newSelections.reverse()[0];
    }

    var node = tree.dataItem($(t).parents('tr'));

    if (value.length == 0) {
        $(t).val('12');
        $(t).trigger('change');
        return false;
    }

    var indexOfNotSet = value.indexOf('12');
    var indexOfDeny = value.indexOf('11');
    var indexOfFull = value.indexOf('10');

    if (lastSelected !== undefined && (lastSelected == '10' || lastSelected == '11' || lastSelected == '12') && value.length > 1) {
        $(t).val(lastSelected);
        $(t).trigger('change');
        return false;
    }

    if (indexOfNotSet > -1 && value.length > 1) {
        value = arrayRemove(value, '12');

        $(t).val(value);
        $(t).trigger('change');
        return false;
    }

    if (indexOfDeny > -1 && value.length > 1) {
        value = arrayRemove(value, '11');

        $(t).val(value);
        $(t).trigger('change');
        return false;
    }

    if (indexOfFull > -1 && value.length > 1) {
        value = arrayRemove(value, '10');

        $(t).val(value);
        $(t).trigger('change');
        return false;
    }

    if ((indexOfDeny > -1 && indexOfFull > -1)) {
        $(t).val('10');
        $(t).trigger('change');
        return false;
    }

    processTree(node, value);
}

function processTree(node, value) {
    var id = node.Id;
    var hasChild = node.hasChildren;

    if (hasChild) {
        var childTags = [];
        var childTagNodes = [];
        var parentIdRows = $('#CreateUserPermission .parent-id');

        parentIdRows.each(function (i, v) {
            var parentId = $(v).text();
            if (parentId == id) {
                childTags.push($(v).parents('tr'));
                childTagNodes.push(tree.dataItem($(v).parents('tr')));
            }
        });

        $.each(childTags, function (i, v) {
            v.find('select').val(value);
            v.find('select').trigger('change');
        });
    }

    var form = $('#permission-form');
    var input = form.find('#input-' + id);

    if (input.length > 0)
        input.remove();

    if (value != '12')
        form.append('<input id="input-' + id + '" type="hidden" name="item[' + id + ']" value="' + value + '" />');

    if (form.find('input').length > 2) 
        $('#submit-btn').attr('disabled', false);
    else
        $('#submit-btn').attr('disabled', true);
}

$('#submit-btn').on('click', function () {
    if ($('#permission-form').data('valid') == 1) {
        if ($('#permission-form').valid() == true) {
            preloader();
            $('#permission-form').submit();
        }
    }
});

function showRolesForItem(t) {
    //preloader();
    var node = tree.dataItem($(t).parents('tr'));
    var userId = node.UserId;
    var type = node.Type;
    var itemId = node.ItemId;
    var permissionType = node.RolePermissionType;
    if (permissionType == '11')
        return false;

    $.ajax({
        type: 'POST',
        url: $('#related-role-url').val(),
        data: { 'userId': userId, 'itemType': type, 'itemId': itemId },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $('#related-role-modal').html(r);
            $('#related-role-modal').modal('show');
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
}

$(document).ready(function () {
    tree = $("#CreateUserPermission").data("kendoTreeList");
});