function confirmClose(rowId) {
    deleteForm.find('input[name=id]').val(rowId);
    $('#confirm-modal').modal('show');
}

function submitCloseTicket() {
    preloader();
    $('#close-form').submit();
}