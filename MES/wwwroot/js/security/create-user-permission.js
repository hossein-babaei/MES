var tree;
var kendoReqCounter = 1;
var storageName = 'create-permission-tree-options';

function treeListBound(e) {
    var treeList = e.sender;
    var items = treeList.items();

    for (i = 0; i < items.length; i++) {
        var dataItem = treeList.dataItem(items[i]);
        if (dataItem.Url != null) {
            $(items[i]).find(".createChildBtn").parent().hide();
        }
    }

    localStorage[storageName] = kendo.stringify(tree.getOptions());


    $('.select2-multiple').select2(
        {
            width: '100%',
            theme: 'bootstrap'
        }
    );
}

function onKendoReqStart(arg) {
    if (kendoReqCounter == 1 && localStorage[storageName] != undefined) {
        kendoReqCounter++;
        arg.preventDefault();
        return false;
    }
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
        $(t).val('11');
        $(t).trigger('change');
        return false;
    }

    var indexOfDeny = value.indexOf('11');
    var indexOfFull = value.indexOf('10');

    if (lastSelected !== undefined && (lastSelected == '10' || lastSelected == '11') && value.length > 1) {
        $(t).val(lastSelected);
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

    if (value != '11')
        form.append('<input id="input-' + id + '" type="hidden" name="item[' + id + ']" value="' + value + '" />');

    if (form.find('input').length > 2) 
        $('#submit-btn').attr('disabled', false);
    else
        $('#submit-btn').attr('disabled', true);
}

$(document).ready(function () {
    tree = $("#CreateUserPermission").data("kendoTreeList");

    var options = JSON.parse(localStorage[storageName]);
    if (options) {
        var originalOptions = tree.getOptions();

        options.dataSource.transport.read.url = originalOptions.dataSource.transport.read.url;

        options.columns[2].template = originalOptions.columns[2].template;

        tree.setOptions(options);
    }
});