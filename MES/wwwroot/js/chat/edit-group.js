const form = $('#edit-form');
//var counter = $('#append-table input').val();
//var selectedUsers = [];
//var formSelected = form.find('#SelectedUsers').val();
//$.each(formSelected.split(','), function (i, v) {
//    selectedUsers.push(v);
//});

//function onAdditionalData() {
//    return {
//        text: $('#Users').val(),
//        selected: formSelected
//    };
//}

//function userSelect(e) {
//    var DataItem = this.dataItem(e.item.index());
//    var userId = DataItem.Id;
//    var fullName = DataItem.Name;

//    selectedUsers.push(userId);
//    form.find('#SelectedUsers').val(selectedUsers);

//    preloader();
//    $.post('/Chat/CreateGroupMember', { 'groupRowId': form.find('#RowId').val(), 'userId': userId }, function (r) {
//        $('#append-table tbody').append('<tr><td>' + counter + '</td><td>' + fullName + '</td><td><button onclick="deleteMember(this)" data-row-id="' + r.rowId + '" class="btn btn-danger btn-sm"><i class="fa fa-trash"></i></button></td></tr>');
//        counter++;
//    }, 'json').then(function () {
//        preloader();
//    });

//}

//function onChange(e) {
//    $('#Users').data('kendoAutoComplete').value('');
//}

//function deleteMember(t) {
//    var action = $('#remove-member-url').val();
//    deleteForm.attr('action', action);

//    var id = $(t).data('row-id');
//    deleteForm.find('input[name=id]').val(id);
//    $('#delete-modal').modal('show');
//}

$('#form-submit-btn').click(function () {
    if (form.valid() == true) {
        preloader();
        form.submit();
    }
});