const form = $('#create-form');
var counter = 1;
var selectedUsers = [];

function onAdditionalData() {
    return {
        text: $("#Users").val(),
        selected: form.find('#SelectedUsers').val()
    };
}

function userSelect(e) {
    var DataItem = this.dataItem(e.item.index());
    var userId = DataItem.Id;
    var fullName = DataItem.Name;

    selectedUsers.push(userId);
    form.find('#SelectedUsers').val(selectedUsers);

    $('#append-table tbody').append('<tr><td>' + counter + '</td><td>' + fullName + '</td><td><button onclick="removeTr(this)" data-userid="' + userId + '" class="btn btn-danger btn-sm"><i class="fa fa-trash"></i></button></td></tr>');
    counter++;
    if (selectedUsers.length == 1) {
        $('#append-table').removeClass('d-none');
        counter == 1;
    }
}

function onChange(e) {
    $('#Users').data('kendoAutoComplete').value('');
}

function removeTr(t) {
    var userId = $(t).data('userid');
    $('#input-' + userId).remove();

    selectedUsers = arrayRemove(selectedUsers, userId);
    form.find('#SelectedUsers').val(selectedUsers);

    if (selectedUsers.length == 0) {
        $('#append-table').addClass('d-none');
    }

    $(t).parents('tr').fadeOut(200);
    setTimeout(function () {
        $(t).parents('tr').remove();
    }, 210);
}

function arrayRemove(arr, value) {
    return arr.filter(function (ele) {
        return ele != value;
    });
}


$('#form-submit-btn').click(function () {
    if (form.valid() == true) {
        preloader();
        form.submit();
    }
});